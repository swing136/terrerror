using System;
using Microsoft.Xna.Framework;
using Terraria.Testing;

namespace Terraria.DataStructures
{
	// Token: 0x02000A62 RID: 2658
	public static class ActiveSections
	{
		// Token: 0x1400005A RID: 90
		// (add) Token: 0x06004E6A RID: 20074 RVA: 0x006D0B5C File Offset: 0x006CED5C
		// (remove) Token: 0x06004E6B RID: 20075 RVA: 0x006D0B90 File Offset: 0x006CED90
		public static event Action<Point> SectionActivated;

		// Token: 0x06004E6C RID: 20076 RVA: 0x006D0BC4 File Offset: 0x006CEDC4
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

		// Token: 0x06004E6D RID: 20077 RVA: 0x006D0C63 File Offset: 0x006CEE63
		public static bool IsSectionActive(Point sectionCoords)
		{
			sectionCoords = sectionCoords.ClampSectionCoords();
			return ActiveSections.LastActiveTime[sectionCoords.X, sectionCoords.Y] + ActiveSections.SectionInactiveTime >= Main.GameUpdateCount;
		}

		// Token: 0x06004E6E RID: 20078 RVA: 0x006D0C93 File Offset: 0x006CEE93
		public static int TimeTillInactive(Point sectionCoords)
		{
			sectionCoords = sectionCoords.ClampSectionCoords();
			return (int)Math.Max(0L, (long)((ulong)(ActiveSections.LastActiveTime[sectionCoords.X, sectionCoords.Y] + ActiveSections.SectionInactiveTime) - (ulong)Main.GameUpdateCount));
		}

		// Token: 0x06004E6F RID: 20079 RVA: 0x006D0CC9 File Offset: 0x006CEEC9
		public static void Reset()
		{
			Array.Clear(ActiveSections.LastActiveTime, 0, ActiveSections.LastActiveTime.Length);
		}

		// Token: 0x06004E70 RID: 20080 RVA: 0x006D0CE0 File Offset: 0x006CEEE0
		public static Point ClampSectionCoords(this Point point)
		{
			return new Point(Utils.Clamp<int>(point.X, 0, Main.maxSectionsX), Utils.Clamp<int>(point.Y, 0, Main.maxSectionsY));
		}

		// Token: 0x06004E71 RID: 20081 RVA: 0x006D0D09 File Offset: 0x006CEF09
		internal static void AddGameplaySnapshotComponents()
		{
			StateSnapshot.Gameplay.AddCollection("ActiveSections.LastActiveTime", ActiveSections.LastActiveTime);
		}

		// Token: 0x0400762E RID: 30254
		public static readonly uint SectionInactiveTime = 60U;

		// Token: 0x0400762F RID: 30255
		private static uint[,] LastActiveTime = new uint[Main.maxTilesX / 200 + 1, Main.maxTilesY / 150 + 1];
	}
}
