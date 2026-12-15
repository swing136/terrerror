using System;
using System.Collections.Generic;

namespace Terraria.GameContent
{
	// Token: 0x0200059B RID: 1435
	public class ItemShopSellbackHelper
	{
		// Token: 0x0600326A RID: 12906 RVA: 0x005CEBC0 File Offset: 0x005CCDC0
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

		// Token: 0x0600326B RID: 12907 RVA: 0x005CEC24 File Offset: 0x005CCE24
		public void Clear()
		{
			this._memos.Clear();
		}

		// Token: 0x0600326C RID: 12908 RVA: 0x005CEC34 File Offset: 0x005CCE34
		public int GetAmount(Item item)
		{
			ItemShopSellbackHelper.ItemMemo itemMemo = this._memos.Find((ItemShopSellbackHelper.ItemMemo x) => x.Matches(item));
			if (itemMemo != null)
			{
				return itemMemo.stack;
			}
			return 0;
		}

		// Token: 0x0600326D RID: 12909 RVA: 0x005CEC74 File Offset: 0x005CCE74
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

		// Token: 0x040061F3 RID: 25075
		private List<ItemShopSellbackHelper.ItemMemo> _memos = new List<ItemShopSellbackHelper.ItemMemo>();

		// Token: 0x0200059C RID: 1436
		private class ItemMemo
		{
			// Token: 0x0600326F RID: 12911 RVA: 0x005CECFD File Offset: 0x005CCEFD
			public ItemMemo(Item item)
			{
				this.type = item.type;
				this.prefix = (int)item.prefix;
				this.stack = item.stack;
			}

			// Token: 0x06003270 RID: 12912 RVA: 0x005CED29 File Offset: 0x005CCF29
			public bool Matches(Item item)
			{
				return item.IsConsideredSameItemAsType(this.type) && (int)item.prefix == this.prefix;
			}

			// Token: 0x040061F4 RID: 25076
			public readonly int type;

			// Token: 0x040061F5 RID: 25077
			public readonly int prefix;

			// Token: 0x040061F6 RID: 25078
			public int stack;
		}
	}
}
