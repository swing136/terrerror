using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Terraria.Utilities;

namespace Terraria.Net.Sockets
{
	// Token: 0x02000386 RID: 902
	public class GNS_Socket : ISocket
	{
		// Token: 0x17000383 RID: 899
		// (get) Token: 0x060028D1 RID: 10449 RVA: 0x0055D43D File Offset: 0x0055B63D
		// (set) Token: 0x060028D2 RID: 10450 RVA: 0x0055D445 File Offset: 0x0055B645
		public int Id { get; private set; }

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x060028D3 RID: 10451 RVA: 0x0055D44E File Offset: 0x0055B64E
		// (set) Token: 0x060028D4 RID: 10452 RVA: 0x0055D456 File Offset: 0x0055B656
		public bool Connected { get; private set; }

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x060028D5 RID: 10453 RVA: 0x0055D45F File Offset: 0x0055B65F
		public bool IsDataAvailable
		{
			get
			{
				return this.ReceiveBufferSize > 0;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x060028D6 RID: 10454 RVA: 0x0055D46A File Offset: 0x0055B66A
		public int Available
		{
			get
			{
				return this.ReceiveBufferSize;
			}
		}

		// Token: 0x060028D8 RID: 10456 RVA: 0x0055D4D8 File Offset: 0x0055B6D8
		void ISocket.Close()
		{
			this.Connected = false;
			this.ConnectionFinished.Set();
			object obj = this.socketState;
			lock (obj)
			{
				if (this.ListenPortHandle != 0U)
				{
					GNS_API.CloseListen(this.ListenPortHandle);
					this.ListenPortHandle = 0U;
				}
				if (this.ConnectionHandle != 0U)
				{
					GNS_Socket gns_Socket;
					GNS_Socket.Connections.TryRemove(this.ConnectionHandle, out gns_Socket);
					GNS_API.CloseSocket(this.ConnectionHandle);
					this.ConnectionHandle = 0U;
				}
				if (this == GNS_Socket.ListenSocket)
				{
					GNS_Socket.ListenSocket = null;
				}
			}
		}

		// Token: 0x060028D9 RID: 10457 RVA: 0x0055D57C File Offset: 0x0055B77C
		bool ISocket.IsConnected()
		{
			return this.Connected;
		}

		// Token: 0x060028DA RID: 10458 RVA: 0x0055D584 File Offset: 0x0055B784
		void ISocket.Connect(RemoteAddress remote)
		{
			this.ConnectionFinished.Reset();
			IPAddress ipaddress = IPAddress.None;
			int num = 7777;
			if (remote.Type == AddressType.Tcp)
			{
				TcpAddress tcpAddress = (TcpAddress)remote;
				ipaddress = tcpAddress.Address;
				num = tcpAddress.Port;
			}
			object obj = this.socketState;
			lock (obj)
			{
				this.ConnectionHandle = GNS_API.ConnectString(string.Format("{0}:{1}", ipaddress.ToString(), num));
				if (this.ConnectionHandle == 0U)
				{
					throw new SocketException();
				}
				this.SetupBuffers();
				GNS_Socket.Connections[this.ConnectionHandle] = this;
			}
			this.ConnectionFinished.WaitOne();
			if (!this.Connected)
			{
				throw new SocketException();
			}
			this._remoteAddress = new TcpAddress(ipaddress, num);
		}

		// Token: 0x060028DB RID: 10459 RVA: 0x0055D660 File Offset: 0x0055B860
		private void SetupRemoteAddress()
		{
			IPAddress none = IPAddress.None;
			int port = 0;
			if (this.ConnectionHandle != 0U)
			{
				string socketAddresss = GNS_API.GetSocketAddresss(this.ConnectionHandle);
				if (!string.IsNullOrEmpty(socketAddresss))
				{
					int num = socketAddresss.LastIndexOf(':');
					string text = string.Empty;
					string text2 = string.Empty;
					if (num != -1)
					{
						text2 = socketAddresss.Substring(0, num);
						text = socketAddresss.Substring(num + 1);
					}
					if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text))
					{
						text2 = text2.Replace("[", "");
						text2 = text2.Replace("]", "");
						IPAddress.TryParse(text2, out none);
						int.TryParse(text, out port);
					}
				}
			}
			this._remoteAddress = new TcpAddress(none, port);
		}

