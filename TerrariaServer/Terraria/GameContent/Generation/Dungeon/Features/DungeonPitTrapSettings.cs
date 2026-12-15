using System;
using Terraria.GameContent.Generation.Dungeon.Rooms;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020008D2 RID: 2258
	public class DungeonPitTrapSettings : DungeonFeatureSettings
	{
		// Token: 0x040070AF RID: 28847
		public DungeonGenerationStyleData Style;

		// Token: 0x040070B0 RID: 28848
		public int Width;

		// Token: 0x040070B1 RID: 28849
		public int Height;

		// Token: 0x040070B2 RID: 28850
		public int EdgeWidth;

		// Token: 0x040070B3 RID: 28851
		public int EdgeHeight;

		// Token: 0x040070B4 RID: 28852
		public int TopDensity;

		// Token: 0x040070B5 RID: 28853
		public bool Flooded;

		// Token: 0x040070B6 RID: 28854
		public DungeonRoom ConnectedRoom;
	}
}
