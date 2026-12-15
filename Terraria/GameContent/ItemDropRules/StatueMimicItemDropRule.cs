using System;
using System.Collections.Generic;
using Terraria.ID;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x02000667 RID: 1639
	public class StatueMimicItemDropRule : IItemDropRule
	{
		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x060035C4 RID: 13764 RVA: 0x005E2E72 File Offset: 0x005E1072
		// (set) Token: 0x060035C5 RID: 13765 RVA: 0x005E2E7A File Offset: 0x005E107A
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060035C6 RID: 13766 RVA: 0x005E2E83 File Offset: 0x005E1083
		public StatueMimicItemDropRule()
		{
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060035C7 RID: 13767 RVA: 0x005E2E96 File Offset: 0x005E1096
		public bool CanDrop(DropAttemptInfo info)
		{
			return info.npc.ai[1] > 0f && info.npc.ai[1] < (float)ItemID.Count;
		}

		// Token: 0x060035C8 RID: 13768 RVA: 0x005E2EC3 File Offset: 0x005E10C3
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			Chains.ReportDroprates(this.ChainedRules, 1f, drops, ratesInfo);
		}

		// Token: 0x060035C9 RID: 13769 RVA: 0x005E2ED8 File Offset: 0x005E10D8
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			int itemId = WorldGen.StatueStyleToItem((int)info.npc.ai[1]);
			CommonCode.DropItemFromNPC(info.npc, itemId, 1, false);
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.Success
			};
		}
	}
}
