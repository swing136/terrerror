using System;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x0200091A RID: 2330
	public abstract class FlyLeashedCritter : FlyerLeashedCritter
	{
		// Token: 0x0600482E RID: 18478 RVA: 0x0068FB6E File Offset: 0x0068DD6E
		protected override void SetDefaults(Item sample)
		{
			base.SetDefaults(sample);
			this.scale = (float)Main.rand.Next(75, 111) * 0.01f;
		}
	}
}
