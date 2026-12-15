using System;
using System.Collections.Generic;
using Terraria.Achievements;

namespace Terraria.GameContent.Achievements
{
	// Token: 0x020005AB RID: 1451
	public class NPCKilledCondition : AchievementCondition
	{
		// Token: 0x06003320 RID: 13088 RVA: 0x005D2D50 File Offset: 0x005D0F50
		private NPCKilledCondition(short npcId) : base("NPC_KILLED_" + npcId)
		{
			this._npcIds = new short[]
			{
				npcId
			};
			NPCKilledCondition.ListenForPickup(this);
		}

		// Token: 0x06003321 RID: 13089 RVA: 0x005D2D7E File Offset: 0x005D0F7E
		private NPCKilledCondition(short[] npcIds) : base("NPC_KILLED_" + npcIds[0])
		{
			this._npcIds = npcIds;
			NPCKilledCondition.ListenForPickup(this);
		}

		// Token: 0x06003322 RID: 13090 RVA: 0x005D2DA8 File Offset: 0x005D0FA8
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

		// Token: 0x06003323 RID: 13091 RVA: 0x005D2E2C File Offset: 0x005D102C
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

		// Token: 0x06003324 RID: 13092 RVA: 0x005D2E9C File Offset: 0x005D109C
		public static AchievementCondition Create(params short[] npcIds)
		{
			return new NPCKilledCondition(npcIds);
		}

		// Token: 0x06003325 RID: 13093 RVA: 0x005D2EA4 File Offset: 0x005D10A4
		public static AchievementCondition Create(short npcId)
		{
			return new NPCKilledCondition(npcId);
		}

		// Token: 0x06003326 RID: 13094 RVA: 0x005D2EAC File Offset: 0x005D10AC
		public static AchievementCondition[] CreateMany(params short[] npcs)
		{
			AchievementCondition[] array = new AchievementCondition[npcs.Length];
			for (int i = 0; i < npcs.Length; i++)
			{
				array[i] = new NPCKilledCondition(npcs[i]);
			}
			return array;
		}

		// Token: 0x0400632B RID: 25387
		private const string Identifier = "NPC_KILLED";

		// Token: 0x0400632C RID: 25388
		private static Dictionary<short, List<NPCKilledCondition>> _listeners = new Dictionary<short, List<NPCKilledCondition>>();

		// Token: 0x0400632D RID: 25389
		private static bool _isListenerHooked;

		// Token: 0x0400632E RID: 25390
		private short[] _npcIds;
	}
}
