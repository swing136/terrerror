using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x0200065B RID: 1627
	public class CommonDrop : IItemDropRule
	{
		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06003588 RID: 13704 RVA: 0x005E234D File Offset: 0x005E054D
		// (set) Token: 0x06003589 RID: 13705 RVA: 0x005E2355 File Offset: 0x005E0555
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x0600358A RID: 13706 RVA: 0x005E235E File Offset: 0x005E055E
		public CommonDrop(int itemId, int chanceDenominator, int amountDroppedMinimum = 1, int amountDroppedMaximum = 1, int chanceNumerator = 1)
		{
			this.itemId = itemId;
			this.chanceDenominator = chanceDenominator;
			this.amountDroppedMinimum = amountDroppedMinimum;
			this.amountDroppedMaximum = amountDroppedMaximum;
			this.chanceNumerator = chanceNumerator;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x0600358B RID: 13707 RVA: 0x0003AE5D File Offset: 0x0003905D
		public virtual bool CanDrop(DropAttemptInfo info)
		{
			return true;
		}

		// Token: 0x0600358C RID: 13708 RVA: 0x005E2398 File Offset: 0x005E0598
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

		// Token: 0x0600358D RID: 13709 RVA: 0x005E240C File Offset: 0x005E060C
		public virtual void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			float num = (float)this.chanceNumerator / (float)this.chanceDenominator;
			float dropRate = num * ratesInfo.parentDroprateChance;
			drops.Add(new DropRateInfo(this.itemId, this.amountDroppedMinimum, this.amountDroppedMaximum, dropRate, ratesInfo.conditions));
			Chains.ReportDroprates(this.ChainedRules, num, drops, ratesInfo);
		}

		// Token: 0x0400654F RID: 25935
		public int itemId;

		// Token: 0x04006550 RID: 25936
		public int chanceDenominator;

		// Token: 0x04006551 RID: 25937
		public int amountDroppedMinimum;

		// Token: 0x04006552 RID: 25938
		public int amountDroppedMaximum;

		// Token: 0x04006553 RID: 25939
		public int chanceNumerator;
	}
}
