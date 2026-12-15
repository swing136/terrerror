using System;
using System.Collections.Generic;
using Terraria.Achievements;

namespace Terraria.GameContent.Achievements
{
	// Token: 0x020005B9 RID: 1465
	public class ProgressionEventCondition : AchievementCondition
	{
		// Token: 0x06003331 RID: 13105 RVA: 0x005D4BEC File Offset: 0x005D2DEC
		private ProgressionEventCondition(int eventID) : base("PROGRESSION_EVENT_" + eventID)
		{
			this._eventIDs = new int[]
			{
				eventID
			};
			ProgressionEventCondition.ListenForPickup(this);
		}

		// Token: 0x06003332 RID: 13106 RVA: 0x005D4C1A File Offset: 0x005D2E1A
		private ProgressionEventCondition(int[] eventIDs) : base("PROGRESSION_EVENT_" + eventIDs[0])
		{
			this._eventIDs = eventIDs;
			ProgressionEventCondition.ListenForPickup(this);
		}

		// Token: 0x06003333 RID: 13107 RVA: 0x005D4C44 File Offset: 0x005D2E44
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

		// Token: 0x06003334 RID: 13108 RVA: 0x005D4CC8 File Offset: 0x005D2EC8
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

		// Token: 0x06003335 RID: 13109 RVA: 0x005D4D2C File Offset: 0x005D2F2C
		public static ProgressionEventCondition Create(params int[] eventIDs)
		{
			return new ProgressionEventCondition(eventIDs);
		}

		// Token: 0x06003336 RID: 13110 RVA: 0x005D4D34 File Offset: 0x005D2F34
		public static ProgressionEventCondition Create(int eventID)
		{
			return new ProgressionEventCondition(eventID);
		}

		// Token: 0x06003337 RID: 13111 RVA: 0x005D4D3C File Offset: 0x005D2F3C
		public static ProgressionEventCondition[] CreateMany(params int[] eventIDs)
		{
			ProgressionEventCondition[] array = new ProgressionEventCondition[eventIDs.Length];
			for (int i = 0; i < eventIDs.Length; i++)
			{
				array[i] = new ProgressionEventCondition(eventIDs[i]);
			}
			return array;
		}

		// Token: 0x04006396 RID: 25494
		private const string Identifier = "PROGRESSION_EVENT";

		// Token: 0x04006397 RID: 25495
		private static Dictionary<int, List<ProgressionEventCondition>> _listeners = new Dictionary<int, List<ProgressionEventCondition>>();

		// Token: 0x04006398 RID: 25496
		private static bool _isListenerHooked;

		// Token: 0x04006399 RID: 25497
		private int[] _eventIDs;
	}
}
