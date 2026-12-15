using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.Enums;

namespace Terraria.GameContent.Events
{
	// Token: 0x020008E1 RID: 2273
	public class MysticLogFairiesEvent
	{
		// Token: 0x060045D6 RID: 17878 RVA: 0x0066D4F6 File Offset: 0x0066B6F6
		public void WorldClear()
		{
			this._canSpawnFairies = false;
			this._delayUntilNextAttempt = 0;
			this._stumpCoords.Clear();
		}

		// Token: 0x060045D7 RID: 17879 RVA: 0x0066D511 File Offset: 0x0066B711
		public void StartWorld()
		{
			if (Main.netMode == 1)
			{
				return;
			}
			this.ScanWholeOverworldForLogs();
		}

		// Token: 0x060045D8 RID: 17880 RVA: 0x0066D522 File Offset: 0x0066B722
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

		// Token: 0x060045D9 RID: 17881 RVA: 0x0066D544 File Offset: 0x0066B744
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

		// Token: 0x060045DA RID: 17882 RVA: 0x0066D599 File Offset: 0x0066B799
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

		// Token: 0x060045DB RID: 17883 RVA: 0x0066D5D0 File Offset: 0x0066B7D0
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

		// Token: 0x060045DC RID: 17884 RVA: 0x0066D511 File Offset: 0x0066B711
		public void FallenLogDestroyed()
		{
			if (Main.netMode == 1)
			{
				return;
			}
			this.ScanWholeOverworldForLogs();
		}

		// Token: 0x060045DD RID: 17885 RVA: 0x0066D7A4 File Offset: 0x0066B9A4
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

		// Token: 0x060045DE RID: 17886 RVA: 0x0066D8B8 File Offset: 0x0066BAB8
		private Point GetStumpTopLeft(Point stumpRandomPoint)
		{
			Tile tile = Main.tile[stumpRandomPoint.X, stumpRandomPoint.Y];
			Point result = stumpRandomPoint;
			result.X -= (int)(tile.frameX / 18);
			result.Y -= (int)(tile.frameY / 18);
			return result;
		}

		// Token: 0x060045DF RID: 17887 RVA: 0x0066D908 File Offset: 0x0066BB08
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

		// Token: 0x040070D0 RID: 28880
		private bool _canSpawnFairies;

		// Token: 0x040070D1 RID: 28881
		private int _delayUntilNextAttempt;

		// Token: 0x040070D2 RID: 28882
		private const int DELAY_BETWEEN_ATTEMPTS = 60;

		// Token: 0x040070D3 RID: 28883
		private List<Point> _stumpCoords = new List<Point>();
	}
}
