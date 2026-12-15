using System;

namespace Terraria.GameContent
{
	// Token: 0x02000590 RID: 1424
	public class SpecialSeedFeatures
	{
		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x0600325C RID: 12892 RVA: 0x005CD111 File Offset: 0x005CB311
		public static bool ShouldDropExtraGel
		{
			get
			{
				return Main.tenthAnniversaryWorld && Main.drunkWorld && !Main.remixWorld && !Main.notTheBeesWorld;
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x0600325D RID: 12893 RVA: 0x005CD111 File Offset: 0x005CB311
		public static bool ShouldDropExtraWood
		{
			get
			{
				return Main.tenthAnniversaryWorld && Main.drunkWorld && !Main.remixWorld && !Main.notTheBeesWorld;
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x0600325E RID: 12894 RVA: 0x005CD132 File Offset: 0x005CB332
		public static bool DungeonEntranceHasATree
		{
			get
			{
				return Main.drunkWorld && !SpecialSeedFeatures.NoDungeonGuardian;
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x0600325F RID: 12895 RVA: 0x005CD145 File Offset: 0x005CB345
		public static bool DungeonEntranceHasStairs
		{
			get
			{
				return !SpecialSeedFeatures.DungeonEntranceIsUnderground && !WorldGen.SecretSeed.roundLandmasses.Enabled;
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06003260 RID: 12896 RVA: 0x005CD15D File Offset: 0x005CB35D
		public static bool DungeonEntranceIsBuried
		{
			get
			{
				return WorldGen.SecretSeed.surfaceIsDesert.Enabled && !SpecialSeedFeatures.DungeonEntranceIsUnderground;
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06003261 RID: 12897 RVA: 0x005CD175 File Offset: 0x005CB375
		public static bool DungeonEntranceIsUnderground
		{
			get
			{
				return Main.drunkWorld || WorldGen.SecretSeed.noSurface.Enabled;
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06003262 RID: 12898 RVA: 0x005CD18A File Offset: 0x005CB38A
		public static bool NoDungeonGuardian
		{
			get
			{
				return Main.onlyShimmerOceanWorlds;
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06003263 RID: 12899 RVA: 0x005CD191 File Offset: 0x005CB391
		public static bool BossesKeepSpawning
		{
			get
			{
				return Main.getGoodWorld && Main.dontStarveWorld && !Main.tenthAnniversaryWorld;
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06003264 RID: 12900 RVA: 0x005CD18A File Offset: 0x005CB38A
		public static bool ShimmerSpawnHalfOfWorld
		{
			get
			{
				return Main.onlyShimmerOceanWorlds;
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06003265 RID: 12901 RVA: 0x005CD18A File Offset: 0x005CB38A
		public static bool RainbowSandAndBlackSandWalls
		{
			get
			{
				return Main.onlyShimmerOceanWorlds;
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06003266 RID: 12902 RVA: 0x005CD1AB File Offset: 0x005CB3AB
		public static bool SpawnOnBeach
		{
			get
			{
				return Main.tenthAnniversaryWorld && !Main.remixWorld && !Main.dontStarveWorld;
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06003267 RID: 12903 RVA: 0x005CD1C5 File Offset: 0x005CB3C5
		public static bool SpawnOnBeachOnDungeonSide
		{
			get
			{
				return SpecialSeedFeatures.SpawnOnBeach && Main.onlyShimmerOceanWorlds;
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06003268 RID: 12904 RVA: 0x005CD1D5 File Offset: 0x005CB3D5
		public static bool Mechdusa
		{
			get
			{
				return Main.remixWorld && Main.getGoodWorld;
			}
		}
	}
}
