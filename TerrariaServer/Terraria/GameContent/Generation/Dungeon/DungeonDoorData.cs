using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x0200086D RID: 2157
	public struct DungeonDoorData
	{
		// Token: 0x04006EE5 RID: 28389
		public Point Position;

		// Token: 0x04006EE6 RID: 28390
		public DungeonGenerationStyleData OverrideGenerationStyle;

		// Token: 0x04006EE7 RID: 28391
		public int? OverrideStyle;

		// Token: 0x04006EE8 RID: 28392
		public int Direction;

		// Token: 0x04006EE9 RID: 28393
		public bool InAHallway;

		// Token: 0x04006EEA RID: 28394
		public int? OverrideWidthFluff;

		// Token: 0x04006EEB RID: 28395
		public bool SkipOtherDoorsCheck;

		// Token: 0x04006EEC RID: 28396
		public bool SkipSpaceCheck;

		// Token: 0x04006EED RID: 28397
		public bool AlwaysClearArea;
	}
}