		// Token: 0x060028DC RID: 10460 RVA: 0x0055D720 File Offset: 0x0055B920
		private void SetupBuffers()
		{
			if (this.ReceiveBuffer == null)
			{
				this.ReceiveBuffer = new byte[524288];
				this.ReceiveBufferSize = 0;
				for (int i = 0; i < 512; i++)
				{
					this.AvailableBuffers.Add(new GNS_Socket.DataEntry(i * 1024, 1024));
				}
			}
		}

		// Token: 0x060028DD RID: 10461 RVA: 0x0055D778 File Offset: 0x0055B978
		unsafe void ISocket.AsyncSend(byte[] data, int offset, int size, SocketSendCallback callback, object state)
		{
			object obj = this.socketState;
			lock (obj)
			{
				if (this.ConnectionHandle == 0U || !this.Connected)
				{
					throw new SocketException(-1);
				}
				int i = 0;
				fixed (byte[] array = data)
				{
					byte* ptr;
					if (data == null || array.Length == 0)
					{
						ptr = null;
					}
					else
					{
						ptr = &array[0];
					}
					byte* ptr2 = ptr + offset;
					while (i < size)
					{
						int num = Math.Min(size - i, 8192);
						GNS_API.SocketSend(this.ConnectionHandle, ptr2, num);
						ptr2 += num;
						i += num;
					}
				}
			}
			callback(state);
		}

		// Token: 0x060028DE RID: 10462 RVA: 0x0055D828 File Offset: 0x0055BA28
		void ISocket.AsyncReceive(byte[] data, int offset, int size, SocketReceiveCallback callback, object state)
		{
			byte[] receiveBuffer = this.ReceiveBuffer;
			lock (receiveBuffer)
			{
				int i = size;
				int receiveBufferSize = this.ReceiveBufferSize;
				if (i > receiveBufferSize)
				{
					i = receiveBufferSize;
				}
				int size2 = i;
				while (i > 0)
				{
					if (this.currentEntry.dataIndexOffset < 0)
					{
						this.currentEntry = this.Data.Take();
						this.currentEntryOffset = 0;
					}
					int num = Math.Min(i, this.currentEntry.dataLength - this.currentEntryOffset);
					Array.Copy(this.ReceiveBuffer, this.currentEntry.dataIndexOffset + this.currentEntryOffset, data, offset, num);
					this.currentEntryOffset += num;
					offset += num;
					if (this.currentEntryOffset == this.currentEntry.dataLength)
					{
						this.currentEntry.dataLength = 1024;
						this.AvailableBuffers.Add(this.currentEntry);
						this.currentEntry.dataIndexOffset = -1;
						this.currentEntry.dataLength = 0;
					}
					Interlocked.Add(ref this.ReceiveBufferSize, -num);
					i -= num;
				}
				callback(state, size2);
			}
		}

		// Token: 0x060028DF RID: 10463 RVA: 0x0055D970 File Offset: 0x0055BB70
		bool ISocket.IsDataAvailable()
		{
			return this.IsDataAvailable;
		}

		// Token: 0x060028E0 RID: 10464 RVA: 0x0055D978 File Offset: 0x0055BB78
		RemoteAddress ISocket.GetRemoteAddress()
		{
			return this._remoteAddress;
		}

		// Token: 0x060028E1 RID: 10465 RVA: 0x0055D980 File Offset: 0x0055BB80
		private void OnAccepted(ISocket client)
		{
			SocketConnectionAccepted listenerCallback = this._listenerCallback;
			if (listenerCallback != null)
			{
				listenerCallback(client);
			}
		}

		// Token: 0x060028E2 RID: 10466 RVA: 0x0055D9A0 File Offset: 0x0055BBA0
		bool ISocket.StartListening(SocketConnectionAccepted callback)
		{
			object obj = this.socketState;
			lock (obj)
			{
				this.SetupBuffers();
				this.ListenPortHandle = GNS_API.Listen(Netplay.ListenPort);
				if (this.ListenPortHandle == 0U)
				{
					return false;
				}
				GNS_Socket.ListenSocket = this;
				this._listenerCallback = callback;
			}
			return true;
		}

