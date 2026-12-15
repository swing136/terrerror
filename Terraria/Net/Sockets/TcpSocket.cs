using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using ReLogic.OS;
using Terraria.Testing;

namespace Terraria.Net.Sockets
{
	// Token: 0x02000392 RID: 914
	public class TcpSocket : ISocket
	{
		// Token: 0x06002926 RID: 10534 RVA: 0x0055E684 File Offset: 0x0055C884
		private DebugNetworkStream GetStream()
		{
			if (this._debugStream == null)
			{
				return this._debugStream = new DebugNetworkStream(this._connection.GetStream());
			}
			return this._debugStream;
		}

		// Token: 0x06002927 RID: 10535 RVA: 0x0055E6B9 File Offset: 0x0055C8B9
		public TcpSocket()
		{
			this._connection = new TcpClient(AddressFamily.InterNetworkV6)
			{
				Client = 
				{
					DualMode = true
				},
				NoDelay = true
			};
		}

		// Token: 0x06002928 RID: 10536 RVA: 0x0055E6E4 File Offset: 0x0055C8E4
		public TcpSocket(TcpClient tcpClient)
		{
			this._connection = tcpClient;
			this._connection.NoDelay = true;
			IPEndPoint ipendPoint = (IPEndPoint)tcpClient.Client.RemoteEndPoint;
			IPAddress address;
			IPAddress ipaddress = address = ipendPoint.Address;
			if (ipaddress.IsIPv4MappedToIPv6)
			{
				address = ipaddress.MapToIPv4();
			}
			this._remoteAddress = new TcpAddress(address, ipendPoint.Port);
		}

		// Token: 0x06002929 RID: 10537 RVA: 0x0055E73F File Offset: 0x0055C93F
		void ISocket.Close()
		{
			this._remoteAddress = null;
			this.CloseConnection();
		}

		// Token: 0x0600292A RID: 10538 RVA: 0x0055E74E File Offset: 0x0055C94E
		private void CloseConnection()
		{
			this._connection.Close();
			if (this._debugStream != null)
			{
				this._debugStream.Close();
			}
		}

