using System;

namespace Terraria.Modules
{
	// Token: 0x020001CB RID: 459
	public class TileObjectDrawModule
	{
		// Token: 0x06001BB5 RID: 7093 RVA: 0x00507FAC File Offset: 0x005061AC
		public TileObjectDrawModule(TileObjectDrawModule copyFrom = null)
		{
			if (copyFrom == null)
			{
				this.xOffset = 0;
				this.yOffset = 0;
				this.flipHorizontal = false;
				this.flipVertical = false;
				this.stepDown = 0;
				return;
			}
			this.xOffset = copyFrom.xOffset;
			this.yOffset = copyFrom.yOffset;
			this.flipHorizontal = copyFrom.flipHorizontal;
			this.flipVertical = copyFrom.flipVertical;
			this.stepDown = copyFrom.stepDown;
		}

		// Token: 0x04001706 RID: 5894
		public int xOffset;

		// Token: 0x04001707 RID: 5895
		public int yOffset;

		// Token: 0x04001708 RID: 5896
		public bool flipHorizontal;

		// Token: 0x04001709 RID: 5897
		public bool flipVertical;

		// Token: 0x0400170A RID: 5898
		public int stepDown;
	}
}
