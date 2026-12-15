using System;

namespace Terraria.Modules
{
	// Token: 0x02000107 RID: 263
	public class TileObjectDrawModule
	{
		// Token: 0x06001897 RID: 6295 RVA: 0x004FE384 File Offset: 0x004FC584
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

		// Token: 0x040014D7 RID: 5335
		public int xOffset;

		// Token: 0x040014D8 RID: 5336
		public int yOffset;

		// Token: 0x040014D9 RID: 5337
		public bool flipHorizontal;

		// Token: 0x040014DA RID: 5338
		public bool flipVertical;

		// Token: 0x040014DB RID: 5339
		public int stepDown;
	}
}
