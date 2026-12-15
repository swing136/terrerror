using System;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020008BF RID: 2239
	public abstract class DungeonWindowSettings : DungeonFeatureSettings
	{
		// Token: 0x040070A0 RID: 28832
		public DungeonGenerationStyleData Style;

		// Token: 0x040070A1 RID: 28833
		public int OverrideGlassPaint = -1;

		// Token: 0x040070A2 RID: 28834
		public int OverrideGlassType = -1;

		// Token: 0x040070A3 RID: 28835
		public bool Closed;
	}
}
