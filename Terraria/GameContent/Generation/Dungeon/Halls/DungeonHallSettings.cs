using System;

namespace Terraria.GameContent.Generation.Dungeon.Halls
{
	// Token: 0x020009B2 RID: 2482
	public abstract class DungeonHallSettings
	{
		// Token: 0x04007478 RID: 29816
		public DungeonHallType HallType;

		// Token: 0x04007479 RID: 29817
		public int RandomSeed;

		// Token: 0x0400747A RID: 29818
		public DungeonGenerationStyleData StyleData;

		// Token: 0x0400747B RID: 29819
		public int OverridePaintTile = -1;

		// Token: 0x0400747C RID: 29820
		public int OverridePaintWall = -1;

		// Token: 0x0400747D RID: 29821
		public double CrackedBrickChance = 0.166;

		// Token: 0x0400747E RID: 29822
		public bool PlaceOverProtectedBricks;

		// Token: 0x0400747F RID: 29823
		public double ZigzagChance = 0.66;

		// Token: 0x04007480 RID: 29824
		public bool ForceStyleForDoorsAndPlatforms;

		// Token: 0x04007481 RID: 29825
		public bool CarveOnly;
	}
}
