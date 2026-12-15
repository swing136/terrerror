using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007D4 RID: 2004
	public static class Chains
	{
		// Token: 0x06004127 RID: 16679 RVA: 0x00641014 File Offset: 0x0063F214
		public static void ReportDroprates(List<IItemDropRuleChainAttempt> ChainedRules, float personalDropRate, List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			foreach (IItemDropRuleChainAttempt itemDropRuleChainAttempt in ChainedRules)
			{
				itemDropRuleChainAttempt.ReportDroprates(personalDropRate, drops, ratesInfo);
			}
		}

		// Token: 0x06004128 RID: 16680 RVA: 0x00641064 File Offset: 0x0063F264
		public static IItemDropRule OnFailedRoll(this IItemDropRule rule, IItemDropRule ruleToChain, bool hideLootReport = false)
		{
			rule.ChainedRules.Add(new Chains.TryIfFailedRandomRoll(ruleToChain, hideLootReport));
			return ruleToChain;
		}

		// Token: 0x06004129 RID: 16681 RVA: 0x00641079 File Offset: 0x0063F279
		public static IItemDropRule OnSuccess(this IItemDropRule rule, IItemDropRule ruleToChain, bool hideLootReport = false)
		{
			rule.ChainedRules.Add(new Chains.TryIfSucceeded(ruleToChain, hideLootReport));
			return ruleToChain;
		}

		// Token: 0x0600412A RID: 16682 RVA: 0x0064108E File Offset: 0x0063F28E
		public static IItemDropRule OnFailedConditions(this IItemDropRule rule, IItemDropRule ruleToChain, bool hideLootReport = false)
		{
			rule.ChainedRules.Add(new Chains.TryIfDoesntFillConditions(ruleToChain, hideLootReport));
			return ruleToChain;
		}

		// Token: 0x020007D5 RID: 2005
		public class TryIfFailedRandomRoll : IItemDropRuleChainAttempt
		{
			// Token: 0x170004E3 RID: 1251
			// (get) Token: 0x0600412B RID: 16683 RVA: 0x006410A3 File Offset: 0x0063F2A3
			// (set) Token: 0x0600412C RID: 16684 RVA: 0x006410AB File Offset: 0x0063F2AB
			public IItemDropRule RuleToChain { get; private set; }

			// Token: 0x0600412D RID: 16685 RVA: 0x006410B4 File Offset: 0x0063F2B4
			public TryIfFailedRandomRoll(IItemDropRule rule, bool hideLootReport = false)
			{
				this.RuleToChain = rule;
				this.hideLootReport = hideLootReport;
			}

			// Token: 0x0600412E RID: 16686 RVA: 0x006410CA File Offset: 0x0063F2CA
			public bool CanChainIntoRule(ItemDropAttemptResult parentResult)
			{
				return parentResult.State == ItemDropAttemptResultState.FailedRandomRoll;
			}

			// Token: 0x0600412F RID: 16687 RVA: 0x006410D5 File Offset: 0x0063F2D5
			public void ReportDroprates(float personalDropRate, List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
			{
				if (this.hideLootReport)
				{
					return;
				}
				this.RuleToChain.ReportDroprates(drops, ratesInfo.With(1f - personalDropRate));
			}

			// Token: 0x04006DD0 RID: 28112
			public bool hideLootReport;
		}

		// Token: 0x020007D6 RID: 2006
		public class TryIfSucceeded : IItemDropRuleChainAttempt
		{
			// Token: 0x170004E4 RID: 1252
			// (get) Token: 0x06004130 RID: 16688 RVA: 0x006410FA File Offset: 0x0063F2FA
			// (set) Token: 0x06004131 RID: 16689 RVA: 0x00641102 File Offset: 0x0063F302
			public IItemDropRule RuleToChain { get; private set; }

			// Token: 0x06004132 RID: 16690 RVA: 0x0064110B File Offset: 0x0063F30B
			public TryIfSucceeded(IItemDropRule rule, bool hideLootReport = false)
			{
				this.RuleToChain = rule;
				this.hideLootReport = hideLootReport;
			}

			// Token: 0x06004133 RID: 16691 RVA: 0x00641121 File Offset: 0x0063F321
			public bool CanChainIntoRule(ItemDropAttemptResult parentResult)
			{
				return parentResult.State == ItemDropAttemptResultState.Success;
			}

			// Token: 0x06004134 RID: 16692 RVA: 0x0064112C File Offset: 0x0063F32C
			public void ReportDroprates(float personalDropRate, List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
			{
				if (this.hideLootReport)
				{
					return;
				}
				this.RuleToChain.ReportDroprates(drops, ratesInfo.With(personalDropRate));
			}

			// Token: 0x04006DD2 RID: 28114
			public bool hideLootReport;
		}

		// Token: 0x020007D7 RID: 2007
		public class TryIfDoesntFillConditions : IItemDropRuleChainAttempt
		{
			// Token: 0x170004E5 RID: 1253
			// (get) Token: 0x06004135 RID: 16693 RVA: 0x0064114B File Offset: 0x0063F34B
			// (set) Token: 0x06004136 RID: 16694 RVA: 0x00641153 File Offset: 0x0063F353
			public IItemDropRule RuleToChain { get; private set; }

			// Token: 0x06004137 RID: 16695 RVA: 0x0064115C File Offset: 0x0063F35C
			public TryIfDoesntFillConditions(IItemDropRule rule, bool hideLootReport = false)
			{
				this.RuleToChain = rule;
				this.hideLootReport = hideLootReport;
			}

			// Token: 0x06004138 RID: 16696 RVA: 0x00641172 File Offset: 0x0063F372
			public bool CanChainIntoRule(ItemDropAttemptResult parentResult)
			{
				return parentResult.State == ItemDropAttemptResultState.DoesntFillConditions;
			}

			// Token: 0x06004139 RID: 16697 RVA: 0x0064117D File Offset: 0x0063F37D
			public void ReportDroprates(float personalDropRate, List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
			{
				if (this.hideLootReport)
				{
					return;
				}
				this.RuleToChain.ReportDroprates(drops, ratesInfo.With(personalDropRate));
			}

			// Token: 0x04006DD4 RID: 28116
			public bool hideLootReport;
		}
	}
}
