using System;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020009C2 RID: 2498
	public class DungeonPillarSettings : DungeonFeatureSettings
	{
		// Token: 0x040074AD RID: 29869
		public DungeonGenerationStyleData Style;

		// Token: 0x040074AE RID: 29870
		public PillarType PillarType;

		// Token: 0x040074AF RID: 29871
		public int Width;

		// Token: 0x040074B0 RID: 29872
		public int Height;

		// Token: 0x040074B1 RID: 29873
		public bool Wall;

		// Token: 0x040074B2 RID: 29874
		public int OverridePaintTile = -1;

		// Token: 0x040074B3 RID: 29875
		public int OverridePaintWall = -1;

		// Token: 0x040074B4 RID: 29876
		public bool CrowningOnTop;

		// Token: 0x040074B5 RID: 29877
		public bool CrowningOnBottom;

		// Token: 0x040074B6 RID: 29878
		public bool CrowningStopsAtPillar;

		// Token: 0x040074B7 RID: 29879
		public bool AlwaysPlaceEntirePillar = true;
	}
}
