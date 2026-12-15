using System;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x020007AC RID: 1964
	public class SnailLeashedCritter : CrawlerLeashedCritter
	{
		// Token: 0x06004045 RID: 16453 RVA: 0x00639526 File Offset: 0x00637726
		protected override void SetDefaults(Item sample)
		{
			base.SetDefaults(sample);
			if (this.npcType == 359)
			{
				this.scale = (float)Main.rand.Next(80, 111) * 0.01f;
			}
		}

		// Token: 0x06004046 RID: 16454 RVA: 0x00639558 File Offset: 0x00637758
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

		// Token: 0x04006D79 RID: 28025
		public new static SnailLeashedCritter Prototype = new SnailLeashedCritter();
	}
}
