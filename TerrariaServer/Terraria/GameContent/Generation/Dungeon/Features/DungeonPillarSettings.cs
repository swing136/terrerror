using System;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020008BB RID: 2235
	public class DungeonPillarSettings : DungeonFeatureSettings
	{
		// Token: 0x0400708D RID: 28813
		public DungeonGenerationStyleData Style;

		// Token: 0x0400708E RID: 28814
		public PillarType PillarType;

		// Token: 0x0400708F RID: 28815
		public int Width;

		// Token: 0x04007090 RID: 28816
		public int Height;

		// Token: 0x04007091 RID: 28817
		public bool Wall;

		// Token: 0x04007092 RID: 28818
		public int OverridePaintTile = -1;

		// Token: 0x04007093 RID: 28819
		public int OverridePaintWall = -1;

		// Token: 0x04007094 RID: 28820
		public bool CrowningOnTop;

		// Token: 0x04007095 RID: 28821
		public bool CrowningOnBottom;

		// Token: 0x04007096 RID: 28822
		public bool CrowningStopsAtPillar;

		// Token: 0x04007097 RID: 28823
		public bool AlwaysPlaceEntirePillar = true;
	}
}
