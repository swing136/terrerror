using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x02000662 RID: 1634
	public class DropBasedOnExtraGel : IItemDropRule, INestedItemDropRule
	{
		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x060035A2 RID: 13730 RVA: 0x005E282A File Offset: 0x005E0A2A
		// (set) Token: 0x060035A3 RID: 13731 RVA: 0x005E2832 File Offset: 0x005E0A32
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060035A4 RID: 13732 RVA: 0x005E283B File Offset: 0x005E0A3B
		public DropBasedOnExtraGel(IItemDropRule ruleForNormal, IItemDropRule ruleForExtraGel)
		{
			this.ruleForNormal = ruleForNormal;
			this.ruleForExtraGel = ruleForExtraGel;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060035A5 RID: 13733 RVA: 0x005E285C File Offset: 0x005E0A5C
		public bool CanDrop(DropAttemptInfo info)
		{
			if (SpecialSeedFeatures.ShouldDropExtraGel)
			{
				return this.ruleForExtraGel.CanDrop(info);
			}
			return this.ruleForNormal.CanDrop(info);
		}

		// Token: 0x060035A6 RID: 13734 RVA: 0x005E2880 File Offset: 0x005E0A80
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.DidNotRunCode
			};
		}

		// Token: 0x060035A7 RID: 13735 RVA: 0x005E289E File Offset: 0x005E0A9E
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info, ItemDropRuleResolveAction resolveAction)
		{
			if (SpecialSeedFeatures.ShouldDropExtraGel)
			{
				return resolveAction(this.ruleForExtraGel, info);
			}
			return resolveAction(this.ruleForNormal, info);
		}

		// Token: 0x060035A8 RID: 13736 RVA: 0x005E28C4 File Offset: 0x005E0AC4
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

		// Token: 0x04006559 RID: 25945
		public IItemDropRule ruleForNormal;

		// Token: 0x0400655A RID: 25946
		public IItemDropRule ruleForExtraGel;
	}
}
