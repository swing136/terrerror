using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007CC RID: 1996
	public class ItemDropWithConditionRule : CommonDrop
	{
		// Token: 0x060040FE RID: 16638 RVA: 0x0064087B File Offset: 0x0063EA7B
		public ItemDropWithConditionRule(int itemId, int chanceDenominator, int amountDroppedMinimum, int amountDroppedMaximum, IItemDropRuleCondition condition, int chanceNumerator = 1) : base(itemId, chanceDenominator, amountDroppedMinimum, amountDroppedMaximum, chanceNumerator)
		{
			this.condition = condition;
		}

		// Token: 0x060040FF RID: 16639 RVA: 0x00640892 File Offset: 0x0063EA92
		public override bool CanDrop(DropAttemptInfo info)
		{
			return this.condition.CanDrop(info);
		}

		// Token: 0x06004100 RID: 16640 RVA: 0x006408A0 File Offset: 0x0063EAA0
		public override void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			DropRateInfoChainFeed dropRateInfoChainFeed = ratesInfo.With(1f);
			dropRateInfoChainFeed.AddCondition(this.condition);
			float num = (float)this.chanceNumerator / (float)this.chanceDenominator;
			float dropRate = num * dropRateInfoChainFeed.parentDroprateChance;
			drops.Add(new DropRateInfo(this.itemId, this.amountDroppedMinimum, this.amountDroppedMaximum, dropRate, dropRateInfoChainFeed.conditions));
			Chains.ReportDroprates(base.ChainedRules, num, drops, dropRateInfoChainFeed);
		}

		// Token: 0x04006DB2 RID: 28082
		public IItemDropRuleCondition condition;
	}
}
