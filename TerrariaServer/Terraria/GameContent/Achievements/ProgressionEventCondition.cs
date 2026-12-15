using System;
using System.Collections.Generic;
using Terraria.Achievements;

namespace Terraria.GameContent.Achievements
{
	// Token: 0x020005AC RID: 1452
	public class ProgressionEventCondition : AchievementCondition
	{
		// Token: 0x06003328 RID: 13096 RVA: 0x005D2EE8 File Offset: 0x005D10E8
		private ProgressionEventCondition(int eventID) : base("PROGRESSION_EVENT_" + eventID)
		{
			this._eventIDs = new int[]
			{
				eventID
			};
			ProgressionEventCondition.ListenForPickup(this);
		}

		// Token: 0x06003329 RID: 13097 RVA: 0x005D2F16 File Offset: 0x005D1116
		private ProgressionEventCondition(int[] eventIDs) : base("PROGRESSION_EVENT_" + eventIDs[0])
		{
			this._eventIDs = eventIDs;
			ProgressionEventCondition.ListenForPickup(this);
		}

		// Token: 0x0600332A RID: 13098 RVA: 0x005D2F40 File Offset: 0x005D1140
		private static void ListenForPickup(ProgressionEventCondition condition)
		{
			if (!ProgressionEventCondition._isListenerHooked)
			{
				AchievementsHelper.OnProgressionEvent += ProgressionEventCondition.ProgressionEventListener;
				ProgressionEventCondition._isListenerHooked = true;
			}
			for (int i = 0; i < condition._eventIDs.Length; i++)
			{
				if (!ProgressionEventCondition._listeners.ContainsKey(condition._eventIDs[i]))
				{
					ProgressionEventCondition._listeners[condition._eventIDs[i]] = new List<ProgressionEventCondition>();
				}
				ProgressionEventCondition._listeners[condition._eventIDs[i]].Add(condition);
			}
		}

		// Token: 0x0600332B RID: 13099 RVA: 0x005D2FC4 File Offset: 0x005D11C4
		private static void ProgressionEventListener(int eventID)
		{
			if (ProgressionEventCondition._listeners.ContainsKey(eventID))
			{
				foreach (ProgressionEventCondition progressionEventCondition in ProgressionEventCondition._listeners[eventID])
				{
					progressionEventCondition.Complete();
				}
			}
		}

		// Token: 0x0600332C RID: 13100 RVA: 0x005D3028 File Offset: 0x005D1228
		public static ProgressionEventCondition Create(params int[] eventIDs)
		{
			return new ProgressionEventCondition(eventIDs);
		}

		// Token: 0x0600332D RID: 13101 RVA: 0x005D3030 File Offset: 0x005D1230
		public static ProgressionEventCondition Create(int eventID)
		{
			return new ProgressionEventCondition(eventID);
		}

		// Token: 0x0600332E RID: 13102 RVA: 0x005D3038 File Offset: 0x005D1238
		public static ProgressionEventCondition[] CreateMany(params int[] eventIDs)
		{
			ProgressionEventCondition[] array = new ProgressionEventCondition[eventIDs.Length];
			for (int i = 0; i < eventIDs.Length; i++)
			{
				array[i] = new ProgressionEventCondition(eventIDs[i]);
			}
			return array;
		}

		// Token: 0x0400632F RID: 25391
		private const string Identifier = "PROGRESSION_EVENT";

		// Token: 0x04006330 RID: 25392
		private static Dictionary<int, List<ProgressionEventCondition>> _listeners = new Dictionary<int, List<ProgressionEventCondition>>();

		// Token: 0x04006331 RID: 25393
		private static bool _isListenerHooked;

		// Token: 0x04006332 RID: 25394
		private int[] _eventIDs;
	}
}
