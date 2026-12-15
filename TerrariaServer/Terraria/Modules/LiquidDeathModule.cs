using System;

namespace Terraria.Modules
{
	// Token: 0x020001C6 RID: 454
	public class LiquidDeathModule
	{
		// Token: 0x06001BB0 RID: 7088 RVA: 0x00507CB2 File Offset: 0x00505EB2
		public LiquidDeathModule(LiquidDeathModule copyFrom = null)
		{
			if (copyFrom == null)
			{
				this.water = false;
				this.lava = false;
				return;
			}
			this.water = copyFrom.water;
			this.lava = copyFrom.lava;
		}

		// Token: 0x040016F1 RID: 5873
		public bool water;

		// Token: 0x040016F2 RID: 5874
		public bool lava;
	}
}
