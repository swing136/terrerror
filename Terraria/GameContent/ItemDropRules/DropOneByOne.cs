using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x0200066B RID: 1643
	public class DropOneByOne : IItemDropRule
	{
		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x060035DA RID: 13786 RVA: 0x005E32C6 File Offset: 0x005E14C6
		// (set) Token: 0x060035DB RID: 13787 RVA: 0x005E32CE File Offset: 0x005E14CE
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060035DC RID: 13788 RVA: 0x005E32D7 File Offset: 0x005E14D7
		public DropOneByOne(int itemId, DropOneByOne.Parameters parameters)
		{
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
			this.parameters = parameters;
			this.itemId = itemId;
		}

		// Token: 0x060035DD RID: 13789 RVA: 0x005E32F8 File Offset: 0x005E14F8
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			if (info.player.RollLuck(this.parameters.ChanceDenominator) < this.parameters.ChanceNumerator)
			{
				int num = info.rng.Next(this.parameters.MinimumItemDropsCount, this.parameters.MaximumItemDropsCount + 1);
				int activePlayersCount = Main.CurrentFrameFlags.ActivePlayersCount;
				int minValue = this.parameters.MinimumStackPerChunkBase + activePlayersCount * this.parameters.BonusMinDropsPerChunkPerPlayer;
				int num2 = this.parameters.MaximumStackPerChunkBase + activePlayersCount * this.parameters.BonusMaxDropsPerChunkPerPlayer;
				for (int i = 0; i < num; i++)
				{
					CommonCode.DropItemFromNPC(info.npc, this.itemId, info.rng.Next(minValue, num2 + 1), true);
				}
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

		// Token: 0x060035DE RID: 13790 RVA: 0x005E33E0 File Offset: 0x005E15E0
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			float personalDropRate = this.parameters.GetPersonalDropRate();
			float dropRate = personalDropRate * ratesInfo.parentDroprateChance;
			drops.Add(new DropRateInfo(this.itemId, this.parameters.MinimumItemDropsCount * (this.parameters.MinimumStackPerChunkBase + this.parameters.BonusMinDropsPerChunkPerPlayer), this.parameters.MaximumItemDropsCount * (this.parameters.MaximumStackPerChunkBase + this.parameters.BonusMaxDropsPerChunkPerPlayer), dropRate, ratesInfo.conditions));
			Chains.ReportDroprates(this.ChainedRules, personalDropRate, drops, ratesInfo);
		}

		// Token: 0x060035DF RID: 13791 RVA: 0x0003AE5D File Offset: 0x0003905D
		public bool CanDrop(DropAttemptInfo info)
		{
			return true;
		}

		// Token: 0x0400656D RID: 25965
		public int itemId;

		// Token: 0x0400656E RID: 25966
		public DropOneByOne.Parameters parameters;

		// Token: 0x0200066C RID: 1644
		public struct Parameters
		{
			// Token: 0x060035E0 RID: 13792 RVA: 0x005E346E File Offset: 0x005E166E
			public float GetPersonalDropRate()
			{
				return (float)this.ChanceNumerator / (float)this.ChanceDenominator;
			}

			// Token: 0x04006570 RID: 25968
			public int ChanceNumerator;

			// Token: 0x04006571 RID: 25969
			public int ChanceDenominator;

			// Token: 0x04006572 RID: 25970
			public int MinimumItemDropsCount;

			// Token: 0x04006573 RID: 25971
			public int MaximumItemDropsCount;

			// Token: 0x04006574 RID: 25972
			public int MinimumStackPerChunkBase;

			// Token: 0x04006575 RID: 25973
			public int MaximumStackPerChunkBase;

			// Token: 0x04006576 RID: 25974
			public int BonusMinDropsPerChunkPerPlayer;

			// Token: 0x04006577 RID: 25975
			public int BonusMaxDropsPerChunkPerPlayer;
		}
	}
}
