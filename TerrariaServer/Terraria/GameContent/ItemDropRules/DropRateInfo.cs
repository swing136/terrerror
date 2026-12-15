using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007B3 RID: 1971
	public struct DropRateInfo
	{
		// Token: 0x0600409F RID: 16543 RVA: 0x0063F540 File Offset: 0x0063D740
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

		// Token: 0x060040A0 RID: 16544 RVA: 0x0063F58C File Offset: 0x0063D78C
		public void AddCondition(IItemDropRuleCondition condition)
		{
			if (this.conditions == null)
			{
				this.conditions = new List<IItemDropRuleCondition>();
			}
			this.conditions.Add(condition);
		}

		// Token: 0x04006D88 RID: 28040
		public int itemId;

		// Token: 0x04006D89 RID: 28041
		public int stackMin;

		// Token: 0x04006D8A RID: 28042
		public int stackMax;

		// Token: 0x04006D8B RID: 28043
		public float dropRate;

		// Token: 0x04006D8C RID: 28044
		public List<IItemDropRuleCondition> conditions;
	}
}
