using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007B5 RID: 1973
	public interface IItemDropRule
	{
		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x060040A4 RID: 16548
		List<IItemDropRuleChainAttempt> ChainedRules { get; }

		// Token: 0x060040A5 RID: 16549
		bool CanDrop(DropAttemptInfo info);

		// Token: 0x060040A6 RID: 16550
		void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo);

		// Token: 0x060040A7 RID: 16551
		ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info);
	}
}
