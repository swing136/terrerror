using System;
using System.Collections.Generic;
using Terraria.Achievements;

namespace Terraria.GameContent.Achievements
{
	// Token: 0x020005B6 RID: 1462
	public class ItemCraftCondition : AchievementCondition
	{
		// Token: 0x06003319 RID: 13081 RVA: 0x005D4731 File Offset: 0x005D2931
		private ItemCraftCondition(short itemId) : base("ITEM_PICKUP_" + itemId)
		{
			this._itemIds = new short[]
			{
				itemId
			};
			ItemCraftCondition.ListenForCraft(this);
		}

		// Token: 0x0600331A RID: 13082 RVA: 0x005D475F File Offset: 0x005D295F
		private ItemCraftCondition(short[] itemIds) : base("ITEM_PICKUP_" + itemIds[0])
		{
			this._itemIds = itemIds;
			ItemCraftCondition.ListenForCraft(this);
		}

		// Token: 0x0600331B RID: 13083 RVA: 0x005D4788 File Offset: 0x005D2988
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

		// Token: 0x0600331C RID: 13084 RVA: 0x005D480C File Offset: 0x005D2A0C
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

		// Token: 0x0600331D RID: 13085 RVA: 0x005D4870 File Offset: 0x005D2A70
		public static AchievementCondition Create(params short[] items)
		{
			return new ItemCraftCondition(items);
		}

		// Token: 0x0600331E RID: 13086 RVA: 0x005D4878 File Offset: 0x005D2A78
		public static AchievementCondition Create(short item)
		{
			return new ItemCraftCondition(item);
		}

		// Token: 0x0600331F RID: 13087 RVA: 0x005D4880 File Offset: 0x005D2A80
		public static AchievementCondition[] CreateMany(params short[] items)
		{
			AchievementCondition[] array = new AchievementCondition[items.Length];
			for (int i = 0; i < items.Length; i++)
			{
				array[i] = new ItemCraftCondition(items[i]);
			}
			return array;
		}

		// Token: 0x0400638A RID: 25482
		private const string Identifier = "ITEM_PICKUP";

		// Token: 0x0400638B RID: 25483
		private static Dictionary<short, List<ItemCraftCondition>> _listeners = new Dictionary<short, List<ItemCraftCondition>>();

		// Token: 0x0400638C RID: 25484
		private static bool _isListenerHooked;

		// Token: 0x0400638D RID: 25485
		private short[] _itemIds;
	}
}
