using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AD0 RID: 2768
	[Flags]
	public enum TileDataType
	{
		// Token: 0x0400773B RID: 30523
		Tile = 1,
		// Token: 0x0400773C RID: 30524
		TilePaint = 2,
		// Token: 0x0400773D RID: 30525
		Wall = 4,
		// Token: 0x0400773E RID: 30526
		WallPaint = 8,
		// Token: 0x0400773F RID: 30527
		Liquid = 16,
		// Token: 0x04007740 RID: 30528
		Wiring = 32,
		// Token: 0x04007741 RID: 30529
		Actuator = 64,
		// Token: 0x04007742 RID: 30530
		Slope = 128,
		// Token: 0x04007743 RID: 30531
		All = 255
	}
}
