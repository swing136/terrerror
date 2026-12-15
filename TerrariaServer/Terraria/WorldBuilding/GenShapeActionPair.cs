using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200016D RID: 365
	public struct GenShapeActionPair
	{
		// Token: 0x0600193B RID: 6459 RVA: 0x004F41FE File Offset: 0x004F23FE
		public GenShapeActionPair(GenShape shape, GenAction action)
		{
			this.Shape = shape;
			this.Action = action;
		}

		// Token: 0x04001519 RID: 5401
		public readonly GenShape Shape;

		// Token: 0x0400151A RID: 5402
		public readonly GenAction Action;
	}
}
