using System;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x02000920 RID: 2336
	public class DragonflyLeashedCritter : FlyerLeashedCritter
	{
		// Token: 0x0600484B RID: 18507 RVA: 0x006902E9 File Offset: 0x0068E4E9
		public DragonflyLeashedCritter()
		{
			this.minWaitTime = 10;
			this.maxFlySpeed = 2.5f;
			this.acceleration = 0.4f;
			this.brakeDuration = 10;
		}

		// Token: 0x040071CB RID: 29131
		public new static DragonflyLeashedCritter Prototype = new DragonflyLeashedCritter();
	}
}
