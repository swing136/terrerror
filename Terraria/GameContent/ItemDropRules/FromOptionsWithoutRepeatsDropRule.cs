using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x0200066F RID: 1647
	public class FromOptionsWithoutRepeatsDropRule : IItemDropRule
	{
		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x060035ED RID: 13805 RVA: 0x005E36BD File Offset: 0x005E18BD
		// (set) Token: 0x060035EE RID: 13806 RVA: 0x005E36C5 File Offset: 0x005E18C5
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060035EF RID: 13807 RVA: 0x005E36CE File Offset: 0x005E18CE
		public FromOptionsWithoutRepeatsDropRule(int dropCount, params int[] options)
		{
			this.dropCount = dropCount;
			this.dropIds = options;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060035F0 RID: 13808 RVA: 0x0003AE5D File Offset: 0x0003905D
		public bool CanDrop(DropAttemptInfo info)
		{
			return true;
		}

		// Token: 0x060035F1 RID: 13809 RVA: 0x005E36FC File Offset: 0x005E18FC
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

		// Token: 0x060035F2 RID: 13810 RVA: 0x005E3794 File Offset: 0x005E1994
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

		// Token: 0x04006580 RID: 25984
		public int[] dropIds;

		// Token: 0x04006581 RID: 25985
		public int dropCount;

		// Token: 0x04006583 RID: 25987
		private List<int> _temporaryAvailableItems = new List<int>();
	}
}
