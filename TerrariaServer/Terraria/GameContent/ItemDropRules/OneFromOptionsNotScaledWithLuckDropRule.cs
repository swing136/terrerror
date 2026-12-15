using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007D0 RID: 2000
	public class OneFromOptionsNotScaledWithLuckDropRule : IItemDropRule
	{
		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x0600410E RID: 16654 RVA: 0x00640B43 File Offset: 0x0063ED43
		// (set) Token: 0x0600410F RID: 16655 RVA: 0x00640B4B File Offset: 0x0063ED4B
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x06004110 RID: 16656 RVA: 0x00640B54 File Offset: 0x0063ED54
		public OneFromOptionsNotScaledWithLuckDropRule(int chanceDenominator, int chanceNumerator, params int[] options)
		{
			this.chanceDenominator = chanceDenominator;
			this.dropIds = options;
			this.chanceNumerator = chanceNumerator;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x06004111 RID: 16657 RVA: 0x0012871C File Offset: 0x0012691C
		public bool CanDrop(DropAttemptInfo info)
		{
			return true;
		}

		// Token: 0x06004112 RID: 16658 RVA: 0x00640B7C File Offset: 0x0063ED7C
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

		// Token: 0x06004113 RID: 16659 RVA: 0x00640BEC File Offset: 0x0063EDEC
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

		// Token: 0x04006DC0 RID: 28096
		public int[] dropIds;

		// Token: 0x04006DC1 RID: 28097
		public int chanceDenominator;

		// Token: 0x04006DC2 RID: 28098
		public int chanceNumerator;
	}
}
