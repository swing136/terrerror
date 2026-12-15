using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.Events
{
	// Token: 0x020008E8 RID: 2280
	public class CultistRitual
	{
		// Token: 0x0600463F RID: 17983 RVA: 0x00672200 File Offset: 0x00670400
		public static void UpdateTime()
		{
			if (Main.netMode == 1)
			{
				return;
			}
			CultistRitual.delay -= Main.dayRate;
			if (CultistRitual.delay < 0)
			{
				CultistRitual.delay = 0;
			}
			CultistRitual.recheck -= Main.dayRate;
			if (CultistRitual.recheck < 0)
			{
				CultistRitual.recheck = 0;
			}
			if (CultistRitual.delay == 0 && CultistRitual.recheck == 0)
			{
				CultistRitual.recheck = 600;
				if (NPC.AnyDanger(false, false, false))
				{
					CultistRitual.recheck *= 6;
					return;
				}
				CultistRitual.TrySpawning(Main.dungeonX, Main.dungeonY, false);
			}
		}

		// Token: 0x06004640 RID: 17984 RVA: 0x00672292 File Offset: 0x00670492
		public static void CultistSlain()
		{
			CultistRitual.delay -= 3600;
		}

		// Token: 0x06004641 RID: 17985 RVA: 0x006722A4 File Offset: 0x006704A4
		public static void TabletDestroyed()
		{
			CultistRitual.delay = 43200;
		}

		// Token: 0x06004642 RID: 17986 RVA: 0x006722B0 File Offset: 0x006704B0
		public static bool TrySpawning(int x, int y, bool force = false)
		{
			if (x < 0 || y < 0 || x >= Main.maxTilesX || y >= Main.maxTilesY)
			{
				return false;
			}
			if (!force && (WorldGen.PlayerLOS(x - 6, y) || WorldGen.PlayerLOS(x + 6, y)))
			{
				return false;
			}
			if (!CultistRitual.CheckRitual(x, y, force))
			{
				return false;
			}
			NPC.NewNPC(new EntitySource_WorldEvent(), x * 16 + 8, (y - 4) * 16 - 8, 437, 0, 0f, 0f, 0f, 0f, 255);
			return true;
		}

		// Token: 0x06004643 RID: 17987 RVA: 0x00672338 File Offset: 0x00670538
		private static bool CheckRitual(int x, int y, bool force = false)
		{
			if (!force && (CultistRitual.delay != 0 || !Main.hardMode || !NPC.downedGolemBoss || !NPC.downedBoss3))
			{
				return false;
			}
			if (y < 7 || WorldGen.SolidTile(Main.tile[x, y - 7]))
			{
				return false;
			}
			if (!force && NPC.AnyNPCs(437))
			{
				return false;
			}
			Vector2 center = new Vector2((float)(x * 16 + 8), (float)(y * 16 - 64 - 8 - 27));
			Point[] array = null;
			return CultistRitual.CheckFloor(center, out array);
		}

		// Token: 0x06004644 RID: 17988 RVA: 0x006723BC File Offset: 0x006705BC
		public static bool CheckFloor(Vector2 Center, out Point[] spawnPoints)
		{
			Point[] array = new Point[4];
			int num = 0;
			Point point = Center.ToTileCoordinates();
			for (int i = -5; i <= 5; i += 2)
			{
				if (i != -1 && i != 1)
				{
					for (int j = -5; j < 12; j++)
					{
						int num2 = point.X + i * 2;
						int num3 = point.Y + j;
						if ((WorldGen.SolidTile(num2, num3, false) || TileID.Sets.Platforms[(int)Framing.GetTileSafely(num2, num3).type]) && (!Collision.SolidTiles(num2 - 1, num2 + 1, num3 - 3, num3 - 1) || (!Collision.SolidTiles(num2, num2, num3 - 3, num3 - 1) && !Collision.SolidTiles(num2 + 1, num2 + 1, num3 - 3, num3 - 2) && !Collision.SolidTiles(num2 - 1, num2 - 1, num3 - 3, num3 - 2))))
						{
							array[num++] = new Point(num2, num3);
							break;
						}
					}
				}
			}
			if (num != 4)
			{
				spawnPoints = null;
				return false;
			}
			spawnPoints = array;
			return true;
		}

		// Token: 0x06004645 RID: 17989 RVA: 0x006724C8 File Offset: 0x006706C8
		public static bool CheckFloor2(Vector2 Center, out Point[] spawnPoints)
		{
			Point[] array = new Point[2];
			int num = 0;
			Point point = Center.ToTileCoordinates();
			for (int i = -3; i <= 3; i += 2)
			{
				if (i != -1 && i != 1)
				{
					for (int j = -5; j < 12; j++)
					{
						int num2 = point.X + i * 2;
						int num3 = point.Y + j;
						if ((WorldGen.SolidTile(num2, num3, false) || TileID.Sets.Platforms[(int)Framing.GetTileSafely(num2, num3).type]) && (!Collision.SolidTiles(num2 - 1, num2 + 1, num3 - 3, num3 - 1) || (!Collision.SolidTiles(num2, num2, num3 - 3, num3 - 1) && !Collision.SolidTiles(num2 + 1, num2 + 1, num3 - 3, num3 - 2) && !Collision.SolidTiles(num2 - 1, num2 - 1, num3 - 3, num3 - 2))))
						{
							array[num++] = new Point(num2, num3);
							break;
						}
					}
				}
			}
			if (num != 2)
			{
				spawnPoints = null;
				return false;
			}
			spawnPoints = array;
			return true;
		}

		// Token: 0x040070FB RID: 28923
		public const int delayStart = 86400;

		// Token: 0x040070FC RID: 28924
		public const int respawnDelay = 43200;

		// Token: 0x040070FD RID: 28925
		private const int timePerCultist = 3600;

		// Token: 0x040070FE RID: 28926
		private const int recheckStart = 600;

		// Token: 0x040070FF RID: 28927
		public static int delay;

		// Token: 0x04007100 RID: 28928
		public static int recheck;
	}
}
