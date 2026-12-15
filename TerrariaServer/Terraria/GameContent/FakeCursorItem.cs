using System;

namespace Terraria.GameContent
{
	// Token: 0x020004EC RID: 1260
	public static class FakeCursorItem
	{
		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06002EE6 RID: 12006 RVA: 0x005B1B7C File Offset: 0x005AFD7C
		public static Item Item
		{
			get
			{
				int num = Main.mouseItem.IsAir ? 0 : Main.mouseItem.stack;
				if (FakeCursorItem._type != FakeCursorItem._item.type)
				{
					FakeCursorItem._item.SetDefaults(FakeCursorItem._type, null);
				}
				else
				{
					FakeCursorItem._item.Refresh(true);
				}
				if (FakeCursorItem._prefix != (int)FakeCursorItem._item.prefix)
				{
					FakeCursorItem._item.Prefix(FakeCursorItem._prefix);
				}
				FakeCursorItem._item.stack = FakeCursorItem._stack + num;
				return FakeCursorItem._item;
			}
		}

		// Token: 0x06002EE7 RID: 12007 RVA: 0x005B1C08 File Offset: 0x005AFE08
		public static void Reset()
		{
			FakeCursorItem._type = 0;
			FakeCursorItem._stack = 0;
		}

		// Token: 0x06002EE8 RID: 12008 RVA: 0x005B1C16 File Offset: 0x005AFE16
		public static void Add(int itemType, int itemStack, int itemPrefix = 0)
		{
			if (itemStack == 0)
			{
				return;
			}
			if (FakeCursorItem._type == itemType)
			{
				FakeCursorItem._stack += itemStack;
			}
			else
			{
				FakeCursorItem._stack = itemStack;
			}
			FakeCursorItem._type = itemType;
			FakeCursorItem._prefix = itemPrefix;
		}

		// Token: 0x06002EE9 RID: 12009 RVA: 0x005B1C44 File Offset: 0x005AFE44
		public static void Add(Item item)
		{
			FakeCursorItem.Add(item.type, item.stack, (int)item.prefix);
		}

		// Token: 0x06002EEA RID: 12010 RVA: 0x005B1C5D File Offset: 0x005AFE5D
		public static void Remove(int itemType, int itemStack)
		{
			if (itemStack == 0)
			{
				return;
			}
			if (FakeCursorItem._type != itemType)
			{
				return;
			}
			FakeCursorItem._stack -= itemStack;
			if (FakeCursorItem._stack <= 0)
			{
				FakeCursorItem._type = 0;
			}
		}

		// Token: 0x04005F4D RID: 24397
		private static int _type;

		// Token: 0x04005F4E RID: 24398
		private static int _stack;

		// Token: 0x04005F4F RID: 24399
		private static int _prefix;

		// Token: 0x04005F50 RID: 24400
		private static Item _item = new Item();
	}
}
