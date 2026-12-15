using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001DD RID: 477
	public struct GenShapeActionPair
	{
		// Token: 0x06001DC8 RID: 7624 RVA: 0x0052934F File Offset: 0x0052754F
		public GenShapeActionPair(GenShape shape, GenAction action)
		{
			this.Shape = shape;
			this.Action = action;
		}

		// Token: 0x040018A0 RID: 6304
		public readonly GenShape Shape;

		// Token: 0x040018A1 RID: 6305
		public readonly GenAction Action;
	}
}
