using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007D2 RID: 2002
	public class FromOptionsWithoutRepeatsDropRule : IItemDropRule
	{
		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x0600411A RID: 16666 RVA: 0x00640D81 File Offset: 0x0063EF81
		// (set) Token: 0x0600411B RID: 16667 RVA: 0x00640D89 File Offset: 0x0063EF89
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x0600411C RID: 16668 RVA: 0x00640D92 File Offset: 0x0063EF92
		public FromOptionsWithoutRepeatsDropRule(int dropCount, params int[] options)
		{
			this.dropCount = dropCount;
			this.dropIds = options;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x0600411D RID: 16669 RVA: 0x0012871C File Offset: 0x0012691C
		public bool CanDrop(DropAttemptInfo info)
		{
			return true;
		}

		// Token: 0x0600411E RID: 16670 RVA: 0x00640DC0 File Offset: 0x0063EFC0
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			this._temporaryAvailableItems.Clear();
			this._temporaryAvailableItems.AddRange(this.dropIds);
			int num = 0;
			while (num < this.dropCount && this._temporaryAvailableItems.Count > 0)
			{
				int index = info.rng.Next(this._temporaryAvailableItems.Count);
				CommonCode.DropItemFromNPC(info.npc, this._temporaryAvailableItems[index], 1, false);
				this._temporaryAvailableItems.RemoveAt(index);
				num++;
			}
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.Success
			};
		}

		// Token: 0x0600411F RID: 16671 RVA: 0x00640E58 File Offset: 0x0063F058
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			float parentDroprateChance = ratesInfo.parentDroprateChance;
			int num = this.dropIds.Length;
			float num2 = 1f;
			int num3 = 0;
			while (num3 < this.dropCount && num > 0)
			{
				num2 *= (float)(num - 1) / (float)num;
				num3++;
				num--;
			}
			float dropRate = (1f - num2) * parentDroprateChance;
			for (int i = 0; i < this.dropIds.Length; i++)
			{
				drops.Add(new DropRateInfo(this.dropIds[i], 1, 1, dropRate, ratesInfo.conditions));
			}
			Chains.ReportDroprates(this.ChainedRules, 1f, drops, ratesInfo);
		}

		// Token: 0x04006DC8 RID: 28104
		public int[] dropIds;

		// Token: 0x04006DC9 RID: 28105
		public int dropCount;

		// Token: 0x04006DCB RID: 28107
		private List<int> _temporaryAvailableItems = new List<int>();
	}
}
