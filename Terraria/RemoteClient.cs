using System;
using System.Threading;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.Net.Sockets;
using Terraria.Testing;

namespace Terraria
{
	// Token: 0x0200005E RID: 94
	public class RemoteClient
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060003B4 RID: 948 RVA: 0x00045B9C File Offset: 0x00043D9C
		// (remove) Token: 0x060003B5 RID: 949 RVA: 0x00045BD0 File Offset: 0x00043DD0
		public static event Action<int, Point> NetSectionActivated;

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x00045C03 File Offset: 0x00043E03
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x00045C0B File Offset: 0x00043E0B
		public ISocket Socket { get; private set; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x00045C14 File Offset: 0x00043E14
		public RemoteClient.ConnStatus Status
		{
			get
			{
				return (RemoteClient.ConnStatus)this._status;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x00045C1E File Offset: 0x00043E1E
		public bool IsActive
		{
			get
			{
				return this.Status == RemoteClient.ConnStatus.Active;
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00045C29 File Offset: 0x00043E29
		public bool IsConnected()
		{
			return this.IsActive && this.Socket.IsConnected();
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060003BB RID: 955 RVA: 0x00045C40 File Offset: 0x00043E40
		public bool ReadBufferFull
		{
			get
			{
				return NetMessage.buffer[this.Id].RemainingReadBufferLength < this.ReadBuffer.Length;
			}
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00045C60 File Offset: 0x00043E60
		public void SpamUpdate()
		{
			if (!Netplay.SpamCheck)
			{
				this.SpamProjectile = 0f;
				this.SpamDeleteBlock = 0f;
				this.SpamAddBlock = 0f;
				this.SpamWater = 0f;
				return;
			}
			if (this.SpamProjectile > this.SpamProjectileMax)
			{
				NetMessage.BootPlayer(this.Id, NetworkText.FromKey("Net.CheatingProjectileSpam", new object[0]));
			}
			if (this.SpamAddBlock > this.SpamAddBlockMax)
			{
				NetMessage.BootPlayer(this.Id, NetworkText.FromKey("Net.CheatingTileSpam", new object[0]));
			}
			if (this.SpamDeleteBlock > this.SpamDeleteBlockMax)
			{
				NetMessage.BootPlayer(this.Id, NetworkText.FromKey("Net.CheatingTileRemovalSpam", new object[0]));
			}
			if (this.SpamWater > this.SpamWaterMax)
			{
				NetMessage.BootPlayer(this.Id, NetworkText.FromKey("Net.CheatingLiquidSpam", new object[0]));
			}
			this.SpamProjectile -= 0.4f;
			if (this.SpamProjectile < 0f)
			{
				this.SpamProjectile = 0f;
			}
			this.SpamAddBlock -= 0.3f;
			if (this.SpamAddBlock < 0f)
			{
				this.SpamAddBlock = 0f;
			}
			this.SpamDeleteBlock -= 5f;
			if (this.SpamDeleteBlock < 0f)
			{
				this.SpamDeleteBlock = 0f;
			}
			this.SpamWater -= 0.2f;
			if (this.SpamWater < 0f)
			{
				this.SpamWater = 0f;
			}
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00045DED File Offset: 0x00043FED
		public void SpamClear()
		{
			this.SpamProjectile = 0f;
			this.SpamAddBlock = 0f;
			this.SpamDeleteBlock = 0f;
			this.SpamWater = 0f;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00045E1C File Offset: 0x0004401C
		public static void CheckSection(int playerIndex, Vector2 position, int fluff = 1)
		{
			RemoteClient remoteClient = Netplay.Clients[playerIndex];
			if (remoteClient.CheckingSections)
			{
				return;
			}
			RemoteClient.CheckSection_ForClient(remoteClient, position, fluff);
			try
			{
				remoteClient.CheckingSections = true;
				for (int i = 0; i < 255; i++)
				{
					Player player = Main.player[i];
					if (player.active && player.spectating == playerIndex)
					{
						RemoteClient.CheckSection(i, position, fluff);
					}
				}
			}
			finally
			{
				remoteClient.CheckingSections = false;
			}
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00045E94 File Offset: 0x00044094
		private static void CheckSection_ForClient(RemoteClient client, Vector2 position, int fluff)
		{
			ActiveSections.CheckSection(position, fluff);
			int sectionX = Netplay.GetSectionX((int)(position.X / 16f));
			int sectionY = Netplay.GetSectionY((int)(position.Y / 16f));
			int num = 0;
			for (int i = sectionX - fluff; i < sectionX + fluff + 1; i++)
			{
				for (int j = sectionY - fluff; j < sectionY + fluff + 1; j++)
				{
					if (i >= 0 && i < Main.maxSectionsX && j >= 0 && j < Main.maxSectionsY)
					{
						bool flag = client.IsSectionActive(new Point(i, j));
						client.TileSectionsCheckTime[i, j] = Main.GameUpdateCount;
						if (!flag)
						{
							RemoteClient.NetSectionActivated(client.Id, new Point(i, j));
						}
						if (!client.TileSections[i, j])
						{
							num++;
						}
					}
				}
			}
			if (num > 0)
			{
				int number = num;
				NetMessage.SendData(9, client.Id, -1, Lang.inter[44].ToNetworkText(), number, 0f, 0f, 0f, 0, 0, 0);
				for (int k = sectionX - fluff; k < sectionX + fluff + 1; k++)
				{
					for (int l = sectionY - fluff; l < sectionY + fluff + 1; l++)
					{
						NetMessage.SendSection(client.Id, k, l);
					}
				}
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00045FD8 File Offset: 0x000441D8
		public bool SectionRange(int size, int firstX, int firstY)
		{
			for (int i = 0; i < 4; i++)
			{
				int num = firstX;
				int num2 = firstY;
				if (i == 1)
				{
					num += size;
				}
				if (i == 2)
				{
					num2 += size;
				}
				if (i == 3)
				{
					num += size;
					num2 += size;
				}
				int sectionX = Netplay.GetSectionX(num);
				int sectionY = Netplay.GetSectionY(num2);
				if (this.TileSections[sectionX, sectionY])
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00046033 File Offset: 0x00044233
		public bool IsSectionActive(Point sectionCoords)
		{
			sectionCoords = sectionCoords.ClampSectionCoords();
			return this.TileSectionsCheckTime[sectionCoords.X, sectionCoords.Y] + ActiveSections.SectionInactiveTime >= Main.GameUpdateCount;
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00046064 File Offset: 0x00044264
		public void Activate(ISocket socket)
		{
			this.Socket = socket;
			RemoteClient.ConnStatus connStatus = (RemoteClient.ConnStatus)Interlocked.CompareExchange(ref this._status, 1, 0);
			Invariant.Assert<int, RemoteClient.ConnStatus>(connStatus == RemoteClient.ConnStatus.Free, "Activated client slot {0} in state {1}", this.Id, connStatus);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0004609B File Offset: 0x0004429B
		public void RequestTermination(string reason)
		{
			Interlocked.CompareExchange(ref this._status, 2, 1);
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x000460AB File Offset: 0x000442AB
		public void ApproveTermination()
		{
			this.State = 0;
			Interlocked.CompareExchange(ref this._status, 3, 2);
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x000460C4 File Offset: 0x000442C4
		public void Reset()
		{
			if (this.Socket != null)
			{
				this.Socket.Close();
				while (this._isReading)
				{
					Thread.Yield();
				}
			}
			this.Socket = null;
			Array.Clear(this.TileSections, 0, this.TileSections.Length);
			Array.Clear(this.TileSectionsCheckTime, 0, this.TileSectionsCheckTime.Length);
			if (this.Id < 255)
			{
				Main.player[this.Id] = new Player();
			}
			this.TimeOutTimer = 0;
			this.State = 0;
			this._isReading = false;
			this.Kicked = false;
			this.IsAnnouncementCompleted = false;
			this.SpamClear();
			NetMessage.buffer[this.Id].Reset();
			Interlocked.Exchange(ref this._status, 0);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00046192 File Offset: 0x00044392
		public void ServerWriteCallBack(object state)
		{
			NetMessage.buffer[this.Id].spamCount--;
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x000461B0 File Offset: 0x000443B0
		public void Update()
		{
			if (!this.IsConnected())
			{
				this.RequestTermination("Connection Lost");
				return;
			}
			if (this._isReading)
			{
				return;
			}
			try
			{
				if (this.Socket.IsDataAvailable() && !this.ReadBufferFull)
				{
					this._isReading = true;
					this.Socket.AsyncReceive(this.ReadBuffer, 0, this.ReadBuffer.Length, new SocketReceiveCallback(this.ServerReadCallBack), null);
				}
			}
			catch
			{
				this._isReading = false;
				this.IsConnected();
				this.RequestTermination("Connection Lost (Exception caught from Socket.AsyncReceive)");
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00046254 File Offset: 0x00044454
		private void ServerReadCallBack(object state, int length)
		{
			if (!Netplay.Disconnect)
			{
				if (length == 0)
				{
					this.RequestTermination("ServerReadCallBack returned no data");
				}
				else
				{
					try
					{
						NetMessage.ReceiveBytes(this.ReadBuffer, length, this.Id);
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
			this._isReading = false;
		}

		// Token: 0x04000359 RID: 857
		public int Id;

		// Token: 0x0400035A RID: 858
		public string Name = "Anonymous";

		// Token: 0x0400035B RID: 859
		public bool Kicked;

		// Token: 0x0400035C RID: 860
		public bool IsAnnouncementCompleted;

		// Token: 0x0400035D RID: 861
		public int State;

		// Token: 0x0400035E RID: 862
		public int TimeOutTimer;

		// Token: 0x0400035F RID: 863
		private volatile int _status;

		// Token: 0x04000360 RID: 864
		public bool[,] TileSections = new bool[Main.maxTilesX / 200 + 1, Main.maxTilesY / 150 + 1];

		// Token: 0x04000361 RID: 865
		public uint[,] TileSectionsCheckTime = new uint[Main.maxTilesX / 200 + 1, Main.maxTilesY / 150 + 1];

		// Token: 0x04000362 RID: 866
		public bool CheckingSections;

		// Token: 0x04000363 RID: 867
		public byte[] ReadBuffer;

		// Token: 0x04000364 RID: 868
		public float SpamProjectile;

		// Token: 0x04000365 RID: 869
		public float SpamAddBlock;

		// Token: 0x04000366 RID: 870
		public float SpamDeleteBlock;

		// Token: 0x04000367 RID: 871
		public float SpamWater;

		// Token: 0x04000368 RID: 872
		public float SpamProjectileMax = 100f;

		// Token: 0x04000369 RID: 873
		public float SpamAddBlockMax = 100f;

		// Token: 0x0400036A RID: 874
		public float SpamDeleteBlockMax = 500f;

		// Token: 0x0400036B RID: 875
		public float SpamWaterMax = 50f;

		// Token: 0x0400036C RID: 876
		private volatile bool _isReading;

		// Token: 0x0200005F RID: 95
		public enum ConnStatus
		{
			// Token: 0x0400036E RID: 878
			Free,
			// Token: 0x0400036F RID: 879
			Active,
			// Token: 0x04000370 RID: 880
			PendingTermination,
			// Token: 0x04000371 RID: 881
			Terminated
		}
	}
}
