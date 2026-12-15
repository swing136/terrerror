using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x0200066E RID: 1646
	public class OneFromOptionsDropRule : IItemDropRule
	{
		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x060035E7 RID: 13799 RVA: 0x005E359D File Offset: 0x005E179D
		// (set) Token: 0x060035E8 RID: 13800 RVA: 0x005E35A5 File Offset: 0x005E17A5
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060035E9 RID: 13801 RVA: 0x005E35AE File Offset: 0x005E17AE
		public OneFromOptionsDropRule(int chanceDenominator, int chanceNumerator, params int[] options)
		{
			this.chanceDenominator = chanceDenominator;
			this.chanceNumerator = chanceNumerator;
			this.dropIds = options;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060035EA RID: 13802 RVA: 0x0003AE5D File Offset: 0x0003905D
		public bool CanDrop(DropAttemptInfo info)
		{
			return true;
		}

		// Token: 0x060035EB RID: 13803 RVA: 0x005E35D8 File Offset: 0x005E17D8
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

		// Token: 0x060035EC RID: 13804 RVA: 0x005E3648 File Offset: 0x005E1848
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

		// Token: 0x0400657C RID: 25980
		public int[] dropIds;

		// Token: 0x0400657D RID: 25981
		public int chanceDenominator;

		// Token: 0x0400657E RID: 25982
		public int chanceNumerator;
	}
}
