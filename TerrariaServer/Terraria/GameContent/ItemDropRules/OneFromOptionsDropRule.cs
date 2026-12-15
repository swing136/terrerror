using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007D1 RID: 2001
	public class OneFromOptionsDropRule : IItemDropRule
	{
		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06004114 RID: 16660 RVA: 0x00640C61 File Offset: 0x0063EE61
		// (set) Token: 0x06004115 RID: 16661 RVA: 0x00640C69 File Offset: 0x0063EE69
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x06004116 RID: 16662 RVA: 0x00640C72 File Offset: 0x0063EE72
		public OneFromOptionsDropRule(int chanceDenominator, int chanceNumerator, params int[] options)
		{
			this.chanceDenominator = chanceDenominator;
			this.chanceNumerator = chanceNumerator;
			this.dropIds = options;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x06004117 RID: 16663 RVA: 0x0012871C File Offset: 0x0012691C
		public bool CanDrop(DropAttemptInfo info)
		{
			return true;
		}

		// Token: 0x06004118 RID: 16664 RVA: 0x00640C9C File Offset: 0x0063EE9C
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			if (info.player.RollLuck(this.chanceDenominator) < this.chanceNumerator)
			{
				CommonCode.DropItemFromNPC(info.npc, this.dropIds[info.rng.Next(this.dropIds.Length)], 1, false);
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

		// Token: 0x06004119 RID: 16665 RVA: 0x00640D0C File Offset: 0x0063EF0C
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			float num = (float)this.chanceNumerator / (float)this.chanceDenominator;
			float num2 = num * ratesInfo.parentDroprateChance;
			float dropRate = 1f / (float)this.dropIds.Length * num2;
			for (int i = 0; i < this.dropIds.Length; i++)
			{
				drops.Add(new DropRateInfo(this.dropIds[i], 1, 1, dropRate, ratesInfo.conditions));
			}
			Chains.ReportDroprates(this.ChainedRules, num, drops, ratesInfo);
		}

		// Token: 0x04006DC4 RID: 28100
		public int[] dropIds;

		// Token: 0x04006DC5 RID: 28101
		public int chanceDenominator;

		// Token: 0x04006DC6 RID: 28102
		public int chanceNumerator;
	}
}
