using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x02000665 RID: 1637
	public class DropBasedOnMasterAndExpertMode : IItemDropRule, INestedItemDropRule
	{
		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x060035B7 RID: 13751 RVA: 0x005E2B37 File Offset: 0x005E0D37
		// (set) Token: 0x060035B8 RID: 13752 RVA: 0x005E2B3F File Offset: 0x005E0D3F
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060035B9 RID: 13753 RVA: 0x005E2B48 File Offset: 0x005E0D48
		public DropBasedOnMasterAndExpertMode(IItemDropRule ruleForDefault, IItemDropRule ruleForExpertMode, IItemDropRule ruleForMasterMode)
		{
			this.ruleForDefault = ruleForDefault;
			this.ruleForExpertmode = ruleForExpertMode;
			this.ruleForMasterMode = ruleForMasterMode;
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060035BA RID: 13754 RVA: 0x005E2B70 File Offset: 0x005E0D70
		public bool CanDrop(DropAttemptInfo info)
		{
			if (info.IsMasterMode)
			{
				return this.ruleForMasterMode.CanDrop(info);
			}
			if (info.IsExpertMode)
			{
				return this.ruleForExpertmode.CanDrop(info);
			}
			return this.ruleForDefault.CanDrop(info);
		}

		// Token: 0x060035BB RID: 13755 RVA: 0x005E2BA8 File Offset: 0x005E0DA8
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.DidNotRunCode
			};
		}

		// Token: 0x060035BC RID: 13756 RVA: 0x005E2BC6 File Offset: 0x005E0DC6
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info, ItemDropRuleResolveAction resolveAction)
		{
			if (info.IsMasterMode)
			{
				return resolveAction(this.ruleForMasterMode, info);
			}
			if (info.IsExpertMode)
			{
				return resolveAction(this.ruleForExpertmode, info);
			}
			return resolveAction(this.ruleForDefault, info);
		}

		// Token: 0x060035BD RID: 13757 RVA: 0x005E2C04 File Offset: 0x005E0E04
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			DropRateInfoChainFeed ratesInfo2 = ratesInfo.With(1f);
			ratesInfo2.AddCondition(new Conditions.IsMasterMode());
			this.ruleForMasterMode.ReportDroprates(drops, ratesInfo2);
			DropRateInfoChainFeed ratesInfo3 = ratesInfo.With(1f);
			ratesInfo3.AddCondition(new Conditions.NotMasterMode());
			ratesInfo3.AddCondition(new Conditions.IsExpert());
			this.ruleForExpertmode.ReportDroprates(drops, ratesInfo3);
			DropRateInfoChainFeed ratesInfo4 = ratesInfo.With(1f);
			ratesInfo4.AddCondition(new Conditions.NotMasterMode());
			ratesInfo4.AddCondition(new Conditions.NotExpert());
			this.ruleForDefault.ReportDroprates(drops, ratesInfo4);
			Chains.ReportDroprates(this.ChainedRules, 1f, drops, ratesInfo);
		}

		// Token: 0x04006562 RID: 25954
		public IItemDropRule ruleForDefault;

		// Token: 0x04006563 RID: 25955
		public IItemDropRule ruleForExpertmode;

		// Token: 0x04006564 RID: 25956
		public IItemDropRule ruleForMasterMode;
	}
}
