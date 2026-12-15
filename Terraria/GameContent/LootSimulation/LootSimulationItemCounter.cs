using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.ID;

namespace Terraria.GameContent.LootSimulation
{
	// Token: 0x02000644 RID: 1604
	public class LootSimulationItemCounter
	{
		// Token: 0x06003525 RID: 13605 RVA: 0x005E15FC File Offset: 0x005DF7FC
		public void AddItem(int itemId, int amount, bool expert)
		{
			if (expert)
			{
				this._itemCountsObtainedExpert[itemId] += (long)amount;
				return;
			}
			this._itemCountsObtained[itemId] += (long)amount;
		}

		// Token: 0x06003526 RID: 13606 RVA: 0x005E1628 File Offset: 0x005DF828
		public void Exclude(params int[] itemIds)
		{
			foreach (int num in itemIds)
			{
				this._itemCountsObtained[num] = 0L;
				this._itemCountsObtainedExpert[num] = 0L;
			}
		}

		// Token: 0x06003527 RID: 13607 RVA: 0x005E165D File Offset: 0x005DF85D
		public void IncreaseTimesAttempted(int amount, bool expert)
		{
			if (expert)
			{
				this._totalTimesAttemptedExpert += (long)amount;
				return;
			}
			this._totalTimesAttempted += (long)amount;
		}

		// Token: 0x06003528 RID: 13608 RVA: 0x005E1684 File Offset: 0x005DF884
		public string PrintCollectedItems(bool expert)
		{
			long[] collectionToUse = this._itemCountsObtained;
			long totalDropsAttempted = this._totalTimesAttempted;
			if (expert)
			{
				collectionToUse = this._itemCountsObtainedExpert;
				this._totalTimesAttempted = this._totalTimesAttemptedExpert;
			}
			IEnumerable<string> values = from entry in collectionToUse.Select((long count, int itemId) => new
			{
				itemId,
				count
			})
			where entry.count > 0L
			select entry.itemId into itemId
			select string.Format("new ItemDropInfo(ItemID.{0}, {1}, {2})", ItemID.Search.GetName(itemId), collectionToUse[itemId], totalDropsAttempted);
			return string.Join(",\n", values);
		}

		// Token: 0x0400651B RID: 25883
		private long[] _itemCountsObtained = new long[(int)ItemID.Count];

		// Token: 0x0400651C RID: 25884
		private long[] _itemCountsObtainedExpert = new long[(int)ItemID.Count];

		// Token: 0x0400651D RID: 25885
		private long _totalTimesAttempted;

		// Token: 0x0400651E RID: 25886
		private long _totalTimesAttemptedExpert;
	}
}
