using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007B4 RID: 1972
	public struct DropRateInfoChainFeed
	{
		// Token: 0x060040A1 RID: 16545 RVA: 0x0063F5AD File Offset: 0x0063D7AD
		public void AddCondition(IItemDropRuleCondition condition)
		{
			if (this.conditions == null)
			{
				this.conditions = new List<IItemDropRuleCondition>();
			}
			this.conditions.Add(condition);
		}

		// Token: 0x060040A2 RID: 16546 RVA: 0x0063F5CE File Offset: 0x0063D7CE
		public DropRateInfoChainFeed(float droprate)
		{
			this.parentDroprateChance = droprate;
			this.conditions = null;
		}

		// Token: 0x060040A3 RID: 16547 RVA: 0x0063F5E0 File Offset: 0x0063D7E0
		public DropRateInfoChainFeed With(float multiplier)
		{
			DropRateInfoChainFeed result = new DropRateInfoChainFeed(this.parentDroprateChance * multiplier);
			if (this.conditions != null)
			{
				result.conditions = new List<IItemDropRuleCondition>(this.conditions);
			}
			return result;
		}

		// Token: 0x04006D8D RID: 28045
		public float parentDroprateChance;

		// Token: 0x04006D8E RID: 28046
		public List<IItemDropRuleCondition> conditions;
	}
}
