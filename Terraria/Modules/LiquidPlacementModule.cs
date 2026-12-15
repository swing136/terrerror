using System;
using Terraria.Enums;

namespace Terraria.Modules
{
	// Token: 0x02000106 RID: 262
	public class LiquidPlacementModule
	{
		// Token: 0x06001896 RID: 6294 RVA: 0x004FE352 File Offset: 0x004FC552
		public LiquidPlacementModule(LiquidPlacementModule copyFrom = null)
		{
			if (copyFrom == null)
			{
				this.water = LiquidPlacement.Allowed;
				this.lava = LiquidPlacement.Allowed;
				return;
			}
			this.water = copyFrom.water;
			this.lava = copyFrom.lava;
		}

		// Token: 0x040014D5 RID: 5333
		public LiquidPlacement water;

		// Token: 0x040014D6 RID: 5334
		public LiquidPlacement lava;
	}
}
