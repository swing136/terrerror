using System;
using System.Collections.Generic;
using Terraria.Achievements;

namespace Terraria.GameContent.Achievements
{
	// Token: 0x020005B8 RID: 1464
	public class NPCKilledCondition : AchievementCondition
	{
		// Token: 0x06003329 RID: 13097 RVA: 0x005D4A54 File Offset: 0x005D2C54
		private NPCKilledCondition(short npcId) : base("NPC_KILLED_" + npcId)
		{
			this._npcIds = new short[]
			{
				npcId
			};
			NPCKilledCondition.ListenForPickup(this);
		}

		// Token: 0x0600332A RID: 13098 RVA: 0x005D4A82 File Offset: 0x005D2C82
		private NPCKilledCondition(short[] npcIds) : base("NPC_KILLED_" + npcIds[0])
		{
			this._npcIds = npcIds;
			NPCKilledCondition.ListenForPickup(this);
		}

		// Token: 0x0600332B RID: 13099 RVA: 0x005D4AAC File Offset: 0x005D2CAC
		private static void ListenForPickup(NPCKilledCondition condition)
		{
			if (!NPCKilledCondition._isListenerHooked)
			{
				AchievementsHelper.OnNPCKilled += NPCKilledCondition.NPCKilledListener;
				NPCKilledCondition._isListenerHooked = true;
			}
			for (int i = 0; i < condition._npcIds.Length; i++)
			{
				if (!NPCKilledCondition._listeners.ContainsKey(condition._npcIds[i]))
				{
					NPCKilledCondition._listeners[condition._npcIds[i]] = new List<NPCKilledCondition>();
				}
				NPCKilledCondition._listeners[condition._npcIds[i]].Add(condition);
			}
		}

		// Token: 0x0600332C RID: 13100 RVA: 0x005D4B30 File Offset: 0x005D2D30
		private static void NPCKilledListener(Player player, short npcId)
		{
			if (player.whoAmI != Main.myPlayer)
			{
				return;
			}
			if (NPCKilledCondition._listeners.ContainsKey(npcId))
			{
				foreach (NPCKilledCondition npckilledCondition in NPCKilledCondition._listeners[npcId])
				{
					npckilledCondition.Complete();
				}
			}
		}

		// Token: 0x0600332D RID: 13101 RVA: 0x005D4BA0 File Offset: 0x005D2DA0
		public static AchievementCondition Create(params short[] npcIds)
		{
			return new NPCKilledCondition(npcIds);
		}

		// Token: 0x0600332E RID: 13102 RVA: 0x005D4BA8 File Offset: 0x005D2DA8
		public static AchievementCondition Create(short npcId)
		{
			return new NPCKilledCondition(npcId);
		}

		// Token: 0x0600332F RID: 13103 RVA: 0x005D4BB0 File Offset: 0x005D2DB0
		public static AchievementCondition[] CreateMany(params short[] npcs)
		{
			AchievementCondition[] array = new AchievementCondition[npcs.Length];
			for (int i = 0; i < npcs.Length; i++)
			{
				array[i] = new NPCKilledCondition(npcs[i]);
			}
			return array;
		}

		// Token: 0x04006392 RID: 25490
		private const string Identifier = "NPC_KILLED";

		// Token: 0x04006393 RID: 25491
		private static Dictionary<short, List<NPCKilledCondition>> _listeners = new Dictionary<short, List<NPCKilledCondition>>();

		// Token: 0x04006394 RID: 25492
		private static bool _isListenerHooked;

		// Token: 0x04006395 RID: 25493
		private short[] _npcIds;
	}
}
