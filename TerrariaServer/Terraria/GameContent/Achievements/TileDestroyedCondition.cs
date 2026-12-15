using System;
using System.Collections.Generic;
using Terraria.Achievements;

namespace Terraria.GameContent.Achievements
{
	// Token: 0x020005AD RID: 1453
	public class TileDestroyedCondition : AchievementCondition
	{
		// Token: 0x06003330 RID: 13104 RVA: 0x005D3074 File Offset: 0x005D1274
		private TileDestroyedCondition(ushort[] tileIds) : base("TILE_DESTROYED_" + tileIds[0])
		{
			this._tileIds = tileIds;
			TileDestroyedCondition.ListenForDestruction(this);
		}

		// Token: 0x06003331 RID: 13105 RVA: 0x005D309C File Offset: 0x005D129C
		private static void ListenForDestruction(TileDestroyedCondition condition)
		{
			if (!TileDestroyedCondition._isListenerHooked)
			{
				AchievementsHelper.OnTileDestroyed += TileDestroyedCondition.TileDestroyedListener;
				TileDestroyedCondition._isListenerHooked = true;
			}
			for (int i = 0; i < condition._tileIds.Length; i++)
			{
				if (!TileDestroyedCondition._listeners.ContainsKey(condition._tileIds[i]))
				{
					TileDestroyedCondition._listeners[condition._tileIds[i]] = new List<TileDestroyedCondition>();
				}
				TileDestroyedCondition._listeners[condition._tileIds[i]].Add(condition);
			}
		}

		// Token: 0x06003332 RID: 13106 RVA: 0x005D3120 File Offset: 0x005D1320
		private static void TileDestroyedListener(Player player, ushort tileId)
		{
			if (player.whoAmI != Main.myPlayer)
			{
				return;
			}
			if (TileDestroyedCondition._listeners.ContainsKey(tileId))
			{
				foreach (TileDestroyedCondition tileDestroyedCondition in TileDestroyedCondition._listeners[tileId])
				{
					tileDestroyedCondition.Complete();
				}
			}
		}

		// Token: 0x06003333 RID: 13107 RVA: 0x005D3190 File Offset: 0x005D1390
		public static AchievementCondition Create(params ushort[] tileIds)
		{
			return new TileDestroyedCondition(tileIds);
		}

		// Token: 0x04006333 RID: 25395
		private const string Identifier = "TILE_DESTROYED";

		// Token: 0x04006334 RID: 25396
		private static Dictionary<ushort, List<TileDestroyedCondition>> _listeners = new Dictionary<ushort, List<TileDestroyedCondition>>();

		// Token: 0x04006335 RID: 25397
		private static bool _isListenerHooked;

		// Token: 0x04006336 RID: 25398
		private ushort[] _tileIds;
	}
}
