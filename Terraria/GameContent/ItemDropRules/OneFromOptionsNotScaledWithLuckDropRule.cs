using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x0200066D RID: 1645
	public class OneFromOptionsNotScaledWithLuckDropRule : IItemDropRule
	{
		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x060035E1 RID: 13793 RVA: 0x005E347F File Offset: 0x005E167F
		// (set) Token: 0x060035E2 RID: 13794 RVA: 0x005E3487 File Offset: 0x005E1687
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060035E3 RID: 13795 RVA: 0x005E3490 File Offset: 0x005E1690
		public OneFromOptionsNotScaledWithLuckDropRule(int chanceDenominator, int chanceNumerator, params int[] options)
		{
			this.chanceDenominator = chanceDenominator;
			this.dropIds = options;
			this.chanceNumerator = chanceNumerator;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060035E4 RID: 13796 RVA: 0x0003AE5D File Offset: 0x0003905D
		public bool CanDrop(DropAttemptInfo info)
		{
			return true;
		}

		// Token: 0x060035E5 RID: 13797 RVA: 0x005E34B8 File Offset: 0x005E16B8
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			if (info.rng.Next(this.chanceDenominator) < this.chanceNumerator)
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

		// Token: 0x060035E6 RID: 13798 RVA: 0x005E3528 File Offset: 0x005E1728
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

		// Token: 0x04006578 RID: 25976
		public int[] dropIds;

		// Token: 0x04006579 RID: 25977
		public int chanceDenominator;

		// Token: 0x0400657A RID: 25978
		public int chanceNumerator;
	}
}
