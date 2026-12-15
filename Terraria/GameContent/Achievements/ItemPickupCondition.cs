using System;
using System.Collections.Generic;
using Terraria.Achievements;

namespace Terraria.GameContent.Achievements
{
	// Token: 0x020005B7 RID: 1463
	public class ItemPickupCondition : AchievementCondition
	{
		// Token: 0x06003321 RID: 13089 RVA: 0x005D48BC File Offset: 0x005D2ABC
		private ItemPickupCondition(short itemId) : base("ITEM_PICKUP_" + itemId)
		{
			this._itemIds = new short[]
			{
				itemId
			};
			ItemPickupCondition.ListenForPickup(this);
		}

		// Token: 0x06003322 RID: 13090 RVA: 0x005D48EA File Offset: 0x005D2AEA
		private ItemPickupCondition(short[] itemIds) : base("ITEM_PICKUP_" + itemIds[0])
		{
			this._itemIds = itemIds;
			ItemPickupCondition.ListenForPickup(this);
		}

		// Token: 0x06003323 RID: 13091 RVA: 0x005D4914 File Offset: 0x005D2B14
		private static void ListenForPickup(ItemPickupCondition condition)
		{
			if (!ItemPickupCondition._isListenerHooked)
			{
				AchievementsHelper.OnItemPickup += ItemPickupCondition.ItemPickupListener;
				ItemPickupCondition._isListenerHooked = true;
			}
			for (int i = 0; i < condition._itemIds.Length; i++)
			{
				if (!ItemPickupCondition._listeners.ContainsKey(condition._itemIds[i]))
				{
					ItemPickupCondition._listeners[condition._itemIds[i]] = new List<ItemPickupCondition>();
				}
				ItemPickupCondition._listeners[condition._itemIds[i]].Add(condition);
			}
		}

		// Token: 0x06003324 RID: 13092 RVA: 0x005D4998 File Offset: 0x005D2B98
		private static void ItemPickupListener(Player player, short itemId, int count)
		{
			if (player.whoAmI != Main.myPlayer)
			{
				return;
			}
			if (ItemPickupCondition._listeners.ContainsKey(itemId))
			{
				foreach (ItemPickupCondition itemPickupCondition in ItemPickupCondition._listeners[itemId])
				{
					itemPickupCondition.Complete();
				}
			}
		}

		// Token: 0x06003325 RID: 13093 RVA: 0x005D4A08 File Offset: 0x005D2C08
		public static AchievementCondition Create(params short[] items)
		{
			return new ItemPickupCondition(items);
		}

		// Token: 0x06003326 RID: 13094 RVA: 0x005D4A10 File Offset: 0x005D2C10
		public static AchievementCondition Create(short item)
		{
			return new ItemPickupCondition(item);
		}

		// Token: 0x06003327 RID: 13095 RVA: 0x005D4A18 File Offset: 0x005D2C18
		public static AchievementCondition[] CreateMany(params short[] items)
		{
			AchievementCondition[] array = new AchievementCondition[items.Length];
			for (int i = 0; i < items.Length; i++)
			{
				array[i] = new ItemPickupCondition(items[i]);
			}
			return array;
		}

		// Token: 0x0400638E RID: 25486
		private const string Identifier = "ITEM_PICKUP";

		// Token: 0x0400638F RID: 25487
		private static Dictionary<short, List<ItemPickupCondition>> _listeners = new Dictionary<short, List<ItemPickupCondition>>();

		// Token: 0x04006390 RID: 25488
		private static bool _isListenerHooked;

		// Token: 0x04006391 RID: 25489
		private short[] _itemIds;
	}
}
