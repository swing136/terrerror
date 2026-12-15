using System;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x02000923 RID: 2339
	public class WaterfowlLeashedCritter : BirdLeashedCritter
	{
		// Token: 0x06004852 RID: 18514 RVA: 0x006903DC File Offset: 0x0068E5DC
		public WaterfowlLeashedCritter()
		{
			this.hasGroundBias = true;
		}

		// Token: 0x06004853 RID: 18515 RVA: 0x006903EB File Offset: 0x0068E5EB
		protected override void CopyToDummy()
		{
			base.CopyToDummy();
			if (this.velocity.Y != 0f)
			{
				LeashedCritter._dummy.type++;
			}
		}

		// Token: 0x040071CE RID: 29134
		public new static WaterfowlLeashedCritter Prototype = new WaterfowlLeashedCritter();
	}
}
