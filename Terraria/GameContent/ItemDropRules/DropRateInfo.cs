using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x02000650 RID: 1616
	public struct DropRateInfo
	{
		// Token: 0x06003572 RID: 13682 RVA: 0x005E1E7C File Offset: 0x005E007C
		public DropRateInfo(int itemId, int stackMin, int stackMax, float dropRate, List<IItemDropRuleCondition> conditions = null)
		{
			this.itemId = itemId;
			this.stackMin = stackMin;
			this.stackMax = stackMax;
			this.dropRate = dropRate;
			this.conditions = null;
			if (conditions != null && conditions.Count > 0)
			{
				this.conditions = new List<IItemDropRuleCondition>(conditions);
			}
		}

		// Token: 0x06003573 RID: 13683 RVA: 0x005E1EC8 File Offset: 0x005E00C8
		public void AddCondition(IItemDropRuleCondition condition)
		{
			if (this.conditions == null)
			{
				this.conditions = new List<IItemDropRuleCondition>();
			}
			this.conditions.Add(condition);
		}

		// Token: 0x04006540 RID: 25920
		public int itemId;

		// Token: 0x04006541 RID: 25921
		public int stackMin;

		// Token: 0x04006542 RID: 25922
		public int stackMax;

		// Token: 0x04006543 RID: 25923
		public float dropRate;

		// Token: 0x04006544 RID: 25924
		public List<IItemDropRuleCondition> conditions;
	}
}
