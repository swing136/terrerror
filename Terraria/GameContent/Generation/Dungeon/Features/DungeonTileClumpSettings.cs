using System;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020009B9 RID: 2489
	public class DungeonTileClumpSettings : DungeonFeatureSettings
	{
		// Token: 0x04007496 RID: 29846
		public int RandomSeed;

		// Token: 0x04007497 RID: 29847
		public double Strength;

		// Token: 0x04007498 RID: 29848
		public int Steps;

		// Token: 0x04007499 RID: 29849
		public ushort TileType;

		// Token: 0x0400749A RID: 29850
		public ushort WallType;

		// Token: 0x0400749B RID: 29851
		public DungeonBounds AreaToGenerateIn;

		// Token: 0x0400749C RID: 29852
		public ushort? OnlyReplaceThisTileType;

		// Token: 0x0400749D RID: 29853
		public ushort? OnlyReplaceThisWallType;
	}
}
