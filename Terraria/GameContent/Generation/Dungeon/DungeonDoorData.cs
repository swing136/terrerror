using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x02000972 RID: 2418
	public struct DungeonDoorData
	{
		// Token: 0x040072FA RID: 29434
		public Point Position;

		// Token: 0x040072FB RID: 29435
		public DungeonGenerationStyleData OverrideGenerationStyle;

		// Token: 0x040072FC RID: 29436
		public int? OverrideStyle;

		// Token: 0x040072FD RID: 29437
		public int Direction;

		// Token: 0x040072FE RID: 29438
		public bool InAHallway;

		// Token: 0x040072FF RID: 29439
		public int? OverrideWidthFluff;

		// Token: 0x04007300 RID: 29440
		public bool SkipOtherDoorsCheck;

		// Token: 0x04007301 RID: 29441
		public bool SkipSpaceCheck;

		// Token: 0x04007302 RID: 29442
		public bool AlwaysClearArea;
	}
}
