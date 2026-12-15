using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x02000661 RID: 1633
	public class DropNothing : IItemDropRule
	{
		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x0600359C RID: 13724 RVA: 0x005E27D1 File Offset: 0x005E09D1
		// (set) Token: 0x0600359D RID: 13725 RVA: 0x005E27D9 File Offset: 0x005E09D9
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x0600359E RID: 13726 RVA: 0x005E27E2 File Offset: 0x005E09E2
		public DropNothing()
		{
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x0600359F RID: 13727 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public bool CanDrop(DropAttemptInfo info)
		{
			return false;
		}

		// Token: 0x060035A0 RID: 13728 RVA: 0x005E27F8 File Offset: 0x005E09F8
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.DoesntFillConditions
			};
		}

		// Token: 0x060035A1 RID: 13729 RVA: 0x005E2816 File Offset: 0x005E0A16
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			Chains.ReportDroprates(this.ChainedRules, 1f, drops, ratesInfo);
		}
	}
}
