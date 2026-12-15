using System;
using System.Collections.Generic;
using Terraria.ID;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007CA RID: 1994
	public class StatueMimicItemDropRule : IItemDropRule
	{
		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x060040F1 RID: 16625 RVA: 0x00640536 File Offset: 0x0063E736
		// (set) Token: 0x060040F2 RID: 16626 RVA: 0x0064053E File Offset: 0x0063E73E
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060040F3 RID: 16627 RVA: 0x00640547 File Offset: 0x0063E747
		public StatueMimicItemDropRule()
		{
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060040F4 RID: 16628 RVA: 0x0064055A File Offset: 0x0063E75A
		public bool CanDrop(DropAttemptInfo info)
		{
			return info.npc.ai[1] > 0f && info.npc.ai[1] < (float)ItemID.Count;
		}

		// Token: 0x060040F5 RID: 16629 RVA: 0x00640587 File Offset: 0x0063E787
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			Chains.ReportDroprates(this.ChainedRules, 1f, drops, ratesInfo);
		}

		// Token: 0x060040F6 RID: 16630 RVA: 0x0064059C File Offset: 0x0063E79C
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
