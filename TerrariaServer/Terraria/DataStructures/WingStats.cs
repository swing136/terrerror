using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AFA RID: 2810
	public struct WingStats
	{
		// Token: 0x06005163 RID: 20835 RVA: 0x006F74F1 File Offset: 0x006F56F1
		public WingStats(int flyTime = 100, float flySpeedOverride = -1f, float accelerationMultiplier = 1f, bool hasHoldDownHoverFeatures = false, float hoverFlySpeedOverride = -1f, float hoverAccelerationMultiplier = 1f)
		{
			this.FlyTime = flyTime;
			this.AccRunSpeedOverride = flySpeedOverride;
			this.AccRunAccelerationMult = accelerationMultiplier;
			this.HasDownHoverStats = hasHoldDownHoverFeatures;
			this.DownHoverSpeedOverride = hoverFlySpeedOverride;
			this.DownHoverAccelerationMult = hoverAccelerationMultiplier;
		}

		// Token: 0x06005164 RID: 20836 RVA: 0x006F7520 File Offset: 0x006F5720
		public WingStats WithSpeedBoost(float multiplier)
		{
			return new WingStats(this.FlyTime, this.AccRunSpeedOverride * multiplier, this.AccRunAccelerationMult, this.HasDownHoverStats, this.DownHoverSpeedOverride * multiplier, this.DownHoverAccelerationMult);
		}

		// Token: 0x040078AA RID: 30890
		public static readonly WingStats Default;

		// Token: 0x040078AB RID: 30891
		public int FlyTime;

		// Token: 0x040078AC RID: 30892
		public float AccRunSpeedOverride;

		// Token: 0x040078AD RID: 30893
		public float AccRunAccelerationMult;

		// Token: 0x040078AE RID: 30894
		public bool HasDownHoverStats;

		// Token: 0x040078AF RID: 30895
		public float DownHoverSpeedOverride;

		// Token: 0x040078B0 RID: 30896
		public float DownHoverAccelerationMult;
	}
}
