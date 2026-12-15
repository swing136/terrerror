using System;

namespace Terraria.Modules
{
	// Token: 0x0200010A RID: 266
	public class TileObjectStyleModule
	{
		// Token: 0x0600189A RID: 6298 RVA: 0x004FE500 File Offset: 0x004FC700
		public TileObjectStyleModule(TileObjectStyleModule copyFrom = null)
		{
			if (copyFrom == null)
			{
				this.style = 0;
				this.horizontal = false;
				this.styleWrapLimit = 0;
				this.styleWrapLimitVisualOverride = null;
				this.styleLineSkipVisualoverride = null;
				this.styleMultiplier = 1;
				this.styleLineSkip = 1;
				return;
			}
			this.style = copyFrom.style;
			this.horizontal = copyFrom.horizontal;
			this.styleWrapLimit = copyFrom.styleWrapLimit;
			this.styleMultiplier = copyFrom.styleMultiplier;
			this.styleLineSkip = copyFrom.styleLineSkip;
			this.styleWrapLimitVisualOverride = copyFrom.styleWrapLimitVisualOverride;
			this.styleLineSkipVisualoverride = copyFrom.styleLineSkipVisualoverride;
		}

		// Token: 0x040014E2 RID: 5346
		public int style;

		// Token: 0x040014E3 RID: 5347
		public bool horizontal;

		// Token: 0x040014E4 RID: 5348
		public int styleWrapLimit;

		// Token: 0x040014E5 RID: 5349
		public int styleMultiplier;

		// Token: 0x040014E6 RID: 5350
		public int styleLineSkip;

		// Token: 0x040014E7 RID: 5351
		public int? styleWrapLimitVisualOverride;

		// Token: 0x040014E8 RID: 5352
		public int? styleLineSkipVisualoverride;
	}
}
