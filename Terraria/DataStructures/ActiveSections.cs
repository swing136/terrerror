using System;
using Microsoft.Xna.Framework;
using Terraria.Testing;

namespace Terraria.DataStructures
{
	// Token: 0x02000A79 RID: 2681
	public static class ActiveSections
	{
		// Token: 0x1400005A RID: 90
		// (add) Token: 0x06004F31 RID: 20273 RVA: 0x006D54DC File Offset: 0x006D36DC
		// (remove) Token: 0x06004F32 RID: 20274 RVA: 0x006D5510 File Offset: 0x006D3710
		public static event Action<Point> SectionActivated;

		// Token: 0x06004F33 RID: 20275 RVA: 0x006D5544 File Offset: 0x006D3744
		public static void CheckSection(Vector2 position, int fluff = 1)
		{
			int sectionX = Netplay.GetSectionX((int)(position.X / 16f));
			int sectionY = Netplay.GetSectionY((int)(position.Y / 16f));
			for (int i = sectionX - fluff; i < sectionX + fluff + 1; i++)
			{
				for (int j = sectionY - fluff; j < sectionY + fluff + 1; j++)
				{
					if (i >= 0 && i < Main.maxSectionsX && j >= 0 && j < Main.maxSectionsY)
					{
						bool flag = ActiveSections.IsSectionActive(new Point(i, j));
						ActiveSections.LastActiveTime[i, j] = Main.GameUpdateCount;
						if (!flag)
						{
							ActiveSections.SectionActivated(new Point(i, j));
						}
					}
				}
			}
		}

		// Token: 0x06004F34 RID: 20276 RVA: 0x006D55E3 File Offset: 0x006D37E3
		public static bool IsSectionActive(Point sectionCoords)
		{
			sectionCoords = sectionCoords.ClampSectionCoords();
			return ActiveSections.LastActiveTime[sectionCoords.X, sectionCoords.Y] + ActiveSections.SectionInactiveTime >= Main.GameUpdateCount;
		}

		// Token: 0x06004F35 RID: 20277 RVA: 0x006D5613 File Offset: 0x006D3813
		public static int TimeTillInactive(Point sectionCoords)
		{
			sectionCoords = sectionCoords.ClampSectionCoords();
			return (int)Math.Max(0L, (long)((ulong)(ActiveSections.LastActiveTime[sectionCoords.X, sectionCoords.Y] + ActiveSections.SectionInactiveTime) - (ulong)Main.GameUpdateCount));
		}

		// Token: 0x06004F36 RID: 20278 RVA: 0x006D5649 File Offset: 0x006D3849
		public static void Reset()
		{
			Array.Clear(ActiveSections.LastActiveTime, 0, ActiveSections.LastActiveTime.Length);
		}

		// Token: 0x06004F37 RID: 20279 RVA: 0x006D5660 File Offset: 0x006D3860
		public static Point ClampSectionCoords(this Point point)
		{
			return new Point(Utils.Clamp<int>(point.X, 0, Main.maxSectionsX), Utils.Clamp<int>(point.Y, 0, Main.maxSectionsY));
		}

		// Token: 0x06004F38 RID: 20280 RVA: 0x006D5689 File Offset: 0x006D3889
		internal static void AddGameplaySnapshotComponents()
		{
			StateSnapshot.Gameplay.AddCollection("ActiveSections.LastActiveTime", ActiveSections.LastActiveTime);
		}

		// Token: 0x04007684 RID: 30340
		public static readonly uint SectionInactiveTime = 60U;

		// Token: 0x04007685 RID: 30341
		private static uint[,] LastActiveTime = new uint[Main.maxTilesX / 200 + 1, Main.maxTilesY / 150 + 1];
	}
}
