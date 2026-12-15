using System;

namespace Terraria.GameContent.FishDropRules
{
	// Token: 0x02000848 RID: 2120
	public class FishingConditions
	{
		// Token: 0x02000849 RID: 2121
		public class QuestFishCondition : AFishingCondition
		{
			// Token: 0x0600433A RID: 17210 RVA: 0x0064566B File Offset: 0x0064386B
			public override bool Matches(FishingContext context)
			{
				return context.Fisher.questFish == this.CheckedType;
			}

			// Token: 0x04006E77 RID: 28279
			public int CheckedType;
		}

		// Token: 0x0200084A RID: 2122
		public class QuestFishConditionRemix : AFishingCondition
		{
			// Token: 0x0600433C RID: 17212 RVA: 0x00645688 File Offset: 0x00643888
			public override bool Matches(FishingContext context)
			{
				return context.Fisher.questFish == this.CheckedType && Main.remixWorld;
			}

			// Token: 0x04006E78 RID: 28280
			public int CheckedType;
		}
	}
}
