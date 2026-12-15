using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AF3 RID: 2803
	public struct WingStats
	{
		// Token: 0x06005104 RID: 20740 RVA: 0x006F827B File Offset: 0x006F647B
		public WingStats(int flyTime = 100, float flySpeedOverride = -1f, float accelerationMultiplier = 1f, bool hasHoldDownHoverFeatures = false, float hoverFlySpeedOverride = -1f, float hoverAccelerationMultiplier = 1f)
		{
			this.FlyTime = flyTime;
			this.AccRunSpeedOverride = flySpeedOverride;
			this.AccRunAccelerationMult = accelerationMultiplier;
			this.HasDownHoverStats = hasHoldDownHoverFeatures;
			this.DownHoverSpeedOverride = hoverFlySpeedOverride;
			this.DownHoverAccelerationMult = hoverAccelerationMultiplier;
		}

		// Token: 0x06005105 RID: 20741 RVA: 0x006F82AA File Offset: 0x006F64AA
		public WingStats WithSpeedBoost(float multiplier)
		{
			return new WingStats(this.FlyTime, this.AccRunSpeedOverride * multiplier, this.AccRunAccelerationMult, this.HasDownHoverStats, this.DownHoverSpeedOverride * multiplier, this.DownHoverAccelerationMult);
		}

		// Token: 0x04007887 RID: 30855
		public static readonly WingStats Default;

		// Token: 0x04007888 RID: 30856
		public int FlyTime;

		// Token: 0x04007889 RID: 30857
		public float AccRunSpeedOverride;

		// Token: 0x0400788A RID: 30858
		public float AccRunAccelerationMult;

		// Token: 0x0400788B RID: 30859
		public bool HasDownHoverStats;

		// Token: 0x0400788C RID: 30860
		public float DownHoverSpeedOverride;

		// Token: 0x0400788D RID: 30861
		public float DownHoverAccelerationMult;
	}
}
