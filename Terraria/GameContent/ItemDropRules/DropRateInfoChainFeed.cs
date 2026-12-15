using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x02000651 RID: 1617
	public struct DropRateInfoChainFeed
	{
		// Token: 0x06003574 RID: 13684 RVA: 0x005E1EE9 File Offset: 0x005E00E9
		public void AddCondition(IItemDropRuleCondition condition)
		{
			if (this.conditions == null)
			{
				this.conditions = new List<IItemDropRuleCondition>();
			}
			this.conditions.Add(condition);
		}

		// Token: 0x06003575 RID: 13685 RVA: 0x005E1F0A File Offset: 0x005E010A
		public DropRateInfoChainFeed(float droprate)
		{
			this.parentDroprateChance = droprate;
			this.conditions = null;
		}

		// Token: 0x06003576 RID: 13686 RVA: 0x005E1F1C File Offset: 0x005E011C
		public DropRateInfoChainFeed With(float multiplier)
		{
			DropRateInfoChainFeed result = new DropRateInfoChainFeed(this.parentDroprateChance * multiplier);
			if (this.conditions != null)
			{
				result.conditions = new List<IItemDropRuleCondition>(this.conditions);
			}
			return result;
		}

		// Token: 0x04006545 RID: 25925
		public float parentDroprateChance;

		// Token: 0x04006546 RID: 25926
		public List<IItemDropRuleCondition> conditions;
	}
}
