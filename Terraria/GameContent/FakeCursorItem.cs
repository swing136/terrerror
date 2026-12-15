using System;

namespace Terraria.GameContent
{
	// Token: 0x020004F4 RID: 1268
	public static class FakeCursorItem
	{
		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06002EE2 RID: 12002 RVA: 0x005B2AD4 File Offset: 0x005B0CD4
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

		// Token: 0x06002EE3 RID: 12003 RVA: 0x005B2B60 File Offset: 0x005B0D60
		public static void Reset()
		{
			FakeCursorItem._type = 0;
			FakeCursorItem._stack = 0;
		}

		// Token: 0x06002EE4 RID: 12004 RVA: 0x005B2B6E File Offset: 0x005B0D6E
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

		// Token: 0x06002EE5 RID: 12005 RVA: 0x005B2B9C File Offset: 0x005B0D9C
		public static void Add(Item item)
		{
			FakeCursorItem.Add(item.type, item.stack, (int)item.prefix);
		}

		// Token: 0x06002EE6 RID: 12006 RVA: 0x005B2BB5 File Offset: 0x005B0DB5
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

		// Token: 0x04005FB1 RID: 24497
		private static int _type;

		// Token: 0x04005FB2 RID: 24498
		private static int _stack;

		// Token: 0x04005FB3 RID: 24499
		private static int _prefix;

		// Token: 0x04005FB4 RID: 24500
		private static Item _item = new Item();
	}
}