		// Token: 0x060028E3 RID: 10467 RVA: 0x0055DA0C File Offset: 0x0055BC0C
		void ISocket.StopListening()
		{
			object obj = this.socketState;
			lock (obj)
			{
				if (this.ListenPortHandle != 0U)
				{
					GNS_API.CloseListen(this.ListenPortHandle);
					this.ListenPortHandle = 0U;
				}
				this._listenerCallback = null;
				if (GNS_Socket.ListenSocket == this)
				{
					GNS_Socket.ListenSocket = null;
				}
			}
		}

		// Token: 0x060028E4 RID: 10468 RVA: 0x0055DA78 File Offset: 0x0055BC78
		public unsafe static void Update()
		{
			object updateLock = GNS_API.UpdateLock;
			lock (updateLock)
			{
				if (GNS_Socket.Connections.Count > 0 || GNS_Socket.ListenSocket != null)
				{
					if (!GNS_API.Started)
					{
						foreach (KeyValuePair<uint, GNS_Socket> keyValuePair in GNS_Socket.Connections)
						{
							if (keyValuePair.Value != null)
							{
								keyValuePair.Value.Connected = false;
								keyValuePair.Value.ConnectionFinished.Set();
							}
						}
						GNS_Socket.Connections.Clear();
					}
					else
					{
						uint[] array;
						uint* ptr;
						if ((array = GNS_Socket.ConnectionEventBuffer) == null || array.Length == 0)
						{
							ptr = null;
						}
						else
						{
							ptr = &array[0];
						}
						int num = GNS_API.ConnectionEvents(ptr, GNS_Socket.ConnectionEventBuffer.Length / 2);
						for (int i = 0; i < num; i++)
						{
							GNS_Socket.ProcessConnectionEvent(ptr[i * 2], ptr[i * 2 + 1]);
						}
						array = null;
					}
					int num2 = 0;
					byte[] array2;
					byte* transportBuffer;
					if ((array2 = GNS_Socket.TransportBuffer) == null || array2.Length == 0)
					{
						transportBuffer = null;
					}
					else
					{
						transportBuffer = &array2[0];
					}
					uint num3 = GNS_API.Recieve(transportBuffer, ref num2, 65536);
					array2 = null;
					while (num3 != 0U && num2 > 0)
					{
						try
						{
							GNS_Socket gns_Socket;
							GNS_Socket.Connections.TryGetValue(num3, out gns_Socket);
							if (gns_Socket != null)
							{
								int num4 = 0;
								int j = num2;
								while (j > 0)
								{
									int num5 = Math.Min(j, 1024);
									GNS_Socket.DataEntry dataEntry = gns_Socket.AvailableBuffers.Take();
									dataEntry.dataLength = num5;
									Array.Copy(GNS_Socket.TransportBuffer, num4, gns_Socket.ReceiveBuffer, dataEntry.dataIndexOffset, dataEntry.dataLength);
									gns_Socket.Data.Add(dataEntry);
									Interlocked.Add(ref gns_Socket.ReceiveBufferSize, num5);
									j -= num5;
									num4 += num5;
								}
							}
						}
						catch (Exception exception)
						{
							CrashWatcher.ReportNetworkException(exception);
						}
						byte* transportBuffer2;
						if ((array2 = GNS_Socket.TransportBuffer) == null || array2.Length == 0)
						{
							transportBuffer2 = null;
						}
						else
						{
							transportBuffer2 = &array2[0];
						}
						num3 = GNS_API.Recieve(transportBuffer2, ref num2, 65536);
						array2 = null;
					}
				}
			}
		}

