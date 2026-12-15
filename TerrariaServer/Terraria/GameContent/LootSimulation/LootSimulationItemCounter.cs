using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.ID;

namespace Terraria.GameContent.LootSimulation
{
	// Token: 0x0200078E RID: 1934
	public class LootSimulationItemCounter
	{
		// Token: 0x06003F9B RID: 16283 RVA: 0x00635A84 File Offset: 0x00633C84
		public void AddItem(int itemId, int amount, bool expert)
		{
			if (expert)
			{
				this._itemCountsObtainedExpert[itemId] += (long)amount;
				return;
			}
			this._itemCountsObtained[itemId] += (long)amount;
		}

		// Token: 0x06003F9C RID: 16284 RVA: 0x00635AB0 File Offset: 0x00633CB0
		public void Exclude(params int[] itemIds)
		{
			foreach (int num in itemIds)
			{
				this._itemCountsObtained[num] = 0L;
				this._itemCountsObtainedExpert[num] = 0L;
			}
		}

		// Token: 0x06003F9D RID: 16285 RVA: 0x00635AE5 File Offset: 0x00633CE5
		public void IncreaseTimesAttempted(int amount, bool expert)
		{
			if (expert)
			{
				this._totalTimesAttemptedExpert += (long)amount;
				return;
			}
			this._totalTimesAttempted += (long)amount;
		}

		// Token: 0x06003F9E RID: 16286 RVA: 0x00635B0C File Offset: 0x00633D0C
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

		// Token: 0x04006D01 RID: 27905
		private long[] _itemCountsObtained = new long[(int)ItemID.Count];

		// Token: 0x04006D02 RID: 27906
		private long[] _itemCountsObtainedExpert = new long[(int)ItemID.Count];

		// Token: 0x04006D03 RID: 27907
		private long _totalTimesAttempted;

		// Token: 0x04006D04 RID: 27908
		private long _totalTimesAttemptedExpert;
	}
}
