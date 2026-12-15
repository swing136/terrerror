using System;
using System.IO;
using Terraria.Net.Sockets;

namespace Terraria
{
	// Token: 0x02000087 RID: 135
	public class RemoteServer
	{
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x00163574 File Offset: 0x00161774
		public bool HideStatusTextPercent
		{
			get
			{
				return this.ServerSpecialFlags[0];
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x00163582 File Offset: 0x00161782
		public bool StatusTextHasShadows
		{
			get
			{
				return this.ServerSpecialFlags[1];
			}
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x00163590 File Offset: 0x00161790
		public void ResetSpecialFlags()
		{
			this.ServerSpecialFlags = 0;
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x0016359E File Offset: 0x0016179E
		public bool ReadBufferFull
		{
			get
			{
				return NetMessage.buffer[256].RemainingReadBufferLength < this.ReadBuffer.Length;
			}
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x001635BA File Offset: 0x001617BA
		public bool IsConnected()
		{
			return !this.PendingTermination && this.Socket.IsConnected();
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x001635D1 File Offset: 0x001617D1
		public void ClientWriteCallBack(object state)
		{
			NetMessage.buffer[256].spamCount--;
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x001635EC File Offset: 0x001617EC
		public void ClientReadCallBack(object state, int streamLength)
		{
			try
			{
				if (!Netplay.Disconnect)
				{
					if (streamLength == 0)
					{
						this.PendingTermination = true;
					}
					else
					{
						try
						{
							NetMessage.ReceiveBytes(this.ReadBuffer, streamLength, 256);
						}
						catch
						{
							if (!Main.ignoreErrors)
							{
								throw;
							}
						}
					}
				}
				this.IsReading = false;
			}
			catch (Exception value)
			{
				try
				{
					using (StreamWriter streamWriter = new StreamWriter("client-crashlog.txt", true))
					{
						streamWriter.WriteLine(DateTime.Now);
						streamWriter.WriteLine(value);
						streamWriter.WriteLine("");
					}
				}
				catch
				{
				}
				Netplay.Disconnect = true;
			}
		}

		// Token: 0x040009D3 RID: 2515
		public ISocket Socket = new TcpSocket();

		// Token: 0x040009D4 RID: 2516
		public bool IsActive;

		// Token: 0x040009D5 RID: 2517
		public volatile int State;

		// Token: 0x040009D6 RID: 2518
		public int TimeOutTimer;

		// Token: 0x040009D7 RID: 2519
		public bool PendingTermination;

		// Token: 0x040009D8 RID: 2520
		public bool IsReading;

		// Token: 0x040009D9 RID: 2521
		public byte[] ReadBuffer;

		// Token: 0x040009DA RID: 2522
		public string StatusText;

		// Token: 0x040009DB RID: 2523
		public int StatusCount;

		// Token: 0x040009DC RID: 2524
		public int StatusMax;

		// Token: 0x040009DD RID: 2525
		public BitsByte ServerSpecialFlags;
	}
}
