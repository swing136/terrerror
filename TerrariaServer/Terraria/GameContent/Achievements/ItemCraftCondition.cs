using System;
using System.Collections.Generic;
using Terraria.Achievements;

namespace Terraria.GameContent.Achievements
{
	// Token: 0x020005A9 RID: 1449
	public class ItemCraftCondition : AchievementCondition
	{
		// Token: 0x06003310 RID: 13072 RVA: 0x005D2A2D File Offset: 0x005D0C2D
		private ItemCraftCondition(short itemId) : base("ITEM_PICKUP_" + itemId)
		{
			this._itemIds = new short[]
			{
				itemId
			};
			ItemCraftCondition.ListenForCraft(this);
		}

		// Token: 0x06003311 RID: 13073 RVA: 0x005D2A5B File Offset: 0x005D0C5B
		private ItemCraftCondition(short[] itemIds) : base("ITEM_PICKUP_" + itemIds[0])
		{
			this._itemIds = itemIds;
			ItemCraftCondition.ListenForCraft(this);
		}

		// Token: 0x06003312 RID: 13074 RVA: 0x005D2A84 File Offset: 0x005D0C84
		private static void ListenForCraft(ItemCraftCondition condition)
		{
			if (!ItemCraftCondition._isListenerHooked)
			{
				AchievementsHelper.OnItemCraft += ItemCraftCondition.ItemCraftListener;
				ItemCraftCondition._isListenerHooked = true;
			}
			for (int i = 0; i < condition._itemIds.Length; i++)
			{
				if (!ItemCraftCondition._listeners.ContainsKey(condition._itemIds[i]))
				{
					ItemCraftCondition._listeners[condition._itemIds[i]] = new List<ItemCraftCondition>();
				}
				ItemCraftCondition._listeners[condition._itemIds[i]].Add(condition);
			}
		}

		// Token: 0x06003313 RID: 13075 RVA: 0x005D2B08 File Offset: 0x005D0D08
		private static void ItemCraftListener(short itemId, int count)
		{
			if (ItemCraftCondition._listeners.ContainsKey(itemId))
			{
				foreach (ItemCraftCondition itemCraftCondition in ItemCraftCondition._listeners[itemId])
				{
					itemCraftCondition.Complete();
				}
			}
		}

		// Token: 0x06003314 RID: 13076 RVA: 0x005D2B6C File Offset: 0x005D0D6C
		public static AchievementCondition Create(params short[] items)
		{
			return new ItemCraftCondition(items);
		}

		// Token: 0x06003315 RID: 13077 RVA: 0x005D2B74 File Offset: 0x005D0D74
		public static AchievementCondition Create(short item)
		{
			return new ItemCraftCondition(item);
		}

		// Token: 0x06003316 RID: 13078 RVA: 0x005D2B7C File Offset: 0x005D0D7C
		public static AchievementCondition[] CreateMany(params short[] items)
		{
			AchievementCondition[] array = new AchievementCondition[items.Length];
			for (int i = 0; i < items.Length; i++)
			{
				array[i] = new ItemCraftCondition(items[i]);
			}
			return array;
		}

		// Token: 0x04006323 RID: 25379
		private const string Identifier = "ITEM_PICKUP";

		// Token: 0x04006324 RID: 25380
		private static Dictionary<short, List<ItemCraftCondition>> _listeners = new Dictionary<short, List<ItemCraftCondition>>();

		// Token: 0x04006325 RID: 25381
		private static bool _isListenerHooked;

		// Token: 0x04006326 RID: 25382
		private short[] _itemIds;
	}
}
