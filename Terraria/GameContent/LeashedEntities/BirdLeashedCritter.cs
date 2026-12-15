using System;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x02000922 RID: 2338
	public class BirdLeashedCritter : FlyerLeashedCritter
	{
		// Token: 0x06004850 RID: 18512 RVA: 0x00690364 File Offset: 0x0068E564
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

		// Token: 0x040071CD RID: 29133
		public new static BirdLeashedCritter Prototype = new BirdLeashedCritter();
	}
}
