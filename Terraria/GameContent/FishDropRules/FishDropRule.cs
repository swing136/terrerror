using System;

namespace Terraria.GameContent.FishDropRules
{
	// Token: 0x02000947 RID: 2375
	public class FishDropRule
	{
		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x0600490B RID: 18699 RVA: 0x00693C4B File Offset: 0x00691E4B
		public bool IsStopper
		{
			get
			{
				return this.PossibleItems.Length == 0 || (this.Rarity.HackedIsAny && this.ChanceDenominator == this.ChanceNumerator);
			}
		}

		// Token: 0x0600490C RID: 18700 RVA: 0x00693C78 File Offset: 0x00691E78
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

		// Token: 0x0600490D RID: 18701 RVA: 0x00693CE4 File Offset: 0x00691EE4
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

		// Token: 0x0400723E RID: 29246
		public int[] PossibleItems;

		// Token: 0x0400723F RID: 29247
		public int ChanceNumerator = 1;

		// Token: 0x04007240 RID: 29248
		public int ChanceDenominator = 1;

		// Token: 0x04007241 RID: 29249
		public AFishingCondition[] Conditions;

		// Token: 0x04007242 RID: 29250
		public FishRarityCondition Rarity;
	}
}
