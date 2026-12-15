using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x020007A3 RID: 1955
	public class FishLeashedCritter : FlyerLeashedCritter
	{
		// Token: 0x06004002 RID: 16386 RVA: 0x0063709C File Offset: 0x0063529C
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

		// Token: 0x06004003 RID: 16387 RVA: 0x006370F1 File Offset: 0x006352F1
		protected override void CopyToDummy()
		{
			base.CopyToDummy();
			LeashedCritter._dummy.wet = true;
		}

		// Token: 0x06004004 RID: 16388 RVA: 0x00637104 File Offset: 0x00635304
		public override Vector2 GetDrawOffset()
		{
			return base.GetBobbingOffset();
		}

		// Token: 0x04006D3B RID: 27963
		public new static FishLeashedCritter Prototype = new FishLeashedCritter();
	}
}
