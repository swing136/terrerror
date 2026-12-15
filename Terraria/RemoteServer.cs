using System;
using System.IO;
using Terraria.Net.Sockets;

namespace Terraria
{
	// Token: 0x02000060 RID: 96
	public class RemoteServer
	{
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060003CA RID: 970 RVA: 0x0004634C File Offset: 0x0004454C
		public bool HideStatusTextPercent
		{
			get
			{
				return this.ServerSpecialFlags[0];
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060003CB RID: 971 RVA: 0x0004635A File Offset: 0x0004455A
		public bool StatusTextHasShadows
		{
			get
			{
				return this.ServerSpecialFlags[1];
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00046368 File Offset: 0x00044568
		public void ResetSpecialFlags()
		{
			this.ServerSpecialFlags = 0;
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060003CD RID: 973 RVA: 0x00046376 File Offset: 0x00044576
		public bool ReadBufferFull
		{
			get
			{
				return NetMessage.buffer[256].RemainingReadBufferLength < this.ReadBuffer.Length;
			}
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00046392 File Offset: 0x00044592
		public bool IsConnected()
		{
			return !this.PendingTermination && this.Socket.IsConnected();
		}

		// Token: 0x060003CF RID: 975 RVA: 0x000463A9 File Offset: 0x000445A9
		public void ClientWriteCallBack(object state)
		{
			NetMessage.buffer[256].spamCount--;
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x000463C4 File Offset: 0x000445C4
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

		// Token: 0x04000372 RID: 882
		public ISocket Socket = new TcpSocket();

		// Token: 0x04000373 RID: 883
		public bool IsActive;

		// Token: 0x04000374 RID: 884
		public volatile int State;

		// Token: 0x04000375 RID: 885
		public int TimeOutTimer;

		// Token: 0x04000376 RID: 886
		public bool PendingTermination;

		// Token: 0x04000377 RID: 887
		public bool IsReading;

		// Token: 0x04000378 RID: 888
		public byte[] ReadBuffer;

		// Token: 0x04000379 RID: 889
		public string StatusText;

		// Token: 0x0400037A RID: 890
		public int StatusCount;

		// Token: 0x0400037B RID: 891
		public int StatusMax;

		// Token: 0x0400037C RID: 892
		public BitsByte ServerSpecialFlags;
	}
}
