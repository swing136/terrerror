using System;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x0200092D RID: 2349
	public class SnailLeashedCritter : CrawlerLeashedCritter
	{
		// Token: 0x06004898 RID: 18584 RVA: 0x006928AE File Offset: 0x00690AAE
		protected override void SetDefaults(Item sample)
		{
			base.SetDefaults(sample);
			if (this.npcType == 359)
			{
				this.scale = (float)Main.rand.Next(80, 111) * 0.01f;
			}
		}

		// Token: 0x06004899 RID: 18585 RVA: 0x006928E0 File Offset: 0x00690AE0
		protected override void VisualEffects()
		{
			base.VisualEffects();
			int npcType = this.npcType;
			if (npcType == 360)
			{
				Lighting.AddLight((int)base.Center.X / 16, (int)base.Center.Y / 16, 0.1f, 0.2f, 0.7f);
				return;
			}
			if (npcType != 655)
			{
				return;
			}
			Lighting.AddLight((int)base.Center.X / 16, (int)base.Center.Y / 16, 0.6f, 0.3f, 0.1f);
		}

		// Token: 0x0400720D RID: 29197
		public new static SnailLeashedCritter Prototype = new SnailLeashedCritter();
	}
}
