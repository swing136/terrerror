using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x0200091D RID: 2333
	public class HellButterflyLeashedCritter : FlyLeashedCritter
	{
		// Token: 0x0600483B RID: 18491 RVA: 0x0068FEE4 File Offset: 0x0068E0E4
		protected override void VisualEffects()
		{
			base.VisualEffects();
			this.position += this.netOffset;
			Lighting.AddLight((int)base.Center.X / 16, (int)base.Center.Y / 16, 0.6f, 0.3f, 0.1f);
			if (Main.rand.Next(60) == 0)
			{
				int num = Dust.NewDust(this.position, this.width, this.height, 6, 0f, 0f, 254, default(Color), 1f);
				Main.dust[num].velocity *= 0f;
			}
			this.position -= this.netOffset;
		}

		// Token: 0x040071C4 RID: 29124
		public new static HellButterflyLeashedCritter Prototype = new HellButterflyLeashedCritter();
	}
}
