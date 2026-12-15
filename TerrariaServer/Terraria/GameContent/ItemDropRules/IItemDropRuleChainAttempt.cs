using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007B9 RID: 1977
	public interface IItemDropRuleChainAttempt
	{
		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x060040A9 RID: 16553
		IItemDropRule RuleToChain { get; }

		// Token: 0x060040AA RID: 16554
		bool CanChainIntoRule(ItemDropAttemptResult parentResult);

		// Token: 0x060040AB RID: 16555
		void ReportDroprates(float personalDropRate, List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo);
	}
}
