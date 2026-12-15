using System;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020008BD RID: 2237
	public class DungeonTileClumpSettings : DungeonFeatureSettings
	{
		// Token: 0x04007098 RID: 28824
		public int RandomSeed;

		// Token: 0x04007099 RID: 28825
		public double Strength;

		// Token: 0x0400709A RID: 28826
		public int Steps;

		// Token: 0x0400709B RID: 28827
		public ushort TileType;

		// Token: 0x0400709C RID: 28828
		public ushort WallType;

		// Token: 0x0400709D RID: 28829
		public DungeonBounds AreaToGenerateIn;

		// Token: 0x0400709E RID: 28830
		public ushort? OnlyReplaceThisTileType;

		// Token: 0x0400709F RID: 28831
		public ushort? OnlyReplaceThisWallType;
	}
}
