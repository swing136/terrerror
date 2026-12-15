using System;
using System.Collections.Generic;

namespace Terraria.DataStructures
{
	// Token: 0x02000A9B RID: 2715
	public class PlayerGetItemLogger
	{
		// Token: 0x06004F96 RID: 20374 RVA: 0x006D682E File Offset: 0x006D4A2E
		public void Clear()
		{
			this.Entries.Clear();
		}

		// Token: 0x06004F97 RID: 20375 RVA: 0x006D683C File Offset: 0x006D4A3C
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

		// Token: 0x06004F98 RID: 20376 RVA: 0x006D6887 File Offset: 0x006D4A87
		public void Start()
		{
			this.Clear();
			this._enabled = true;
		}

		// Token: 0x06004F99 RID: 20377 RVA: 0x006D6896 File Offset: 0x006D4A96
		public void Stop()
		{
			this._enabled = false;
		}

		// Token: 0x040076CE RID: 30414
		public List<PlayerGetItemLogger.GetItemLoggerEntry> Entries = new List<PlayerGetItemLogger.GetItemLoggerEntry>();

		// Token: 0x040076CF RID: 30415
		private bool _enabled;

		// Token: 0x02000A9C RID: 2716
		public struct GetItemLoggerEntry
		{
			// Token: 0x040076D0 RID: 30416
			public Item[] TargetArray;

			// Token: 0x040076D1 RID: 30417
			public int TargetSlot;

			// Token: 0x040076D2 RID: 30418
			public int TargetItemSlotContext;

			// Token: 0x040076D3 RID: 30419
			public int Stack;
		}
	}
}
