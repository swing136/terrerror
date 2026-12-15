using System;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x0200091E RID: 2334
	public class FireflyLeashedCritter : FlyLeashedCritter
	{
		// Token: 0x0600483E RID: 18494 RVA: 0x0068FFC3 File Offset: 0x0068E1C3
		protected override void CopyToDummy()
		{
			base.CopyToDummy();
			LeashedCritter._dummy.localAI[2] = (float)(this.lightOn ? 1 : 0);
		}

		// Token: 0x0600483F RID: 18495 RVA: 0x0068FFE4 File Offset: 0x0068E1E4
		protected override void VisualEffects()
		{
			base.VisualEffects();
			this.UpdateTimer();
			if (this.lightOn && this.timer > 3)
			{
				this.AddLight();
			}
		}

		// Token: 0x06004840 RID: 18496 RVA: 0x0069000C File Offset: 0x0068E20C
		private void AddLight()
		{
			int i = (int)base.Center.X / 16;
			int j = (int)base.Center.Y / 16;
			float scale = LeashedCritter._dummy.scale;
			int npcType = this.npcType;
			if (npcType == 355)
			{
				Lighting.AddLight(i, j, 0.109500006f * scale, 0.15f * scale, 0.0615f * scale);
				return;
			}
			if (npcType == 358)
			{
				Lighting.AddLight(i, j, 0.10124999f * scale, 0.21374999f * scale, 0.225f * scale);
				return;
			}
			if (npcType != 654)
			{
				return;
			}
			Lighting.AddLight(i, j, 0.225f * scale, 0.105000004f * scale, 0.060000002f * scale);
		}

		// Token: 0x06004841 RID: 18497 RVA: 0x006900BC File Offset: 0x0068E2BC
		private void UpdateTimer()
		{
			int num = this.timer - 1;
			this.timer = num;
			if (num > 0)
			{
				return;
			}
			this.timer = 0;
			if (!this.lightOn && Main.dayTime && (double)(this.position.Y / 16f) < Main.worldSurface + 10.0)
			{
				return;
			}
			this.lightOn = !this.lightOn;
			this.timer = (this.lightOn ? Main.rand.Next(10, 30) : Main.rand.Next(30, 180));
		}

		// Token: 0x040071C5 RID: 29125
		public new static FireflyLeashedCritter Prototype = new FireflyLeashedCritter();

		// Token: 0x040071C6 RID: 29126
		private bool lightOn;

		// Token: 0x040071C7 RID: 29127
		private int timer;
	}
}
