using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using ReLogic.OS;
using Terraria.Testing;

namespace Terraria.Net.Sockets
{
	// Token: 0x0200036F RID: 879
	public class TcpSocket : ISocket
	{
		// Token: 0x0600271B RID: 10011 RVA: 0x00541C98 File Offset: 0x0053FE98
		private DebugNetworkStream GetStream()
		{
			if (this._debugStream == null)
			{
				return this._debugStream = new DebugNetworkStream(this._connection.GetStream());
			}
			return this._debugStream;
		}

		// Token: 0x0600271C RID: 10012 RVA: 0x00541CCD File Offset: 0x0053FECD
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

		// Token: 0x0600271D RID: 10013 RVA: 0x00541CF8 File Offset: 0x0053FEF8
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

		// Token: 0x0600271E RID: 10014 RVA: 0x00541D53 File Offset: 0x0053FF53
		void ISocket.Close()
		{
			this._remoteAddress = null;
			this.CloseConnection();
		}

		// Token: 0x0600271F RID: 10015 RVA: 0x00541D62 File Offset: 0x0053FF62
		private void CloseConnection()
		{
			this._connection.Close();
			if (this._debugStream != null)
			{
				this._debugStream.Close();
			}
		}

		// Token: 0x06002720 RID: 10016 RVA: 0x00541D84 File Offset: 0x0053FF84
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

		// Token: 0x06002721 RID: 10017 RVA: 0x00541E14 File Offset: 0x00540014
		void ISocket.Connect(RemoteAddress address)
		{
			Invariant.Assert(address.Type == AddressType.Tcp, "TcpSocket can only access a TcpAddress as a remote address.");
			TcpAddress tcpAddress = (TcpAddress)address;
			this._connection.Connect(tcpAddress.Address, tcpAddress.Port);
			this._remoteAddress = address;
		}

		// Token: 0x06002722 RID: 10018 RVA: 0x00541E5C File Offset: 0x0054005C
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

		// Token: 0x06002723 RID: 10019 RVA: 0x00541EC0 File Offset: 0x005400C0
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

		// Token: 0x06002724 RID: 10020 RVA: 0x00541F3C File Offset: 0x0054013C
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

		// Token: 0x06002725 RID: 10021 RVA: 0x00541FAD File Offset: 0x005401AD
		void ISocket.AsyncReceive(byte[] data, int offset, int size, SocketReceiveCallback callback, object state)
		{
			this.GetStream().BeginRead(data, offset, size, new AsyncCallback(this.ReadCallback), new Tuple<SocketReceiveCallback, object>(callback, state));
		}

		// Token: 0x06002726 RID: 10022 RVA: 0x00541FD2 File Offset: 0x005401D2
		bool ISocket.IsDataAvailable()
		{
			return this._connection.Connected && this.GetStream().DataAvailable;
		}

		// Token: 0x06002727 RID: 10023 RVA: 0x00541FEE File Offset: 0x005401EE
		RemoteAddress ISocket.GetRemoteAddress()
		{
			return this._remoteAddress;
		}

		// Token: 0x06002728 RID: 10024 RVA: 0x00541FF8 File Offset: 0x005401F8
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

		// Token: 0x06002729 RID: 10025 RVA: 0x005420C0 File Offset: 0x005402C0
		void ISocket.StopListening()
		{
			this._isListening = false;
		}

		// Token: 0x0600272A RID: 10026 RVA: 0x005420CC File Offset: 0x005402CC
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

		// Token: 0x04001F1E RID: 7966
		private TcpClient _connection;

		// Token: 0x04001F1F RID: 7967
		private TcpListener _listener;

		// Token: 0x04001F20 RID: 7968
		private SocketConnectionAccepted _listenerCallback;

		// Token: 0x04001F21 RID: 7969
		private RemoteAddress _remoteAddress;

		// Token: 0x04001F22 RID: 7970
		private bool _isListening;

		// Token: 0x04001F23 RID: 7971
		private DebugNetworkStream _debugStream;
	}
}
