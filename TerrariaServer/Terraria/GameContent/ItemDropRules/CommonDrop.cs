using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007BE RID: 1982
	public class CommonDrop : IItemDropRule
	{
		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x060040B5 RID: 16565 RVA: 0x0063FA11 File Offset: 0x0063DC11
		// (set) Token: 0x060040B6 RID: 16566 RVA: 0x0063FA19 File Offset: 0x0063DC19
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060040B7 RID: 16567 RVA: 0x0063FA22 File Offset: 0x0063DC22
		public CommonDrop(int itemId, int chanceDenominator, int amountDroppedMinimum = 1, int amountDroppedMaximum = 1, int chanceNumerator = 1)
		{
			this.itemId = itemId;
			this.chanceDenominator = chanceDenominator;
			this.amountDroppedMinimum = amountDroppedMinimum;
			this.amountDroppedMaximum = amountDroppedMaximum;
			this.chanceNumerator = chanceNumerator;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060040B8 RID: 16568 RVA: 0x0012871C File Offset: 0x0012691C
		public virtual bool CanDrop(DropAttemptInfo info)
		{
			return true;
		}

		// Token: 0x060040B9 RID: 16569 RVA: 0x0063FA5C File Offset: 0x0063DC5C
		public virtual ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			if (info.player.RollLuck(this.chanceDenominator) < this.chanceNumerator)
			{
				CommonCode.DropItemFromNPC(info.npc, this.itemId, info.rng.Next(this.amountDroppedMinimum, this.amountDroppedMaximum + 1), false);
				return new ItemDropAttemptResult
				{
					State = ItemDropAttemptResultState.Success
				};
			}
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.FailedRandomRoll
			};
		}

		// Token: 0x060040BA RID: 16570 RVA: 0x0063FAD0 File Offset: 0x0063DCD0
		public virtual void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			float num = (float)this.chanceNumerator / (float)this.chanceDenominator;
			float dropRate = num * ratesInfo.parentDroprateChance;
			drops.Add(new DropRateInfo(this.itemId, this.amountDroppedMinimum, this.amountDroppedMaximum, dropRate, ratesInfo.conditions));
			Chains.ReportDroprates(this.ChainedRules, num, drops, ratesInfo);
		}

		// Token: 0x04006D97 RID: 28055
		public int itemId;

		// Token: 0x04006D98 RID: 28056
		public int chanceDenominator;

		// Token: 0x04006D99 RID: 28057
		public int amountDroppedMinimum;

		// Token: 0x04006D9A RID: 28058
		public int amountDroppedMaximum;

		// Token: 0x04006D9B RID: 28059
		public int chanceNumerator;
	}
}
