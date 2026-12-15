using System;

namespace Terraria.Modules
{
	// Token: 0x020001CC RID: 460
	public class TileObjectStyleModule
	{
		// Token: 0x06001BB6 RID: 7094 RVA: 0x00508024 File Offset: 0x00506224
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

		// Token: 0x0400170B RID: 5899
		public int style;

		// Token: 0x0400170C RID: 5900
		public bool horizontal;

		// Token: 0x0400170D RID: 5901
		public int styleWrapLimit;

		// Token: 0x0400170E RID: 5902
		public int styleMultiplier;

		// Token: 0x0400170F RID: 5903
		public int styleLineSkip;

		// Token: 0x04001710 RID: 5904
		public int? styleWrapLimitVisualOverride;

		// Token: 0x04001711 RID: 5905
		public int? styleLineSkipVisualoverride;
	}
}
