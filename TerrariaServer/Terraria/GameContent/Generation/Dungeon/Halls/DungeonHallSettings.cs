using System;

namespace Terraria.GameContent.Generation.Dungeon.Halls
{
	// Token: 0x020008AB RID: 2219
	public abstract class DungeonHallSettings
	{
		// Token: 0x04007061 RID: 28769
		public DungeonHallType HallType;

		// Token: 0x04007062 RID: 28770
		public int RandomSeed;

		// Token: 0x04007063 RID: 28771
		public DungeonGenerationStyleData StyleData;

		// Token: 0x04007064 RID: 28772
		public int OverridePaintTile = -1;

		// Token: 0x04007065 RID: 28773
		public int OverridePaintWall = -1;

		// Token: 0x04007066 RID: 28774
		public double CrackedBrickChance = 0.166;

		// Token: 0x04007067 RID: 28775
		public bool PlaceOverProtectedBricks;

		// Token: 0x04007068 RID: 28776
		public double ZigzagChance = 0.66;

		// Token: 0x04007069 RID: 28777
		public bool ForceStyleForDoorsAndPlatforms;

		// Token: 0x0400706A RID: 28778
		public bool CarveOnly;
	}
}
