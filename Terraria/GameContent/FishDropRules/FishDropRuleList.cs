using System;
using System.Collections.Generic;

namespace Terraria.GameContent.FishDropRules
{
	// Token: 0x02000949 RID: 2377
	public class FishDropRuleList
	{
		// Token: 0x0600490F RID: 18703 RVA: 0x00693D2C File Offset: 0x00691F2C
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

		// Token: 0x06004910 RID: 18704 RVA: 0x00693D6C File Offset: 0x00691F6C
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

		// Token: 0x06004911 RID: 18705 RVA: 0x00693DF4 File Offset: 0x00691FF4
		public void Add(FishDropRule rule)
		{
			this.Validate(rule);
			this._rules.Add(rule);
		}

		// Token: 0x06004912 RID: 18706 RVA: 0x00693E09 File Offset: 0x00692009
		private void Validate(FishDropRule rule)
		{
			if (rule.ChanceDenominator <= 0)
			{
				throw new ArgumentOutOfRangeException("FishDropRule.ChanceDenominator", "Chance Denominator must be positive non-zero number");
			}
		}

		// Token: 0x04007245 RID: 29253
		private List<FishDropRule> _rules = new List<FishDropRule>();
	}
}
