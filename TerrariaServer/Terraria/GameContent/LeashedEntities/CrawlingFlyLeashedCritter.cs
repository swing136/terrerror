using System;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x020007A0 RID: 1952
	public class CrawlingFlyLeashedCritter : FlyerLeashedCritter
	{
		// Token: 0x06003FFA RID: 16378 RVA: 0x00636F9B File Offset: 0x0063519B
		public CrawlingFlyLeashedCritter()
		{
			this.hasGroundBias = true;
		}

		// Token: 0x06003FFB RID: 16379 RVA: 0x00636FAA File Offset: 0x006351AA
		protected override void SetDefaults(Item sample)
		{
			base.SetDefaults(sample);
			this.scale = Main.rand.NextFloat() * 0.2f + 0.7f;
		}

		// Token: 0x04006D38 RID: 27960
		public new static CrawlingFlyLeashedCritter Prototype = new CrawlingFlyLeashedCritter();
	}
}
