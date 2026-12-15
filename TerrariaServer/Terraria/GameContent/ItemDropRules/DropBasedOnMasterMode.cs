using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007C7 RID: 1991
	public class DropBasedOnMasterMode : IItemDropRule, INestedItemDropRule
	{
		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x060040DD RID: 16605 RVA: 0x006400F7 File Offset: 0x0063E2F7
		// (set) Token: 0x060040DE RID: 16606 RVA: 0x006400FF File Offset: 0x0063E2FF
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060040DF RID: 16607 RVA: 0x00640108 File Offset: 0x0063E308
		public DropBasedOnMasterMode(IItemDropRule ruleForDefault, IItemDropRule ruleForMasterMode)
		{
			this.ruleForDefault = ruleForDefault;
			this.ruleForMasterMode = ruleForMasterMode;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060040E0 RID: 16608 RVA: 0x00640129 File Offset: 0x0063E329
		public bool CanDrop(DropAttemptInfo info)
		{
			if (info.IsMasterMode)
			{
				return this.ruleForMasterMode.CanDrop(info);
			}
			return this.ruleForDefault.CanDrop(info);
		}

		// Token: 0x060040E1 RID: 16609 RVA: 0x0064014C File Offset: 0x0063E34C
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.DidNotRunCode
			};
		}

		// Token: 0x060040E2 RID: 16610 RVA: 0x0064016A File Offset: 0x0063E36A
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info, ItemDropRuleResolveAction resolveAction)
		{
			if (info.IsMasterMode)
			{
				return resolveAction(this.ruleForMasterMode, info);
			}
			return resolveAction(this.ruleForDefault, info);
		}

		// Token: 0x060040E3 RID: 16611 RVA: 0x00640190 File Offset: 0x0063E390
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			DropRateInfoChainFeed ratesInfo2 = ratesInfo.With(1f);
			ratesInfo2.AddCondition(new Conditions.IsMasterMode());
			this.ruleForMasterMode.ReportDroprates(drops, ratesInfo2);
			DropRateInfoChainFeed ratesInfo3 = ratesInfo.With(1f);
			ratesInfo3.AddCondition(new Conditions.NotMasterMode());
			this.ruleForDefault.ReportDroprates(drops, ratesInfo3);
			Chains.ReportDroprates(this.ChainedRules, 1f, drops, ratesInfo);
		}

		// Token: 0x04006DA7 RID: 28071
		public IItemDropRule ruleForDefault;

		// Token: 0x04006DA8 RID: 28072
		public IItemDropRule ruleForMasterMode;
	}
}
