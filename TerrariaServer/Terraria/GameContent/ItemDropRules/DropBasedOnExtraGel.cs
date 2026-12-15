using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007C5 RID: 1989
	public class DropBasedOnExtraGel : IItemDropRule, INestedItemDropRule
	{
		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x060040CF RID: 16591 RVA: 0x0063FEEE File Offset: 0x0063E0EE
		// (set) Token: 0x060040D0 RID: 16592 RVA: 0x0063FEF6 File Offset: 0x0063E0F6
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060040D1 RID: 16593 RVA: 0x0063FEFF File Offset: 0x0063E0FF
		public DropBasedOnExtraGel(IItemDropRule ruleForNormal, IItemDropRule ruleForExtraGel)
		{
			this.ruleForNormal = ruleForNormal;
			this.ruleForExtraGel = ruleForExtraGel;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060040D2 RID: 16594 RVA: 0x0063FF20 File Offset: 0x0063E120
		public bool CanDrop(DropAttemptInfo info)
		{
			if (SpecialSeedFeatures.ShouldDropExtraGel)
			{
				return this.ruleForExtraGel.CanDrop(info);
			}
			return this.ruleForNormal.CanDrop(info);
		}

		// Token: 0x060040D3 RID: 16595 RVA: 0x0063FF44 File Offset: 0x0063E144
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.DidNotRunCode
			};
		}

		// Token: 0x060040D4 RID: 16596 RVA: 0x0063FF62 File Offset: 0x0063E162
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info, ItemDropRuleResolveAction resolveAction)
		{
			if (SpecialSeedFeatures.ShouldDropExtraGel)
			{
				return resolveAction(this.ruleForExtraGel, info);
			}
			return resolveAction(this.ruleForNormal, info);
		}

		// Token: 0x060040D5 RID: 16597 RVA: 0x0063FF88 File Offset: 0x0063E188
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			DropRateInfoChainFeed ratesInfo2 = ratesInfo.With(1f);
			ratesInfo2.AddCondition(new Conditions.DropExtraGel());
			this.ruleForExtraGel.ReportDroprates(drops, ratesInfo2);
			DropRateInfoChainFeed ratesInfo3 = ratesInfo.With(1f);
			ratesInfo3.AddCondition(new Conditions.NotDropExtraGel());
			this.ruleForNormal.ReportDroprates(drops, ratesInfo3);
			Chains.ReportDroprates(this.ChainedRules, 1f, drops, ratesInfo);
		}

		// Token: 0x04006DA1 RID: 28065
		public IItemDropRule ruleForNormal;

		// Token: 0x04006DA2 RID: 28066
		public IItemDropRule ruleForExtraGel;
	}
}
