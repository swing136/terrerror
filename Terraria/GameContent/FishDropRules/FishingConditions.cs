using System;

namespace Terraria.GameContent.FishDropRules
{
	// Token: 0x02000957 RID: 2391
	public class FishingConditions
	{
		// Token: 0x02000958 RID: 2392
		public class QuestFishCondition : AFishingCondition
		{
			// Token: 0x0600497C RID: 18812 RVA: 0x00695E9B File Offset: 0x0069409B
			public override bool Matches(FishingContext context)
			{
				return context.Fisher.questFish == this.CheckedType;
			}

			// Token: 0x040072AC RID: 29356
			public int CheckedType;
		}

		// Token: 0x02000959 RID: 2393
		public class QuestFishConditionRemix : AFishingCondition
		{
			// Token: 0x0600497E RID: 18814 RVA: 0x00695EB8 File Offset: 0x006940B8
			public override bool Matches(FishingContext context)
			{
				return context.Fisher.questFish == this.CheckedType && Main.remixWorld;
			}

			// Token: 0x040072AD RID: 29357
			public int CheckedType;
		}
	}
}
