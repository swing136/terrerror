using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x02000924 RID: 2340
	public class FishLeashedCritter : FlyerLeashedCritter
	{
		// Token: 0x06004855 RID: 18517 RVA: 0x00690424 File Offset: 0x0068E624
		public FishLeashedCritter()
		{
			this.anchorStyle = 3;
			this.minWaitTime = 120;
			this.maxFlySpeed = 0.5f;
			this.acceleration = 0.015f;
			this.hoverAmplitude = 4f;
			this.hoverPeriod = 0.003f;
			this.isAquatic = true;
		}

		// Token: 0x06004856 RID: 18518 RVA: 0x00690479 File Offset: 0x0068E679
		protected override void CopyToDummy()
		{
			base.CopyToDummy();
			LeashedCritter._dummy.wet = true;
		}

		// Token: 0x06004857 RID: 18519 RVA: 0x0069048C File Offset: 0x0068E68C
		public override Vector2 GetDrawOffset()
		{
			return base.GetBobbingOffset();
		}

		// Token: 0x040071CF RID: 29135
		public new static FishLeashedCritter Prototype = new FishLeashedCritter();
	}
}
