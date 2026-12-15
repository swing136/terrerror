using System;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020009BF RID: 2495
	public abstract class DungeonWindowSettings : DungeonFeatureSettings
	{
		// Token: 0x040074A2 RID: 29858
		public DungeonGenerationStyleData Style;

		// Token: 0x040074A3 RID: 29859
		public int OverrideGlassPaint = -1;

		// Token: 0x040074A4 RID: 29860
		public int OverrideGlassType = -1;

		// Token: 0x040074A5 RID: 29861
		public bool Closed;
	}
}
