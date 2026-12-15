using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x0200066A RID: 1642
	public class LeadingConditionRule : IItemDropRule
	{
		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x060035D4 RID: 13780 RVA: 0x005E324E File Offset: 0x005E144E
		// (set) Token: 0x060035D5 RID: 13781 RVA: 0x005E3256 File Offset: 0x005E1456
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060035D6 RID: 13782 RVA: 0x005E325F File Offset: 0x005E145F
		public LeadingConditionRule(IItemDropRuleCondition condition)
		{
			this.condition = condition;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060035D7 RID: 13783 RVA: 0x005E3279 File Offset: 0x005E1479
		public bool CanDrop(DropAttemptInfo info)
		{
			return this.condition.CanDrop(info);
		}

		// Token: 0x060035D8 RID: 13784 RVA: 0x005E3287 File Offset: 0x005E1487
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			ratesInfo.AddCondition(this.condition);
			Chains.ReportDroprates(this.ChainedRules, 1f, drops, ratesInfo);
		}

		// Token: 0x060035D9 RID: 13785 RVA: 0x005E32A8 File Offset: 0x005E14A8
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.Success
			};
		}

		// Token: 0x0400656B RID: 25963
		public IItemDropRuleCondition condition;
	}
}
