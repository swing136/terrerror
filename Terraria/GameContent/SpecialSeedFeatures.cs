using System;

namespace Terraria.GameContent
{
	// Token: 0x02000533 RID: 1331
	public class SpecialSeedFeatures
	{
		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x0600303A RID: 12346 RVA: 0x005B9C9C File Offset: 0x005B7E9C
		public static bool ShouldDropExtraGel
		{
			get
			{
				return Main.tenthAnniversaryWorld && Main.drunkWorld && !Main.remixWorld && !Main.notTheBeesWorld;
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x0600303B RID: 12347 RVA: 0x005B9C9C File Offset: 0x005B7E9C
		public static bool ShouldDropExtraWood
		{
			get
			{
				return Main.tenthAnniversaryWorld && Main.drunkWorld && !Main.remixWorld && !Main.notTheBeesWorld;
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x0600303C RID: 12348 RVA: 0x005B9CBD File Offset: 0x005B7EBD
		public static bool DungeonEntranceHasATree
		{
			get
			{
				return Main.drunkWorld && !SpecialSeedFeatures.NoDungeonGuardian;
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x0600303D RID: 12349 RVA: 0x005B9CD0 File Offset: 0x005B7ED0
		public static bool DungeonEntranceHasStairs
		{
			get
			{
				return !SpecialSeedFeatures.DungeonEntranceIsUnderground && !WorldGen.SecretSeed.roundLandmasses.Enabled;
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x0600303E RID: 12350 RVA: 0x005B9CE8 File Offset: 0x005B7EE8
		public static bool DungeonEntranceIsBuried
		{
			get
			{
				return WorldGen.SecretSeed.surfaceIsDesert.Enabled && !SpecialSeedFeatures.DungeonEntranceIsUnderground;
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x0600303F RID: 12351 RVA: 0x005B9D00 File Offset: 0x005B7F00
		public static bool DungeonEntranceIsUnderground
		{
			get
			{
				return Main.drunkWorld || WorldGen.SecretSeed.noSurface.Enabled;
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06003040 RID: 12352 RVA: 0x005B9D15 File Offset: 0x005B7F15
		public static bool NoDungeonGuardian
		{
			get
			{
				return Main.onlyShimmerOceanWorlds;
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06003041 RID: 12353 RVA: 0x005B9D1C File Offset: 0x005B7F1C
		public static bool BossesKeepSpawning
		{
			get
			{
				return Main.getGoodWorld && Main.dontStarveWorld && !Main.tenthAnniversaryWorld;
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06003042 RID: 12354 RVA: 0x005B9D15 File Offset: 0x005B7F15
		public static bool ShimmerSpawnHalfOfWorld
		{
			get
			{
				return Main.onlyShimmerOceanWorlds;
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06003043 RID: 12355 RVA: 0x005B9D15 File Offset: 0x005B7F15
		public static bool RainbowSandAndBlackSandWalls
		{
			get
			{
				return Main.onlyShimmerOceanWorlds;
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06003044 RID: 12356 RVA: 0x005B9D36 File Offset: 0x005B7F36
		public static bool SpawnOnBeach
		{
			get
			{
				return Main.tenthAnniversaryWorld && !Main.remixWorld && !Main.dontStarveWorld;
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06003045 RID: 12357 RVA: 0x005B9D50 File Offset: 0x005B7F50
		public static bool SpawnOnBeachOnDungeonSide
		{
			get
			{
				return SpecialSeedFeatures.SpawnOnBeach && Main.onlyShimmerOceanWorlds;
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06003046 RID: 12358 RVA: 0x005B9D60 File Offset: 0x005B7F60
		public static bool Mechdusa
		{
			get
			{
				return Main.remixWorld && Main.getGoodWorld;
			}
		}
	}
}
