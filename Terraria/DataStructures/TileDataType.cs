using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AD3 RID: 2771
	[Flags]
	public enum TileDataType
	{
		// Token: 0x0400774A RID: 30538
		Tile = 1,
		// Token: 0x0400774B RID: 30539
		TilePaint = 2,
		// Token: 0x0400774C RID: 30540
		Wall = 4,
		// Token: 0x0400774D RID: 30541
		WallPaint = 8,
		// Token: 0x0400774E RID: 30542
		Liquid = 16,
		// Token: 0x0400774F RID: 30543
		Wiring = 32,
		// Token: 0x04007750 RID: 30544
		Actuator = 64,
		// Token: 0x04007751 RID: 30545
		Slope = 128,
		// Token: 0x04007752 RID: 30546
		All = 255
	}
}
