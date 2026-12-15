using System;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x02000921 RID: 2337
	public class CrawlingFlyLeashedCritter : FlyerLeashedCritter
	{
		// Token: 0x0600484D RID: 18509 RVA: 0x00690323 File Offset: 0x0068E523
		public CrawlingFlyLeashedCritter()
		{
			this.hasGroundBias = true;
		}

		// Token: 0x0600484E RID: 18510 RVA: 0x00690332 File Offset: 0x0068E532
		protected override void SetDefaults(Item sample)
		{
			base.SetDefaults(sample);
			this.scale = Main.rand.NextFloat() * 0.2f + 0.7f;
		}

		// Token: 0x040071CC RID: 29132
		public new static CrawlingFlyLeashedCritter Prototype = new CrawlingFlyLeashedCritter();
	}
}
