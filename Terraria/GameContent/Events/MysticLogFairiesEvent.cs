using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.Enums;

namespace Terraria.GameContent.Events
{
	// Token: 0x020009E8 RID: 2536
	public class MysticLogFairiesEvent
	{
		// Token: 0x06004BE1 RID: 19425 RVA: 0x006BBEDE File Offset: 0x006BA0DE
		public void WorldClear()
		{
			this._canSpawnFairies = false;
			this._delayUntilNextAttempt = 0;
			this._stumpCoords.Clear();
		}

		// Token: 0x06004BE2 RID: 19426 RVA: 0x006BBEF9 File Offset: 0x006BA0F9
		public void StartWorld()
		{
			if (Main.netMode == 1)
			{
				return;
			}
			this.ScanWholeOverworldForLogs();
		}

		// Token: 0x06004BE3 RID: 19427 RVA: 0x006BBF0A File Offset: 0x006BA10A
		public void StartNight()
		{
			if (Main.netMode == 1)
			{
				return;
			}
			this._canSpawnFairies = true;
			this._delayUntilNextAttempt = 0;
			this.ScanWholeOverworldForLogs();
		}

		// Token: 0x06004BE4 RID: 19428 RVA: 0x006BBF2C File Offset: 0x006BA12C
		public void UpdateTime()
		{
			if (Main.netMode == 1)
			{
				return;
			}
			if (!this._canSpawnFairies || !this.IsAGoodTime())
			{
				return;
			}
			this._delayUntilNextAttempt = Math.Max(0, this._delayUntilNextAttempt - Main.dayRate);
			if (this._delayUntilNextAttempt == 0)
			{
				this._delayUntilNextAttempt = 60;
				this.TrySpawningFairies();
			}
		}

		// Token: 0x06004BE5 RID: 19429 RVA: 0x006BBF81 File Offset: 0x006BA181
		private bool IsAGoodTime()
		{
			if (Main.dayTime)
			{
				return false;
			}
			if (!Main.remixWorld)
			{
				if (Main.time < 6480.0000965595245)
				{
					return false;
				}
				if (Main.time > 25920.000386238098)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06004BE6 RID: 19430 RVA: 0x006BBFB8 File Offset: 0x006BA1B8
		private void TrySpawningFairies()
		{
			if (Main.maxRaining > 0f || Main.bloodMoon || NPC.MoonLordCountdown > 0 || Main.snowMoon || Main.pumpkinMoon || Main.invasionType > 0)
			{
				return;
			}
			if (this._stumpCoords.Count == 0)
			{
				return;
			}
			int oneOverSpawnChance = this.GetOneOverSpawnChance();
			bool flag = false;
			for (int i = 0; i < Main.dayRate; i++)
			{
				if (Main.rand.Next(oneOverSpawnChance) == 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
			int index = Main.rand.Next(this._stumpCoords.Count);
			Point point = this._stumpCoords[index];
			Vector2 vector = point.ToWorldCoordinates(24f, 8f);
			vector.Y -= 50f;
			if (WorldGen.PlayerLOS(point.X, point.Y))
			{
				return;
			}
			int num = Main.rand.Next(1, 4);
			if (Main.rand.Next(7) == 0)
			{
				num++;
			}
			int type = (int)Utils.SelectRandom<short>(Main.rand, new short[]
			{
				585,
				584,
				583
			});
			for (int j = 0; j < num; j++)
			{
				type = (int)Utils.SelectRandom<short>(Main.rand, new short[]
				{
					585,
					584,
					583
				});
				if (Main.tenthAnniversaryWorld && Main.rand.Next(4) != 0)
				{
					type = 583;
				}
				int num2 = NPC.NewNPC(new EntitySource_WorldEvent(), (int)vector.X, (int)vector.Y, type, 0, 0f, 0f, 0f, 0f, 255);
				if (Main.netMode == 2 && num2 < Main.maxNPCs)
				{
					NetMessage.SendData(23, -1, -1, null, num2, 0f, 0f, 0f, 0, 0, 0);
				}
			}
			this._canSpawnFairies = false;
		}

		// Token: 0x06004BE7 RID: 19431 RVA: 0x006BBEF9 File Offset: 0x006BA0F9
		public void FallenLogDestroyed()
		{
			if (Main.netMode == 1)
			{
				return;
			}
			this.ScanWholeOverworldForLogs();
		}

		// Token: 0x06004BE8 RID: 19432 RVA: 0x006BC18C File Offset: 0x006BA38C
		private void ScanWholeOverworldForLogs()
		{
			this._stumpCoords.Clear();
			NPC.Spawner.fairyLog = false;
			int num = (int)Main.worldSurface - 10;
			int num2 = 100;
			int num3 = 100;
			int num4 = Main.maxTilesX - 100;
			if (Main.remixWorld)
			{
				num = Main.maxTilesY - 350;
				num2 = (int)Main.rockLayer;
			}
			int num5 = 3;
			int num6 = 2;
			List<Point> list = new List<Point>();
			for (int i = num3; i < num4; i += num5)
			{
				for (int j = num; j >= num2; j -= num6)
				{
					Tile tile = Main.tile[i, j];
					if (tile.active() && tile.type == 488 && tile.liquid == 0)
					{
						list.Add(new Point(i, j));
						NPC.Spawner.fairyLog = true;
					}
				}
			}
			foreach (Point stumpRandomPoint in list)
			{
				this._stumpCoords.Add(this.GetStumpTopLeft(stumpRandomPoint));
			}
		}

		// Token: 0x06004BE9 RID: 19433 RVA: 0x006BC2A0 File Offset: 0x006BA4A0
		private Point GetStumpTopLeft(Point stumpRandomPoint)
		{
			Tile tile = Main.tile[stumpRandomPoint.X, stumpRandomPoint.Y];
			Point result = stumpRandomPoint;
			result.X -= (int)(tile.frameX / 18);
			result.Y -= (int)(tile.frameY / 18);
			return result;
		}

		// Token: 0x06004BEA RID: 19434 RVA: 0x006BC2F0 File Offset: 0x006BA4F0
		private int GetOneOverSpawnChance()
		{
			MoonPhase moonPhase = Main.GetMoonPhase();
			int num;
			if (moonPhase == MoonPhase.Full || moonPhase == MoonPhase.Empty)
			{
				num = 3600;
			}
			else
			{
				num = 10800;
			}
			return num / 60;
		}

		// Token: 0x040074E7 RID: 29927
		private bool _canSpawnFairies;

		// Token: 0x040074E8 RID: 29928
		private int _delayUntilNextAttempt;

		// Token: 0x040074E9 RID: 29929
		private const int DELAY_BETWEEN_ATTEMPTS = 60;

		// Token: 0x040074EA RID: 29930
		private List<Point> _stumpCoords = new List<Point>();
	}
}
