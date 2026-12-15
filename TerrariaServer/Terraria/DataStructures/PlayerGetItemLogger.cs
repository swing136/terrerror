using System;
using System.Collections.Generic;

namespace Terraria.DataStructures
{
	// Token: 0x02000A9A RID: 2714
	public class PlayerGetItemLogger
	{
		// Token: 0x06004F75 RID: 20341 RVA: 0x006D4656 File Offset: 0x006D2856
		public void Clear()
		{
			this.Entries.Clear();
		}

		// Token: 0x06004F76 RID: 20342 RVA: 0x006D4664 File Offset: 0x006D2864
		public void Add(Item[] array, int slot, int itemSlotContext, int stack)
		{
			if (!this._enabled)
			{
				return;
			}
			this.Entries.Add(new PlayerGetItemLogger.GetItemLoggerEntry
			{
				TargetArray = array,
				TargetSlot = slot,
				TargetItemSlotContext = itemSlotContext,
				Stack = stack
			});
		}

		// Token: 0x06004F77 RID: 20343 RVA: 0x006D46AF File Offset: 0x006D28AF
		public void Start()
		{
			this.Clear();
			this._enabled = true;
		}

		// Token: 0x06004F78 RID: 20344 RVA: 0x006D46BE File Offset: 0x006D28BE
		public void Stop()
		{
			this._enabled = false;
		}

		// Token: 0x040076D6 RID: 30422
		public List<PlayerGetItemLogger.GetItemLoggerEntry> Entries = new List<PlayerGetItemLogger.GetItemLoggerEntry>();

		// Token: 0x040076D7 RID: 30423
		private bool _enabled;

		// Token: 0x02000A9B RID: 2715
		public struct GetItemLoggerEntry
		{
			// Token: 0x040076D8 RID: 30424
			public Item[] TargetArray;

			// Token: 0x040076D9 RID: 30425
			public int TargetSlot;

			// Token: 0x040076DA RID: 30426
			public int TargetItemSlotContext;

			// Token: 0x040076DB RID: 30427
			public int Stack;
		}
	}
}
