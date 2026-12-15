using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007CE RID: 1998
	public class DropOneByOne : IItemDropRule
	{
		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06004107 RID: 16647 RVA: 0x0064098A File Offset: 0x0063EB8A
		// (set) Token: 0x06004108 RID: 16648 RVA: 0x00640992 File Offset: 0x0063EB92
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x06004109 RID: 16649 RVA: 0x0064099B File Offset: 0x0063EB9B
		public DropOneByOne(int itemId, DropOneByOne.Parameters parameters)
		{
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
			this.parameters = parameters;
			this.itemId = itemId;
		}

		// Token: 0x0600410A RID: 16650 RVA: 0x006409BC File Offset: 0x0063EBBC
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

		// Token: 0x0600410B RID: 16651 RVA: 0x00640AA4 File Offset: 0x0063ECA4
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			float personalDropRate = this.parameters.GetPersonalDropRate();
			float dropRate = personalDropRate * ratesInfo.parentDroprateChance;
			drops.Add(new DropRateInfo(this.itemId, this.parameters.MinimumItemDropsCount * (this.parameters.MinimumStackPerChunkBase + this.parameters.BonusMinDropsPerChunkPerPlayer), this.parameters.MaximumItemDropsCount * (this.parameters.MaximumStackPerChunkBase + this.parameters.BonusMaxDropsPerChunkPerPlayer), dropRate, ratesInfo.conditions));
			Chains.ReportDroprates(this.ChainedRules, personalDropRate, drops, ratesInfo);
		}

		// Token: 0x0600410C RID: 16652 RVA: 0x0012871C File Offset: 0x0012691C
		public bool CanDrop(DropAttemptInfo info)
		{
			return true;
		}

		// Token: 0x04006DB5 RID: 28085
		public int itemId;

		// Token: 0x04006DB6 RID: 28086
		public DropOneByOne.Parameters parameters;

		// Token: 0x020007CF RID: 1999
		public struct Parameters
		{
			// Token: 0x0600410D RID: 16653 RVA: 0x00640B32 File Offset: 0x0063ED32
			public float GetPersonalDropRate()
			{
				return (float)this.ChanceNumerator / (float)this.ChanceDenominator;
			}

			// Token: 0x04006DB8 RID: 28088
			public int ChanceNumerator;

			// Token: 0x04006DB9 RID: 28089
			public int ChanceDenominator;

			// Token: 0x04006DBA RID: 28090
			public int MinimumItemDropsCount;

			// Token: 0x04006DBB RID: 28091
			public int MaximumItemDropsCount;

			// Token: 0x04006DBC RID: 28092
			public int MinimumStackPerChunkBase;

			// Token: 0x04006DBD RID: 28093
			public int MaximumStackPerChunkBase;

			// Token: 0x04006DBE RID: 28094
			public int BonusMinDropsPerChunkPerPlayer;

			// Token: 0x04006DBF RID: 28095
			public int BonusMaxDropsPerChunkPerPlayer;
		}
	}
}
