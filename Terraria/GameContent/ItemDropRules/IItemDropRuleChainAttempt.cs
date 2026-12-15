using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x02000656 RID: 1622
	public interface IItemDropRuleChainAttempt
	{
		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x0600357C RID: 13692
		IItemDropRule RuleToChain { get; }

		// Token: 0x0600357D RID: 13693
		bool CanChainIntoRule(ItemDropAttemptResult parentResult);

		// Token: 0x0600357E RID: 13694
		void ReportDroprates(float personalDropRate, List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo);
	}
}
