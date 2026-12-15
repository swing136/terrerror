using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Terraria.Utilities;

namespace Terraria.Net.Sockets
{
	// Token: 0x02000367 RID: 871
	public class GNS_Socket : ISocket
	{
		// Token: 0x1700032A RID: 810
		// (get) Token: 0x060026DF RID: 9951 RVA: 0x005411CE File Offset: 0x0053F3CE
		// (set) Token: 0x060026E0 RID: 9952 RVA: 0x005411D6 File Offset: 0x0053F3D6
		public int Id { get; private set; }

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x060026E1 RID: 9953 RVA: 0x005411DF File Offset: 0x0053F3DF
		// (set) Token: 0x060026E2 RID: 9954 RVA: 0x005411E7 File Offset: 0x0053F3E7
		public bool Connected { get; private set; }

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x060026E3 RID: 9955 RVA: 0x005411F0 File Offset: 0x0053F3F0
		public bool IsDataAvailable
		{
			get
			{
				return this.ReceiveBufferSize > 0;
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x060026E4 RID: 9956 RVA: 0x005411FB File Offset: 0x0053F3FB
		public int Available
		{
			get
			{
				return this.ReceiveBufferSize;
			}
		}

		// Token: 0x060026E6 RID: 9958 RVA: 0x00541268 File Offset: 0x0053F468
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

		// Token: 0x060026E7 RID: 9959 RVA: 0x0054130C File Offset: 0x0053F50C
		bool ISocket.IsConnected()
		{
			return this.Connected;
		}

		// Token: 0x060026E8 RID: 9960 RVA: 0x00541314 File Offset: 0x0053F514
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

		// Token: 0x060026E9 RID: 9961 RVA: 0x005413F0 File Offset: 0x0053F5F0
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

		// Token: 0x060026EA RID: 9962 RVA: 0x005414B0 File Offset: 0x0053F6B0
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

		// Token: 0x060026EB RID: 9963 RVA: 0x00541508 File Offset: 0x0053F708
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

		// Token: 0x060026EC RID: 9964 RVA: 0x005415B8 File Offset: 0x0053F7B8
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

		// Token: 0x060026ED RID: 9965 RVA: 0x00541700 File Offset: 0x0053F900
		bool ISocket.IsDataAvailable()
		{
			return this.IsDataAvailable;
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x00541708 File Offset: 0x0053F908
		RemoteAddress ISocket.GetRemoteAddress()
		{
			return this._remoteAddress;
		}

		// Token: 0x060026EF RID: 9967 RVA: 0x00541710 File Offset: 0x0053F910
		private void OnAccepted(ISocket client)
		{
			SocketConnectionAccepted listenerCallback = this._listenerCallback;
			if (listenerCallback != null)
			{
				listenerCallback(client);
			}
		}

		// Token: 0x060026F0 RID: 9968 RVA: 0x00541730 File Offset: 0x0053F930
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

		// Token: 0x060026F1 RID: 9969 RVA: 0x0054179C File Offset: 0x0053F99C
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

		// Token: 0x060026F2 RID: 9970 RVA: 0x00541808 File Offset: 0x0053FA08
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

		// Token: 0x060026F3 RID: 9971 RVA: 0x00541A74 File Offset: 0x0053FC74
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

		// Token: 0x04001F05 RID: 7941
		private const int Num1kBuffers = 512;

		// Token: 0x04001F06 RID: 7942
		private const int NumTransmitBuffers = 512;

		// Token: 0x04001F07 RID: 7943
		private BlockingCollection<GNS_Socket.DataEntry> Data = new BlockingCollection<GNS_Socket.DataEntry>(new ConcurrentQueue<GNS_Socket.DataEntry>(), 512);

		// Token: 0x04001F08 RID: 7944
		private BlockingCollection<GNS_Socket.DataEntry> AvailableBuffers = new BlockingCollection<GNS_Socket.DataEntry>(new ConcurrentQueue<GNS_Socket.DataEntry>(), 512);

		// Token: 0x04001F09 RID: 7945
		private const int TransportBufferSize = 65536;

		// Token: 0x04001F0A RID: 7946
		private static readonly byte[] TransportBuffer = new byte[65536];

		// Token: 0x04001F0B RID: 7947
		private static GNS_Socket ListenSocket = null;

		// Token: 0x04001F0C RID: 7948
		private uint ConnectionHandle;

		// Token: 0x04001F0D RID: 7949
		private uint ListenPortHandle;

		// Token: 0x04001F0E RID: 7950
		private static ConcurrentDictionary<uint, GNS_Socket> Connections = new ConcurrentDictionary<uint, GNS_Socket>();

		// Token: 0x04001F0F RID: 7951
		private byte[] ReceiveBuffer;

		// Token: 0x04001F10 RID: 7952
		private int ReceiveBufferSize;

		// Token: 0x04001F11 RID: 7953
		private const int MaximumReceiveBufferSize = 524288;

		// Token: 0x04001F12 RID: 7954
		private GNS_Socket.DataEntry currentEntry = new GNS_Socket.DataEntry(-1, 0);

		// Token: 0x04001F13 RID: 7955
		private int currentEntryOffset;

		// Token: 0x04001F14 RID: 7956
		private ManualResetEvent ConnectionFinished = new ManualResetEvent(false);

		// Token: 0x04001F15 RID: 7957
		private RemoteAddress _remoteAddress;

		// Token: 0x04001F18 RID: 7960
		private object socketState = new object();

		// Token: 0x04001F19 RID: 7961
		private SocketConnectionAccepted _listenerCallback;

		// Token: 0x04001F1A RID: 7962
		private static uint[] ConnectionEventBuffer = new uint[256];

		// Token: 0x02000368 RID: 872
		public struct DataEntry
		{
			// Token: 0x060026F5 RID: 9973 RVA: 0x00541B45 File Offset: 0x0053FD45
			public DataEntry(int indexOffset, int length)
			{
				this.dataIndexOffset = indexOffset;
				this.dataLength = length;
			}

			// Token: 0x04001F1B RID: 7963
			public int dataIndexOffset;

			// Token: 0x04001F1C RID: 7964
			public int dataLength;
		}
	}
}
