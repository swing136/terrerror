using System;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020006D4 RID: 1748
	public struct BigProgressBarCache
	{
		// Token: 0x06003CA3 RID: 15523 RVA: 0x006224CB File Offset: 0x006206CB
		public void SetLife(float current, float max)
		{
			this.LifeCurrent = current;
			this.LifeMax = max;
		}

		// Token: 0x06003CA4 RID: 15524 RVA: 0x006224DB File Offset: 0x006206DB
		public void SetShield(float current, float max)
		{
			this.ShieldCurrent = current;
			this.ShieldMax = max;
		}

		// Token: 0x04006B07 RID: 27399
		public float LifeCurrent;

		// Token: 0x04006B08 RID: 27400
		public float LifeMax;

		// Token: 0x04006B09 RID: 27401
		public float ShieldCurrent;

		// Token: 0x04006B0A RID: 27402
		public float ShieldMax;
	}
}
