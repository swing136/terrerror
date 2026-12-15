using System;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x020007A1 RID: 1953
	public class BirdLeashedCritter : FlyerLeashedCritter
	{
		// Token: 0x06003FFD RID: 16381 RVA: 0x00636FDC File Offset: 0x006351DC
		public BirdLeashedCritter()
		{
			this.anchorStyle = 2;
			this.minWaitTime = 120;
			this.maxWaitTime = 420;
			this.maxFlySpeed = 1.2f;
			this.acceleration = 0.1f;
			this.rotationScalar = 0.25f;
			this.brakeDuration = 10;
			this.hoverAmplitude = 3f;
			this.hoverPeriod = 0.005f;
		}

		// Token: 0x04006D39 RID: 27961
		public new static BirdLeashedCritter Prototype = new BirdLeashedCritter();
	}
}
