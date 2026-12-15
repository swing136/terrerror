using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007C6 RID: 1990
	public class DropBasedOnExpertMode : IItemDropRule, INestedItemDropRule
	{
		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x060040D6 RID: 16598 RVA: 0x0063FFF3 File Offset: 0x0063E1F3
		// (set) Token: 0x060040D7 RID: 16599 RVA: 0x0063FFFB File Offset: 0x0063E1FB
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060040D8 RID: 16600 RVA: 0x00640004 File Offset: 0x0063E204
		public DropBasedOnExpertMode(IItemDropRule ruleForNormalMode, IItemDropRule ruleForExpertMode)
		{
			this.ruleForNormalMode = ruleForNormalMode;
			this.ruleForExpertMode = ruleForExpertMode;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060040D9 RID: 16601 RVA: 0x00640025 File Offset: 0x0063E225
		public bool CanDrop(DropAttemptInfo info)
		{
			if (info.IsExpertMode)
			{
				return this.ruleForExpertMode.CanDrop(info);
			}
			return this.ruleForNormalMode.CanDrop(info);
		}

		// Token: 0x060040DA RID: 16602 RVA: 0x00640048 File Offset: 0x0063E248
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.DidNotRunCode
			};
		}

		// Token: 0x060040DB RID: 16603 RVA: 0x00640066 File Offset: 0x0063E266
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info, ItemDropRuleResolveAction resolveAction)
		{
			if (info.IsExpertMode)
			{
				return resolveAction(this.ruleForExpertMode, info);
			}
			return resolveAction(this.ruleForNormalMode, info);
		}

		// Token: 0x060040DC RID: 16604 RVA: 0x0064008C File Offset: 0x0063E28C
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

		// Token: 0x04006DA4 RID: 28068
		public IItemDropRule ruleForNormalMode;

		// Token: 0x04006DA5 RID: 28069
		public IItemDropRule ruleForExpertMode;
	}
}
