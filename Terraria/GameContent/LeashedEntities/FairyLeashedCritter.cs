using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x02000925 RID: 2341
	public class FairyLeashedCritter : FlyerLeashedCritter
	{
		// Token: 0x06004859 RID: 18521 RVA: 0x006904A0 File Offset: 0x0068E6A0
		public FairyLeashedCritter()
		{
			this.minWaitTime = 30;
			this.maxWaitTime = 90;
			this.maxFlySpeed = 1.1f;
			this.acceleration = 0.05f;
			this.rotationScalar = 0.25f;
			this.brakeDuration = 30;
		}

		// Token: 0x0600485A RID: 18522 RVA: 0x006904EC File Offset: 0x0068E6EC
		protected override void VisualEffects()
		{
			base.VisualEffects();
			Color value = Color.HotPink;
			Color value2 = Color.LightPink;
			int num = 4;
			if (this.npcType == 584)
			{
				value = Color.LimeGreen;
				value2 = Color.LightSeaGreen;
			}
			if (this.npcType == 585)
			{
				value = Color.RoyalBlue;
				value2 = Color.LightBlue;
			}
			if ((int)Main.timeForVisualEffects % 4 == 0 && Main.rand.Next(4) != 0)
			{
				this.position += this.netOffset;
				Dust dust = Dust.NewDustDirect(base.Center - new Vector2(4f) + Main.rand.NextVector2Circular(2f, 2f), num, num, 278, 0f, 0f, 200, Color.Lerp(value, value2, Main.rand.NextFloat()), 0.65f);
				dust.velocity *= 0f;
				dust.velocity += this.velocity * 0.3f;
				dust.noGravity = true;
				dust.noLight = true;
				this.position -= this.netOffset;
			}
			Lighting.AddLight(base.Center, value.ToVector3() * 0.7f);
		}

		// Token: 0x040071D0 RID: 29136
		public new static FairyLeashedCritter Prototype = new FairyLeashedCritter();
	}
}
