using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007D3 RID: 2003
	public class OneFromRulesRule : IItemDropRule, INestedItemDropRule
	{
		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06004120 RID: 16672 RVA: 0x00640EF2 File Offset: 0x0063F0F2
		// (set) Token: 0x06004121 RID: 16673 RVA: 0x00640EFA File Offset: 0x0063F0FA
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x06004122 RID: 16674 RVA: 0x00640F03 File Offset: 0x0063F103
		public OneFromRulesRule(int chanceDenominator, params IItemDropRule[] options)
		{
			this.chanceDenominator = chanceDenominator;
			this.options = options;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x06004123 RID: 16675 RVA: 0x0012871C File Offset: 0x0012691C
		public bool CanDrop(DropAttemptInfo info)
		{
			return true;
		}

		// Token: 0x06004124 RID: 16676 RVA: 0x00640F24 File Offset: 0x0063F124
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.DidNotRunCode
			};
		}

		// Token: 0x06004125 RID: 16677 RVA: 0x00640F44 File Offset: 0x0063F144
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info, ItemDropRuleResolveAction resolveAction)
		{
			if (info.rng.Next(this.chanceDenominator) == 0)
			{
				int num = info.rng.Next(this.options.Length);
				resolveAction(this.options[num], info);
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

		// Token: 0x06004126 RID: 16678 RVA: 0x00640FB0 File Offset: 0x0063F1B0
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			float num = 1f / (float)this.chanceDenominator;
			float multiplier = 1f / (float)this.options.Length * num;
			for (int i = 0; i < this.options.Length; i++)
			{
				this.options[i].ReportDroprates(drops, ratesInfo.With(multiplier));
			}
			Chains.ReportDroprates(this.ChainedRules, num, drops, ratesInfo);
		}

		// Token: 0x04006DCC RID: 28108
		public IItemDropRule[] options;

		// Token: 0x04006DCD RID: 28109
		public int chanceDenominator;
	}
}
