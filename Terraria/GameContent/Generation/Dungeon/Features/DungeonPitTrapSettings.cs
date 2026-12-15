using System;
using Terraria.GameContent.Generation.Dungeon.Rooms;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020009D9 RID: 2521
	public class DungeonPitTrapSettings : DungeonFeatureSettings
	{
		// Token: 0x040074C6 RID: 29894
		public DungeonGenerationStyleData Style;

		// Token: 0x040074C7 RID: 29895
		public int Width;

		// Token: 0x040074C8 RID: 29896
		public int Height;

		// Token: 0x040074C9 RID: 29897
		public int EdgeWidth;

		// Token: 0x040074CA RID: 29898
		public int EdgeHeight;

		// Token: 0x040074CB RID: 29899
		public int TopDensity;

		// Token: 0x040074CC RID: 29900
		public bool Flooded;

		// Token: 0x040074CD RID: 29901
		public DungeonRoom ConnectedRoom;
	}
}
