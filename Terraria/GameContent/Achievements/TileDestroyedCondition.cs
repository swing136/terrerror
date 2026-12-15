using System;
using System.Collections.Generic;
using Terraria.Achievements;

namespace Terraria.GameContent.Achievements
{
	// Token: 0x020005BA RID: 1466
	public class TileDestroyedCondition : AchievementCondition
	{
		// Token: 0x06003339 RID: 13113 RVA: 0x005D4D78 File Offset: 0x005D2F78
		private TileDestroyedCondition(ushort[] tileIds) : base("TILE_DESTROYED_" + tileIds[0])
		{
			this._tileIds = tileIds;
			TileDestroyedCondition.ListenForDestruction(this);
		}

		// Token: 0x0600333A RID: 13114 RVA: 0x005D4DA0 File Offset: 0x005D2FA0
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

		// Token: 0x0600333B RID: 13115 RVA: 0x005D4E24 File Offset: 0x005D3024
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

		// Token: 0x0600333C RID: 13116 RVA: 0x005D4E94 File Offset: 0x005D3094
		public static AchievementCondition Create(params ushort[] tileIds)
		{
			return new TileDestroyedCondition(tileIds);
		}

		// Token: 0x0400639A RID: 25498
		private const string Identifier = "TILE_DESTROYED";

		// Token: 0x0400639B RID: 25499
		private static Dictionary<ushort, List<TileDestroyedCondition>> _listeners = new Dictionary<ushort, List<TileDestroyedCondition>>();

		// Token: 0x0400639C RID: 25500
		private static bool _isListenerHooked;

		// Token: 0x0400639D RID: 25501
		private ushort[] _tileIds;
	}
}
