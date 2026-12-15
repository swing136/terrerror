using System;
using System.Collections.Generic;

namespace Terraria.GameContent.FishDropRules
{
	// Token: 0x0200083A RID: 2106
	public class FishDropRuleList
	{
		// Token: 0x060042CD RID: 17101 RVA: 0x006434FC File Offset: 0x006416FC
		public int TryGetItemDropType(FishingContext context)
		{
			int result = 0;
			for (int i = 0; i < this._rules.Count; i++)
			{
				if (this._rules[i].Attempt(context, out result))
				{
					return result;
				}
			}
			return 0;
		}

		// Token: 0x060042CE RID: 17102 RVA: 0x0064353C File Offset: 0x0064173C
		public void GetDisplayableDrops(FishingContext context, List<FishPossibilityEntry> resultTypes)
		{
			for (int i = 0; i < this._rules.Count; i++)
			{
				FishDropRule fishDropRule = this._rules[i];
				if (fishDropRule.MeetsConditions(context, true))
				{
					int itemType = 0;
					if (fishDropRule.PossibleItems.Length != 0)
					{
						itemType = context.Random.NextFromList(fishDropRule.PossibleItems);
					}
					resultTypes.Add(new FishPossibilityEntry
					{
						ItemType = itemType,
						Frequency = fishDropRule.Rarity.FrequencyOfAppearanceForVisuals
					});
					if (fishDropRule.IsStopper)
					{
						break;
					}
				}
			}
		}

		// Token: 0x060042CF RID: 17103 RVA: 0x006435C4 File Offset: 0x006417C4
		public void Add(FishDropRule rule)
		{
			this.Validate(rule);
			this._rules.Add(rule);
		}

		// Token: 0x060042D0 RID: 17104 RVA: 0x006435D9 File Offset: 0x006417D9
		private void Validate(FishDropRule rule)
		{
			if (rule.ChanceDenominator <= 0)
			{
				throw new ArgumentOutOfRangeException("FishDropRule.ChanceDenominator", "Chance Denominator must be positive non-zero number");
			}
		}

		// Token: 0x04006E10 RID: 28176
		private List<FishDropRule> _rules = new List<FishDropRule>();
	}
}
