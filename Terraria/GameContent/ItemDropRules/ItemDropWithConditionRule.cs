using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x02000669 RID: 1641
	public class ItemDropWithConditionRule : CommonDrop
	{
		// Token: 0x060035D1 RID: 13777 RVA: 0x005E31B7 File Offset: 0x005E13B7
		public ItemDropWithConditionRule(int itemId, int chanceDenominator, int amountDroppedMinimum, int amountDroppedMaximum, IItemDropRuleCondition condition, int chanceNumerator = 1) : base(itemId, chanceDenominator, amountDroppedMinimum, amountDroppedMaximum, chanceNumerator)
		{
			this.condition = condition;
		}

		// Token: 0x060035D2 RID: 13778 RVA: 0x005E31CE File Offset: 0x005E13CE
		public override bool CanDrop(DropAttemptInfo info)
		{
			return this.condition.CanDrop(info);
		}

		// Token: 0x060035D3 RID: 13779 RVA: 0x005E31DC File Offset: 0x005E13DC
		public override void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			DropRateInfoChainFeed dropRateInfoChainFeed = ratesInfo.With(1f);
			dropRateInfoChainFeed.AddCondition(this.condition);
			float num = (float)this.chanceNumerator / (float)this.chanceDenominator;
			float dropRate = num * dropRateInfoChainFeed.parentDroprateChance;
			drops.Add(new DropRateInfo(this.itemId, this.amountDroppedMinimum, this.amountDroppedMaximum, dropRate, dropRateInfoChainFeed.conditions));
			Chains.ReportDroprates(base.ChainedRules, num, drops, dropRateInfoChainFeed);
		}

		// Token: 0x0400656A RID: 25962
		public IItemDropRuleCondition condition;
	}
}
