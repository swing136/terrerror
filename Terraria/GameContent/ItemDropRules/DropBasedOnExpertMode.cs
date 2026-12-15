using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x02000663 RID: 1635
	public class DropBasedOnExpertMode : IItemDropRule, INestedItemDropRule
	{
		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x060035A9 RID: 13737 RVA: 0x005E292F File Offset: 0x005E0B2F
		// (set) Token: 0x060035AA RID: 13738 RVA: 0x005E2937 File Offset: 0x005E0B37
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060035AB RID: 13739 RVA: 0x005E2940 File Offset: 0x005E0B40
		public DropBasedOnExpertMode(IItemDropRule ruleForNormalMode, IItemDropRule ruleForExpertMode)
		{
			this.ruleForNormalMode = ruleForNormalMode;
			this.ruleForExpertMode = ruleForExpertMode;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060035AC RID: 13740 RVA: 0x005E2961 File Offset: 0x005E0B61
		public bool CanDrop(DropAttemptInfo info)
		{
			if (info.IsExpertMode)
			{
				return this.ruleForExpertMode.CanDrop(info);
			}
			return this.ruleForNormalMode.CanDrop(info);
		}

		// Token: 0x060035AD RID: 13741 RVA: 0x005E2984 File Offset: 0x005E0B84
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.DidNotRunCode
			};
		}

		// Token: 0x060035AE RID: 13742 RVA: 0x005E29A2 File Offset: 0x005E0BA2
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info, ItemDropRuleResolveAction resolveAction)
		{
			if (info.IsExpertMode)
			{
				return resolveAction(this.ruleForExpertMode, info);
			}
			return resolveAction(this.ruleForNormalMode, info);
		}

		// Token: 0x060035AF RID: 13743 RVA: 0x005E29C8 File Offset: 0x005E0BC8
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			DropRateInfoChainFeed ratesInfo2 = ratesInfo.With(1f);
			ratesInfo2.AddCondition(new Conditions.IsExpert());
			this.ruleForExpertMode.ReportDroprates(drops, ratesInfo2);
			DropRateInfoChainFeed ratesInfo3 = ratesInfo.With(1f);
			ratesInfo3.AddCondition(new Conditions.NotExpert());
			this.ruleForNormalMode.ReportDroprates(drops, ratesInfo3);
			Chains.ReportDroprates(this.ChainedRules, 1f, drops, ratesInfo);
		}

		// Token: 0x0400655C RID: 25948
		public IItemDropRule ruleForNormalMode;

		// Token: 0x0400655D RID: 25949
		public IItemDropRule ruleForExpertMode;
	}
}
