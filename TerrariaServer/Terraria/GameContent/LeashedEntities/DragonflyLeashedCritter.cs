using System;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x0200079F RID: 1951
	public class DragonflyLeashedCritter : FlyerLeashedCritter
	{
		// Token: 0x06003FF8 RID: 16376 RVA: 0x00636F61 File Offset: 0x00635161
		public DragonflyLeashedCritter()
		{
			this.minWaitTime = 10;
			this.maxFlySpeed = 2.5f;
			this.acceleration = 0.4f;
			this.brakeDuration = 10;
		}

		// Token: 0x04006D37 RID: 27959
		public new static DragonflyLeashedCritter Prototype = new DragonflyLeashedCritter();
	}
}
