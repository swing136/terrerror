using System;
using System.Collections.Generic;

namespace Terraria.GameContent
{
	// Token: 0x02000588 RID: 1416
	public class ItemShopSellbackHelper
	{
		// Token: 0x06003238 RID: 12856 RVA: 0x005CC8DC File Offset: 0x005CAADC
		public void Add(Item item)
		{
			ItemShopSellbackHelper.ItemMemo itemMemo = this._memos.Find((ItemShopSellbackHelper.ItemMemo x) => x.Matches(item));
			if (itemMemo != null)
			{
				itemMemo.stack += item.stack;
				return;
			}
			this._memos.Add(new ItemShopSellbackHelper.ItemMemo(item));
		}

		// Token: 0x06003239 RID: 12857 RVA: 0x005CC940 File Offset: 0x005CAB40
		public void Clear()
		{
			this._memos.Clear();
		}

		// Token: 0x0600323A RID: 12858 RVA: 0x005CC950 File Offset: 0x005CAB50
		public int GetAmount(Item item)
		{
			ItemShopSellbackHelper.ItemMemo itemMemo = this._memos.Find((ItemShopSellbackHelper.ItemMemo x) => x.Matches(item));
			if (itemMemo != null)
			{
				return itemMemo.stack;
			}
			return 0;
		}

		// Token: 0x0600323B RID: 12859 RVA: 0x005CC990 File Offset: 0x005CAB90
		public int Remove(Item item)
		{
			ItemShopSellbackHelper.ItemMemo itemMemo = this._memos.Find((ItemShopSellbackHelper.ItemMemo x) => x.Matches(item));
			if (itemMemo == null)
			{
				return 0;
			}
			int stack = itemMemo.stack;
			itemMemo.stack -= item.stack;
			if (itemMemo.stack <= 0)
			{
				this._memos.Remove(itemMemo);
				return stack;
			}
			return stack - itemMemo.stack;
		}

		// Token: 0x04006180 RID: 24960
		private List<ItemShopSellbackHelper.ItemMemo> _memos = new List<ItemShopSellbackHelper.ItemMemo>();

		// Token: 0x02000589 RID: 1417
		private class ItemMemo
		{
			// Token: 0x0600323D RID: 12861 RVA: 0x005CCA19 File Offset: 0x005CAC19
			public ItemMemo(Item item)
			{
				this.type = item.type;
				this.prefix = (int)item.prefix;
				this.stack = item.stack;
			}

			// Token: 0x0600323E RID: 12862 RVA: 0x005CCA45 File Offset: 0x005CAC45
			public bool Matches(Item item)
			{
				return item.IsConsideredSameItemAsType(this.type) && (int)item.prefix == this.prefix;
			}

			// Token: 0x04006181 RID: 24961
			public readonly int type;

			// Token: 0x04006182 RID: 24962
			public readonly int prefix;

			// Token: 0x04006183 RID: 24963
			public int stack;
		}
	}
}
