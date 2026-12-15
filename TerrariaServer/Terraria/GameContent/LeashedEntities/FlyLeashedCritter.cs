using System;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x02000799 RID: 1945
	public abstract class FlyLeashedCritter : FlyerLeashedCritter
	{
		// Token: 0x06003FDB RID: 16347 RVA: 0x006367E6 File Offset: 0x006349E6
		protected override void SetDefaults(Item sample)
		{
			base.SetDefaults(sample);
			this.scale = (float)Main.rand.Next(75, 111) * 0.01f;
		}
	}
}
