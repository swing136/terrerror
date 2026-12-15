using System;

namespace Terraria.Modules
{
	// Token: 0x02000105 RID: 261
	public class LiquidDeathModule
	{
		// Token: 0x06001895 RID: 6293 RVA: 0x004FE320 File Offset: 0x004FC520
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

		// Token: 0x040014D3 RID: 5331
		public bool water;

		// Token: 0x040014D4 RID: 5332
		public bool lava;
	}
}
