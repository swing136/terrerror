using System;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x020007A2 RID: 1954
	public class WaterfowlLeashedCritter : BirdLeashedCritter
	{
		// Token: 0x06003FFF RID: 16383 RVA: 0x00637054 File Offset: 0x00635254
		public WaterfowlLeashedCritter()
		{
			this.hasGroundBias = true;
		}

		// Token: 0x06004000 RID: 16384 RVA: 0x00637063 File Offset: 0x00635263
		protected override void CopyToDummy()
		{
			base.CopyToDummy();
			if (this.velocity.Y != 0f)
			{
				LeashedCritter._dummy.type++;
			}
		}

		// Token: 0x04006D3A RID: 27962
		public new static WaterfowlLeashedCritter Prototype = new WaterfowlLeashedCritter();
	}
}
