using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x02000671 RID: 1649
	public static class Chains
	{
		// Token: 0x060035FA RID: 13818 RVA: 0x005E3950 File Offset: 0x005E1B50
		public static void ReportDroprates(List<IItemDropRuleChainAttempt> ChainedRules, float personalDropRate, List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			foreach (IItemDropRuleChainAttempt itemDropRuleChainAttempt in ChainedRules)
			{
				itemDropRuleChainAttempt.ReportDroprates(personalDropRate, drops, ratesInfo);
			}
		}

		// Token: 0x060035FB RID: 13819 RVA: 0x005E39A0 File Offset: 0x005E1BA0
		public static IItemDropRule OnFailedRoll(this IItemDropRule rule, IItemDropRule ruleToChain, bool hideLootReport = false)
		{
			rule.ChainedRules.Add(new Chains.TryIfFailedRandomRoll(ruleToChain, hideLootReport));
			return ruleToChain;
		}

		// Token: 0x060035FC RID: 13820 RVA: 0x005E39B5 File Offset: 0x005E1BB5
		public static IItemDropRule OnSuccess(this IItemDropRule rule, IItemDropRule ruleToChain, bool hideLootReport = false)
		{
			rule.ChainedRules.Add(new Chains.TryIfSucceeded(ruleToChain, hideLootReport));
			return ruleToChain;
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x005E39CA File Offset: 0x005E1BCA
		public static IItemDropRule OnFailedConditions(this IItemDropRule rule, IItemDropRule ruleToChain, bool hideLootReport = false)
		{
			rule.ChainedRules.Add(new Chains.TryIfDoesntFillConditions(ruleToChain, hideLootReport));
			return ruleToChain;
		}

		// Token: 0x02000672 RID: 1650
		public class TryIfFailedRandomRoll : IItemDropRuleChainAttempt
		{
			// Token: 0x1700045D RID: 1117
			// (get) Token: 0x060035FE RID: 13822 RVA: 0x005E39DF File Offset: 0x005E1BDF
			// (set) Token: 0x060035FF RID: 13823 RVA: 0x005E39E7 File Offset: 0x005E1BE7
			public IItemDropRule RuleToChain { get; private set; }

			// Token: 0x06003600 RID: 13824 RVA: 0x005E39F0 File Offset: 0x005E1BF0
			public TryIfFailedRandomRoll(IItemDropRule rule, bool hideLootReport = false)
			{
				this.RuleToChain = rule;
				this.hideLootReport = hideLootReport;
			}

			// Token: 0x06003601 RID: 13825 RVA: 0x005E3A06 File Offset: 0x005E1C06
			public bool CanChainIntoRule(ItemDropAttemptResult parentResult)
			{
				return parentResult.State == ItemDropAttemptResultState.FailedRandomRoll;
			}

			// Token: 0x06003602 RID: 13826 RVA: 0x005E3A11 File Offset: 0x005E1C11
			public void ReportDroprates(float personalDropRate, List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
			{
				if (this.hideLootReport)
				{
					return;
				}
				this.RuleToChain.ReportDroprates(drops, ratesInfo.With(1f - personalDropRate));
			}

			// Token: 0x04006588 RID: 25992
			public bool hideLootReport;
		}

		// Token: 0x02000673 RID: 1651
		public class TryIfSucceeded : IItemDropRuleChainAttempt
		{
			// Token: 0x1700045E RID: 1118
			// (get) Token: 0x06003603 RID: 13827 RVA: 0x005E3A36 File Offset: 0x005E1C36
			// (set) Token: 0x06003604 RID: 13828 RVA: 0x005E3A3E File Offset: 0x005E1C3E
			public IItemDropRule RuleToChain { get; private set; }

			// Token: 0x06003605 RID: 13829 RVA: 0x005E3A47 File Offset: 0x005E1C47
			public TryIfSucceeded(IItemDropRule rule, bool hideLootReport = false)
			{
				this.RuleToChain = rule;
				this.hideLootReport = hideLootReport;
			}

			// Token: 0x06003606 RID: 13830 RVA: 0x005E3A5D File Offset: 0x005E1C5D
			public bool CanChainIntoRule(ItemDropAttemptResult parentResult)
			{
				return parentResult.State == ItemDropAttemptResultState.Success;
			}

			// Token: 0x06003607 RID: 13831 RVA: 0x005E3A68 File Offset: 0x005E1C68
			public void ReportDroprates(float personalDropRate, List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
			{
				if (this.hideLootReport)
				{
					return;
				}
				this.RuleToChain.ReportDroprates(drops, ratesInfo.With(personalDropRate));
			}

			// Token: 0x0400658A RID: 25994
			public bool hideLootReport;
		}

		// Token: 0x02000674 RID: 1652
		public class TryIfDoesntFillConditions : IItemDropRuleChainAttempt
		{
			// Token: 0x1700045F RID: 1119
			// (get) Token: 0x06003608 RID: 13832 RVA: 0x005E3A87 File Offset: 0x005E1C87
			// (set) Token: 0x06003609 RID: 13833 RVA: 0x005E3A8F File Offset: 0x005E1C8F
			public IItemDropRule RuleToChain { get; private set; }

			// Token: 0x0600360A RID: 13834 RVA: 0x005E3A98 File Offset: 0x005E1C98
			public TryIfDoesntFillConditions(IItemDropRule rule, bool hideLootReport = false)
			{
				this.RuleToChain = rule;
				this.hideLootReport = hideLootReport;
			}

			// Token: 0x0600360B RID: 13835 RVA: 0x005E3AAE File Offset: 0x005E1CAE
			public bool CanChainIntoRule(ItemDropAttemptResult parentResult)
			{
				return parentResult.State == ItemDropAttemptResultState.DoesntFillConditions;
			}

			// Token: 0x0600360C RID: 13836 RVA: 0x005E3AB9 File Offset: 0x005E1CB9
			public void ReportDroprates(float personalDropRate, List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
			{
				if (this.hideLootReport)
				{
					return;
				}
				this.RuleToChain.ReportDroprates(drops, ratesInfo.With(personalDropRate));
			}

			// Token: 0x0400658C RID: 25996
			public bool hideLootReport;
		}
	}
}
