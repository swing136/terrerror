using System;
using Terraria.Enums;

namespace Terraria.Modules
{
	// Token: 0x020001C7 RID: 455
	public class LiquidPlacementModule
	{
		// Token: 0x06001BB1 RID: 7089 RVA: 0x00507CE4 File Offset: 0x00505EE4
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

		// Token: 0x040016F3 RID: 5875
		public LiquidPlacement water;

		// Token: 0x040016F4 RID: 5876
		public LiquidPlacement lava;
	}
}