		// Token: 0x060028E5 RID: 10469 RVA: 0x0055DCE4 File Offset: 0x0055BEE4
		private static void ProcessConnectionEvent(uint connectionEvent, uint connectionHandle)
		{
			if (connectionEvent == 1U)
			{
				GNS_Socket gns_Socket = null;
				GNS_Socket.Connections.TryGetValue(connectionHandle, out gns_Socket);
				if (gns_Socket != null)
				{
					gns_Socket.Connected = true;
					gns_Socket.ConnectionFinished.Set();
					return;
				}
				if (GNS_Socket.ListenSocket != null)
				{
					GNS_Socket gns_Socket2 = new GNS_Socket();
					gns_Socket2.ConnectionHandle = connectionHandle;
					gns_Socket2.SetupRemoteAddress();
					gns_Socket2.SetupBuffers();
					gns_Socket2.Connected = true;
					GNS_Socket.Connections[connectionHandle] = gns_Socket2;
					GNS_Socket.ListenSocket.OnAccepted(gns_Socket2);
					return;
				}
			}
			else if (connectionEvent == 2U)
			{
				GNS_Socket gns_Socket3 = null;
				GNS_Socket.Connections.TryGetValue(connectionHandle, out gns_Socket3);
				if (gns_Socket3 != null)
				{
					gns_Socket3.Connected = false;
					gns_Socket3.ConnectionFinished.Set();
				}
			}
		}

		// Token: 0x0400205E RID: 8286
		private const int Num1kBuffers = 512;

		// Token: 0x0400205F RID: 8287
		private const int NumTransmitBuffers = 512;

		// Token: 0x04002060 RID: 8288
		private BlockingCollection<GNS_Socket.DataEntry> Data = new BlockingCollection<GNS_Socket.DataEntry>(new ConcurrentQueue<GNS_Socket.DataEntry>(), 512);

		// Token: 0x04002061 RID: 8289
		private BlockingCollection<GNS_Socket.DataEntry> AvailableBuffers = new BlockingCollection<GNS_Socket.DataEntry>(new ConcurrentQueue<GNS_Socket.DataEntry>(), 512);

		// Token: 0x04002062 RID: 8290
		private const int TransportBufferSize = 65536;

		// Token: 0x04002063 RID: 8291
		private static readonly byte[] TransportBuffer = new byte[65536];

		// Token: 0x04002064 RID: 8292
		private static GNS_Socket ListenSocket = null;

		// Token: 0x04002065 RID: 8293
		private uint ConnectionHandle;

		// Token: 0x04002066 RID: 8294
		private uint ListenPortHandle;

		// Token: 0x04002067 RID: 8295
		private static ConcurrentDictionary<uint, GNS_Socket> Connections = new ConcurrentDictionary<uint, GNS_Socket>();

		// Token: 0x04002068 RID: 8296
		private byte[] ReceiveBuffer;

		// Token: 0x04002069 RID: 8297
		private int ReceiveBufferSize;

		// Token: 0x0400206A RID: 8298
		private const int MaximumReceiveBufferSize = 524288;

		// Token: 0x0400206B RID: 8299
		private GNS_Socket.DataEntry currentEntry = new GNS_Socket.DataEntry(-1, 0);

		// Token: 0x0400206C RID: 8300
		private int currentEntryOffset;

		// Token: 0x0400206D RID: 8301
		private ManualResetEvent ConnectionFinished = new ManualResetEvent(false);

		// Token: 0x0400206E RID: 8302
		private RemoteAddress _remoteAddress;

		// Token: 0x04002071 RID: 8305
		private object socketState = new object();

		// Token: 0x04002072 RID: 8306
		private SocketConnectionAccepted _listenerCallback;

		// Token: 0x04002073 RID: 8307
		private static uint[] ConnectionEventBuffer = new uint[256];

		// Token: 0x02000387 RID: 903
		public struct DataEntry
		{
			// Token: 0x060028E7 RID: 10471 RVA: 0x0055DDB5 File Offset: 0x0055BFB5
			public DataEntry(int indexOffset, int length)
			{
				this.dataIndexOffset = indexOffset;
				this.dataLength = length;
			}

			// Token: 0x04002074 RID: 8308
			public int dataIndexOffset;

			// Token: 0x04002075 RID: 8309
			public int dataLength;
		}
	}
}
