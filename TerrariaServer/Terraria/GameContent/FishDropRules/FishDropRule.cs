using System;

namespace Terraria.GameContent.FishDropRules
{
	// Token: 0x02000838 RID: 2104
	public class FishDropRule
	{
		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x060042C9 RID: 17097 RVA: 0x0064341B File Offset: 0x0064161B
		public bool IsStopper
		{
			get
			{
				return this.PossibleItems.Length == 0 || (this.Rarity.HackedIsAny && this.ChanceDenominator == this.ChanceNumerator);
			}
		}

		// Token: 0x060042CA RID: 17098 RVA: 0x00643448 File Offset: 0x00641648
		public bool Attempt(FishingContext context, out int resultItemType)
		{
			resultItemType = 0;
			if (!this.MeetsConditions(context, false))
			{
				return false;
			}
			if (context.Random.Next(this.ChanceDenominator) >= this.ChanceNumerator)
			{
				return false;
			}
			if (!this.Rarity.Matches(context))
			{
				return false;
			}
			if (this.PossibleItems != null && this.PossibleItems.Length != 0)
			{
				resultItemType = context.Random.NextFromList(this.PossibleItems);
			}
			return true;
		}

		// Token: 0x060042CB RID: 17099 RVA: 0x006434B4 File Offset: 0x006416B4
		public bool MeetsConditions(FishingContext context, bool forDisplay)
		{
			AFishingCondition[] conditions = this.Conditions;
			for (int i = 0; i < conditions.Length; i++)
			{
				if (!conditions[i].Matches(context))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04006E09 RID: 28169
		public int[] PossibleItems;

		// Token: 0x04006E0A RID: 28170
		public int ChanceNumerator = 1;

		// Token: 0x04006E0B RID: 28171
		public int ChanceDenominator = 1;

		// Token: 0x04006E0C RID: 28172
		public AFishingCondition[] Conditions;

		// Token: 0x04006E0D RID: 28173
		public FishRarityCondition Rarity;
	}
}
