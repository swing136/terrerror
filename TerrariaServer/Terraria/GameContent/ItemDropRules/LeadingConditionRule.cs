using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007CD RID: 1997
	public class LeadingConditionRule : IItemDropRule
	{
		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06004101 RID: 16641 RVA: 0x00640912 File Offset: 0x0063EB12
		// (set) Token: 0x06004102 RID: 16642 RVA: 0x0064091A File Offset: 0x0063EB1A
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x06004103 RID: 16643 RVA: 0x00640923 File Offset: 0x0063EB23
		public LeadingConditionRule(IItemDropRuleCondition condition)
		{
			this.condition = condition;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x06004104 RID: 16644 RVA: 0x0064093D File Offset: 0x0063EB3D
		public bool CanDrop(DropAttemptInfo info)
		{
			return this.condition.CanDrop(info);
		}

		// Token: 0x06004105 RID: 16645 RVA: 0x0064094B File Offset: 0x0063EB4B
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			ratesInfo.AddCondition(this.condition);
			Chains.ReportDroprates(this.ChainedRules, 1f, drops, ratesInfo);
		}

		// Token: 0x06004106 RID: 16646 RVA: 0x0064096C File Offset: 0x0063EB6C
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.Success
			};
		}

		// Token: 0x04006DB3 RID: 28083
		public IItemDropRuleCondition condition;
	}
}