		// Token: 0x0600292B RID: 10539 RVA: 0x0055E770 File Offset: 0x0055C970
		bool ISocket.IsConnected()
		{
			bool result;
			try
			{
				if (this._connection == null || this._connection.Client == null)
				{
					result = false;
				}
				else if (!this._connection.Connected)
				{
					result = false;
				}
				else if (this.GetStream().HasBufferedData)
				{
					result = true;
				}
				else
				{
					result = (!this._connection.Client.Poll(0, SelectMode.SelectRead) || this._connection.Client.Available != 0);
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600292C RID: 10540 RVA: 0x0055E800 File Offset: 0x0055CA00
		void ISocket.Connect(RemoteAddress address)
		{
			Invariant.Assert(address.Type == AddressType.Tcp, "TcpSocket can only access a TcpAddress as a remote address.");
			TcpAddress tcpAddress = (TcpAddress)address;
			this._connection.Connect(tcpAddress.Address, tcpAddress.Port);
			this._remoteAddress = address;
		}

		// Token: 0x0600292D RID: 10541 RVA: 0x0055E848 File Offset: 0x0055CA48
		private void ReadCallback(IAsyncResult result)
		{
			Tuple<SocketReceiveCallback, object> tuple = (Tuple<SocketReceiveCallback, object>)result.AsyncState;
			try
			{
				tuple.Item1(tuple.Item2, this.GetStream().EndRead(result));
			}
			catch (Exception)
			{
				this.CloseConnection();
				tuple.Item1(tuple.Item2, 0);
			}
		}

		// Token: 0x0600292E RID: 10542 RVA: 0x0055E8AC File Offset: 0x0055CAAC
		private void SendCallback(IAsyncResult result)
		{
			Tuple<SocketSendCallback, object> tuple;
			if (Platform.IsWindows)
			{
				tuple = (Tuple<SocketSendCallback, object>)result.AsyncState;
			}
			else
			{
				object[] array = (object[])result.AsyncState;
				LegacyNetBufferPool.ReturnBuffer((byte[])array[1]);
				tuple = (Tuple<SocketSendCallback, object>)array[0];
			}
			try
			{
				this.GetStream().EndWrite(result);
				tuple.Item1(tuple.Item2);
			}
			catch (Exception)
			{
				this.CloseConnection();
			}
		}

		// Token: 0x0600292F RID: 10543 RVA: 0x0055E928 File Offset: 0x0055CB28
		void ISocket.AsyncSend(byte[] data, int offset, int size, SocketSendCallback callback, object state)
		{
			if (!Platform.IsWindows)
			{
				byte[] array = LegacyNetBufferPool.RequestBuffer(data, offset, size);
				this.GetStream().BeginWrite(array, 0, size, new AsyncCallback(this.SendCallback), new object[]
				{
					new Tuple<SocketSendCallback, object>(callback, state),
					array
				});
				return;
			}
			this.GetStream().BeginWrite(data, 0, size, new AsyncCallback(this.SendCallback), new Tuple<SocketSendCallback, object>(callback, state));
		}

		// Token: 0x06002930 RID: 10544 RVA: 0x0055E999 File Offset: 0x0055CB99
		void ISocket.AsyncReceive(byte[] data, int offset, int size, SocketReceiveCallback callback, object state)
		{
			this.GetStream().BeginRead(data, offset, size, new AsyncCallback(this.ReadCallback), new Tuple<SocketReceiveCallback, object>(callback, state));
		}

		// Token: 0x06002931 RID: 10545 RVA: 0x0055E9BE File Offset: 0x0055CBBE
		bool ISocket.IsDataAvailable()
		{
			return this._connection.Connected && this.GetStream().DataAvailable;
		}

		// Token: 0x06002932 RID: 10546 RVA: 0x0055E9DA File Offset: 0x0055CBDA
		RemoteAddress ISocket.GetRemoteAddress()
		{
			return this._remoteAddress;
		}

		// Token: 0x06002933 RID: 10547 RVA: 0x0055E9E4 File Offset: 0x0055CBE4
		bool ISocket.StartListening(SocketConnectionAccepted callback)
		{
			IPAddress ipv6Any = IPAddress.IPv6Any;
			string ipString;
			if (Program.LaunchParameters.TryGetValue("-ip", out ipString) && !IPAddress.TryParse(ipString, out ipv6Any))
			{
				ipv6Any = IPAddress.IPv6Any;
			}
			this._isListening = true;
			this._listenerCallback = callback;
			if (this._listener == null)
			{
				this._listener = new TcpListener(ipv6Any, Netplay.ListenPort);
			}
			try
			{
				TcpListener tcpListener2;
				TcpListener tcpListener = tcpListener2 = this._listener;
				if (tcpListener.Server.AddressFamily == AddressFamily.InterNetworkV6)
				{
					tcpListener2 = tcpListener;
					tcpListener.Server.DualMode = true;
				}
				tcpListener2.Start();
			}
			catch (Exception)
			{
				return false;
			}
			new Thread(new ThreadStart(this.ListenLoop))
			{
				IsBackground = true,
				Name = "TCP Listen Thread"
			}.Start();
			return true;
		}

		// Token: 0x06002934 RID: 10548 RVA: 0x0055EAAC File Offset: 0x0055CCAC
		void ISocket.StopListening()
		{
			this._isListening = false;
		}

		// Token: 0x06002935 RID: 10549 RVA: 0x0055EAB8 File Offset: 0x0055CCB8
		private void ListenLoop()
		{
			while (this._isListening && !Netplay.Disconnect)
			{
				try
				{
					ISocket client = new TcpSocket(this._listener.AcceptTcpClient());
					this._listenerCallback(client);
				}
				catch (Exception)
				{
				}
			}
			this._listener.Stop();
		}

		// Token: 0x0400208A RID: 8330
		private TcpClient _connection;

		// Token: 0x0400208B RID: 8331
		private TcpListener _listener;

		// Token: 0x0400208C RID: 8332
		private SocketConnectionAccepted _listenerCallback;

		// Token: 0x0400208D RID: 8333
		private RemoteAddress _remoteAddress;

		// Token: 0x0400208E RID: 8334
		private bool _isListening;

		// Token: 0x0400208F RID: 8335
		private DebugNetworkStream _debugStream;
	}
}
