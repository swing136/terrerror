using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x02000670 RID: 1648
	public class OneFromRulesRule : IItemDropRule, INestedItemDropRule
	{
		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x060035F3 RID: 13811 RVA: 0x005E382E File Offset: 0x005E1A2E
		// (set) Token: 0x060035F4 RID: 13812 RVA: 0x005E3836 File Offset: 0x005E1A36
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060035F5 RID: 13813 RVA: 0x005E383F File Offset: 0x005E1A3F
		public OneFromRulesRule(int chanceDenominator, params IItemDropRule[] options)
		{
			this.chanceDenominator = chanceDenominator;
			this.options = options;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060035F6 RID: 13814 RVA: 0x0003AE5D File Offset: 0x0003905D
		public bool CanDrop(DropAttemptInfo info)
		{
			return true;
		}

		// Token: 0x060035F7 RID: 13815 RVA: 0x005E3860 File Offset: 0x005E1A60
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.DidNotRunCode
			};
		}

		// Token: 0x060035F8 RID: 13816 RVA: 0x005E3880 File Offset: 0x005E1A80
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

		// Token: 0x060035F9 RID: 13817 RVA: 0x005E38EC File Offset: 0x005E1AEC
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

		// Token: 0x04006584 RID: 25988
		public IItemDropRule[] options;

		// Token: 0x04006585 RID: 25989
		public int chanceDenominator;
	}
}
