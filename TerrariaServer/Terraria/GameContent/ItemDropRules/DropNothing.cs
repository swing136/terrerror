using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007C4 RID: 1988
	public class DropNothing : IItemDropRule
	{
		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x060040C9 RID: 16585 RVA: 0x0063FE95 File Offset: 0x0063E095
		// (set) Token: 0x060040CA RID: 16586 RVA: 0x0063FE9D File Offset: 0x0063E09D
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060040CB RID: 16587 RVA: 0x0063FEA6 File Offset: 0x0063E0A6
		public DropNothing()
		{
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060040CC RID: 16588 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public bool CanDrop(DropAttemptInfo info)
		{
			return false;
		}

		// Token: 0x060040CD RID: 16589 RVA: 0x0063FEBC File Offset: 0x0063E0BC
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.DoesntFillConditions
			};
		}

		// Token: 0x060040CE RID: 16590 RVA: 0x0063FEDA File Offset: 0x0063E0DA
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			Chains.ReportDroprates(this.ChainedRules, 1f, drops, ratesInfo);
		}
	}
}
