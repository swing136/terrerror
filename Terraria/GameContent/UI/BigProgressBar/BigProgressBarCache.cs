using System;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020007B2 RID: 1970
	public struct BigProgressBarCache
	{
		// Token: 0x06003C50 RID: 15440 RVA: 0x0060B46F File Offset: 0x0060966F
		public void SetLife(float current, float max)
		{
			this.LifeCurrent = current;
			this.LifeMax = max;
		}

		// Token: 0x06003C51 RID: 15441 RVA: 0x0060B47F File Offset: 0x0060967F
		public void SetShield(float current, float max)
		{
			this.ShieldCurrent = current;
			this.ShieldMax = max;
		}

		// Token: 0x0400690C RID: 26892
		public float LifeCurrent;

		// Token: 0x0400690D RID: 26893
		public float LifeMax;

		// Token: 0x0400690E RID: 26894
		public float ShieldCurrent;

		// Token: 0x0400690F RID: 26895
		public float ShieldMax;
	}
}
