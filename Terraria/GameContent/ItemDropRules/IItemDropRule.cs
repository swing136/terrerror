using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x02000652 RID: 1618
	public interface IItemDropRule
	{
		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06003577 RID: 13687
		List<IItemDropRuleChainAttempt> ChainedRules { get; }

		// Token: 0x06003578 RID: 13688
		bool CanDrop(DropAttemptInfo info);

		// Token: 0x06003579 RID: 13689
		void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo);

		// Token: 0x0600357A RID: 13690
		ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info);
	}
}
