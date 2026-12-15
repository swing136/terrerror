using System;
using System.Threading;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.Net.Sockets;
using Terraria.Testing;

namespace Terraria
{
	// Token: 0x02000085 RID: 133
	public class RemoteClient
	{
		// Token: 0x1400000C RID: 12
		// (add) Token: 0x0600091E RID: 2334 RVA: 0x00162DC4 File Offset: 0x00160FC4
		// (remove) Token: 0x0600091F RID: 2335 RVA: 0x00162DF8 File Offset: 0x00160FF8
		public static event Action<int, Point> NetSectionActivated;

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x00162E2B File Offset: 0x0016102B
		// (set) Token: 0x06000921 RID: 2337 RVA: 0x00162E33 File Offset: 0x00161033
		public ISocket Socket { get; private set; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x00162E3C File Offset: 0x0016103C
		public RemoteClient.ConnStatus Status
		{
			get
			{
				return (RemoteClient.ConnStatus)this._status;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x00162E46 File Offset: 0x00161046
		public bool IsActive
		{
			get
			{
				return this.Status == RemoteClient.ConnStatus.Active;
			}
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x00162E51 File Offset: 0x00161051
		public bool IsConnected()
		{
			return this.IsActive && this.Socket.IsConnected();
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x00162E68 File Offset: 0x00161068
		public bool ReadBufferFull
		{
			get
			{
				return NetMessage.buffer[this.Id].RemainingReadBufferLength < this.ReadBuffer.Length;
			}
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00162E88 File Offset: 0x00161088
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

		// Token: 0x06000927 RID: 2343 RVA: 0x00163015 File Offset: 0x00161215
		public void SpamClear()
		{
			this.SpamProjectile = 0f;
			this.SpamAddBlock = 0f;
			this.SpamDeleteBlock = 0f;
			this.SpamWater = 0f;
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x00163044 File Offset: 0x00161244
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

		// Token: 0x06000929 RID: 2345 RVA: 0x001630BC File Offset: 0x001612BC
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

		// Token: 0x0600092A RID: 2346 RVA: 0x00163200 File Offset: 0x00161400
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

		// Token: 0x0600092B RID: 2347 RVA: 0x0016325B File Offset: 0x0016145B
		public bool IsSectionActive(Point sectionCoords)
		{
			sectionCoords = sectionCoords.ClampSectionCoords();
			return this.TileSectionsCheckTime[sectionCoords.X, sectionCoords.Y] + ActiveSections.SectionInactiveTime >= Main.GameUpdateCount;
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0016328C File Offset: 0x0016148C
		public void Activate(ISocket socket)
		{
			this.Socket = socket;
			RemoteClient.ConnStatus connStatus = (RemoteClient.ConnStatus)Interlocked.CompareExchange(ref this._status, 1, 0);
			Invariant.Assert<int, RemoteClient.ConnStatus>(connStatus == RemoteClient.ConnStatus.Free, "Activated client slot {0} in state {1}", this.Id, connStatus);
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x001632C3 File Offset: 0x001614C3
		public void RequestTermination(string reason)
		{
			Interlocked.CompareExchange(ref this._status, 2, 1);
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x001632D3 File Offset: 0x001614D3
		public void ApproveTermination()
		{
			this.State = 0;
			Interlocked.CompareExchange(ref this._status, 3, 2);
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x001632EC File Offset: 0x001614EC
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

		// Token: 0x06000930 RID: 2352 RVA: 0x001633BA File Offset: 0x001615BA
		public void ServerWriteCallBack(object state)
		{
			NetMessage.buffer[this.Id].spamCount--;
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x001633D8 File Offset: 0x001615D8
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

		// Token: 0x06000932 RID: 2354 RVA: 0x0016347C File Offset: 0x0016167C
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

		// Token: 0x040009BA RID: 2490
		public int Id;

		// Token: 0x040009BB RID: 2491
		public string Name = "Anonymous";

		// Token: 0x040009BC RID: 2492
		public bool Kicked;

		// Token: 0x040009BD RID: 2493
		public bool IsAnnouncementCompleted;

		// Token: 0x040009BE RID: 2494
		public int State;

		// Token: 0x040009BF RID: 2495
		public int TimeOutTimer;

		// Token: 0x040009C0 RID: 2496
		private volatile int _status;

		// Token: 0x040009C1 RID: 2497
		public bool[,] TileSections = new bool[Main.maxTilesX / 200 + 1, Main.maxTilesY / 150 + 1];

		// Token: 0x040009C2 RID: 2498
		public uint[,] TileSectionsCheckTime = new uint[Main.maxTilesX / 200 + 1, Main.maxTilesY / 150 + 1];

		// Token: 0x040009C3 RID: 2499
		public bool CheckingSections;

		// Token: 0x040009C4 RID: 2500
		public byte[] ReadBuffer;

		// Token: 0x040009C5 RID: 2501
		public float SpamProjectile;

		// Token: 0x040009C6 RID: 2502
		public float SpamAddBlock;

		// Token: 0x040009C7 RID: 2503
		public float SpamDeleteBlock;

		// Token: 0x040009C8 RID: 2504
		public float SpamWater;

		// Token: 0x040009C9 RID: 2505
		public float SpamProjectileMax = 100f;

		// Token: 0x040009CA RID: 2506
		public float SpamAddBlockMax = 100f;

		// Token: 0x040009CB RID: 2507
		public float SpamDeleteBlockMax = 500f;

		// Token: 0x040009CC RID: 2508
		public float SpamWaterMax = 50f;

		// Token: 0x040009CD RID: 2509
		private volatile bool _isReading;

		// Token: 0x02000086 RID: 134
		public enum ConnStatus
		{
			// Token: 0x040009CF RID: 2511
			Free,
			// Token: 0x040009D0 RID: 2512
			Active,
			// Token: 0x040009D1 RID: 2513
			PendingTermination,
			// Token: 0x040009D2 RID: 2514
			Terminated
		}
	}
}
