using System;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x0200092F RID: 2351
	public class RunnerLeashedCritter : WalkerLeashedCritter
	{
		// Token: 0x0600489E RID: 18590 RVA: 0x0069299F File Offset: 0x00690B9F
		public RunnerLeashedCritter()
		{
			this.anchorStyle = 1;
			this.walkingPace = 1.5f;
		}

		// Token: 0x0400720F RID: 29199
		public new static RunnerLeashedCritter Prototype = new RunnerLeashedCritter();
	}
}
