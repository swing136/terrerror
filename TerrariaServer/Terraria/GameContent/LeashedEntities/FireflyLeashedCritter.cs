using System;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x0200079D RID: 1949
	public class FireflyLeashedCritter : FlyLeashedCritter
	{
		// Token: 0x06003FEB RID: 16363 RVA: 0x00636C3B File Offset: 0x00634E3B
		protected override void CopyToDummy()
		{
			base.CopyToDummy();
			LeashedCritter._dummy.localAI[2] = (float)(this.lightOn ? 1 : 0);
		}

		// Token: 0x06003FEC RID: 16364 RVA: 0x00636C5C File Offset: 0x00634E5C
		protected override void VisualEffects()
		{
			base.VisualEffects();
			this.UpdateTimer();
			if (this.lightOn && this.timer > 3)
			{
				this.AddLight();
			}
		}

		// Token: 0x06003FED RID: 16365 RVA: 0x00636C84 File Offset: 0x00634E84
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

		// Token: 0x06003FEE RID: 16366 RVA: 0x00636D34 File Offset: 0x00634F34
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

		// Token: 0x04006D31 RID: 27953
		public new static FireflyLeashedCritter Prototype = new FireflyLeashedCritter();

		// Token: 0x04006D32 RID: 27954
		private bool lightOn;

		// Token: 0x04006D33 RID: 27955
		private int timer;
	}
}
