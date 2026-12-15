using System;
using System.Collections.Generic;
using Terraria.Achievements;

namespace Terraria.GameContent.Achievements
{
	// Token: 0x020005AA RID: 1450
	public class ItemPickupCondition : AchievementCondition
	{
		// Token: 0x06003318 RID: 13080 RVA: 0x005D2BB8 File Offset: 0x005D0DB8
		private ItemPickupCondition(short itemId) : base("ITEM_PICKUP_" + itemId)
		{
			this._itemIds = new short[]
			{
				itemId
			};
			ItemPickupCondition.ListenForPickup(this);
		}

		// Token: 0x06003319 RID: 13081 RVA: 0x005D2BE6 File Offset: 0x005D0DE6
		private ItemPickupCondition(short[] itemIds) : base("ITEM_PICKUP_" + itemIds[0])
		{
			this._itemIds = itemIds;
			ItemPickupCondition.ListenForPickup(this);
		}

		// Token: 0x0600331A RID: 13082 RVA: 0x005D2C10 File Offset: 0x005D0E10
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

		// Token: 0x0600331B RID: 13083 RVA: 0x005D2C94 File Offset: 0x005D0E94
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

		// Token: 0x0600331C RID: 13084 RVA: 0x005D2D04 File Offset: 0x005D0F04
		public static AchievementCondition Create(params short[] items)
		{
			return new ItemPickupCondition(items);
		}

		// Token: 0x0600331D RID: 13085 RVA: 0x005D2D0C File Offset: 0x005D0F0C
		public static AchievementCondition Create(short item)
		{
			return new ItemPickupCondition(item);
		}

		// Token: 0x0600331E RID: 13086 RVA: 0x005D2D14 File Offset: 0x005D0F14
		public static AchievementCondition[] CreateMany(params short[] items)
		{
			AchievementCondition[] array = new AchievementCondition[items.Length];
			for (int i = 0; i < items.Length; i++)
			{
				array[i] = new ItemPickupCondition(items[i]);
			}
			return array;
		}

		// Token: 0x04006327 RID: 25383
		private const string Identifier = "ITEM_PICKUP";

		// Token: 0x04006328 RID: 25384
		private static Dictionary<short, List<ItemPickupCondition>> _listeners = new Dictionary<short, List<ItemPickupCondition>>();

		// Token: 0x04006329 RID: 25385
		private static bool _isListenerHooked;

		// Token: 0x0400632A RID: 25386
		private short[] _itemIds;
	}
}
