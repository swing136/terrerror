using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x02000664 RID: 1636
	public class DropBasedOnMasterMode : IItemDropRule, INestedItemDropRule
	{
		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x060035B0 RID: 13744 RVA: 0x005E2A33 File Offset: 0x005E0C33
		// (set) Token: 0x060035B1 RID: 13745 RVA: 0x005E2A3B File Offset: 0x005E0C3B
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060035B2 RID: 13746 RVA: 0x005E2A44 File Offset: 0x005E0C44
		public DropBasedOnMasterMode(IItemDropRule ruleForDefault, IItemDropRule ruleForMasterMode)
		{
			this.ruleForDefault = ruleForDefault;
			this.ruleForMasterMode = ruleForMasterMode;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060035B3 RID: 13747 RVA: 0x005E2A65 File Offset: 0x005E0C65
		public bool CanDrop(DropAttemptInfo info)
		{
			if (info.IsMasterMode)
			{
				return this.ruleForMasterMode.CanDrop(info);
			}
			return this.ruleForDefault.CanDrop(info);
		}

		// Token: 0x060035B4 RID: 13748 RVA: 0x005E2A88 File Offset: 0x005E0C88
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.DidNotRunCode
			};
		}

		// Token: 0x060035B5 RID: 13749 RVA: 0x005E2AA6 File Offset: 0x005E0CA6
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info, ItemDropRuleResolveAction resolveAction)
		{
			if (info.IsMasterMode)
			{
				return resolveAction(this.ruleForMasterMode, info);
			}
			return resolveAction(this.ruleForDefault, info);
		}

		// Token: 0x060035B6 RID: 13750 RVA: 0x005E2ACC File Offset: 0x005E0CCC
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			DropRateInfoChainFeed ratesInfo2 = ratesInfo.With(1f);
			ratesInfo2.AddCondition(new Conditions.IsMasterMode());
			this.ruleForMasterMode.ReportDroprates(drops, ratesInfo2);
			DropRateInfoChainFeed ratesInfo3 = ratesInfo.With(1f);
			ratesInfo3.AddCondition(new Conditions.NotMasterMode());
			this.ruleForDefault.ReportDroprates(drops, ratesInfo3);
			Chains.ReportDroprates(this.ChainedRules, 1f, drops, ratesInfo);
		}

		// Token: 0x0400655F RID: 25951
		public IItemDropRule ruleForDefault;

		// Token: 0x04006560 RID: 25952
		public IItemDropRule ruleForMasterMode;
	}
}
