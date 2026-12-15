using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Terraria.Localization;
using Terraria.Social;
using Terraria.Testing;

namespace Terraria.Achievements
{
	// Token: 0x02000B38 RID: 2872
	[JsonObject(1)]
	public class Achievement
	{
		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x0600532C RID: 21292 RVA: 0x00701268 File Offset: 0x006FF468
		public AchievementCategory Category
		{
			get
			{
				return this._category;
			}
		}

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x0600532D RID: 21293 RVA: 0x00701270 File Offset: 0x006FF470
		// (remove) Token: 0x0600532E RID: 21294 RVA: 0x007012A8 File Offset: 0x006FF4A8
		public event Achievement.AchievementCompleted OnCompleted;

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x0600532F RID: 21295 RVA: 0x007012DD File Offset: 0x006FF4DD
		public bool HasTracker
		{
			get
			{
				return this._tracker != null;
			}
		}

		// Token: 0x06005330 RID: 21296 RVA: 0x007012E8 File Offset: 0x006FF4E8
		public IAchievementTracker GetTracker()
		{
			return this._tracker;
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06005331 RID: 21297 RVA: 0x007012F0 File Offset: 0x006FF4F0
		public bool IsCompleted
		{
			get
			{
				return this._completedCount == this._conditions.Count;
			}
		}

		// Token: 0x06005332 RID: 21298 RVA: 0x00701308 File Offset: 0x006FF508
		public Achievement(string name)
		{
			this.Name = name;
			this.FriendlyName = Language.GetText("Achievements." + name + "_Name");
			this.Description = Language.GetText("Achievements." + name + "_Description");
		}

		// Token: 0x06005333 RID: 21299 RVA: 0x00701378 File Offset: 0x006FF578
		public void ClearProgress()
		{
			this._completedCount = 0;
			foreach (KeyValuePair<string, AchievementCondition> keyValuePair in this._conditions)
			{
				keyValuePair.Value.Clear();
			}
			if (this._tracker != null)
			{
				this._tracker.Clear();
			}
		}

		// Token: 0x06005334 RID: 21300 RVA: 0x007013EC File Offset: 0x006FF5EC
		public void Load(Dictionary<string, JObject> conditions)
		{
			foreach (KeyValuePair<string, JObject> keyValuePair in conditions)
			{
				AchievementCondition achievementCondition;
				if (this._conditions.TryGetValue(keyValuePair.Key, out achievementCondition))
				{
					achievementCondition.Load(keyValuePair.Value);
					if (achievementCondition.IsCompleted)
					{
						this._completedCount++;
					}
				}
			}
			if (this._tracker != null)
			{
				this._tracker.Load();
			}
		}

		// Token: 0x06005335 RID: 21301 RVA: 0x00701480 File Offset: 0x006FF680
		public void AddCondition(AchievementCondition condition)
		{
			Invariant.Assert(!this._conditions.ContainsKey(condition.Name), "Duplicate condition");
			this._conditions[condition.Name] = condition;
			condition.OnComplete += this.OnConditionComplete;
		}

		// Token: 0x06005336 RID: 21302 RVA: 0x007014D0 File Offset: 0x006FF6D0
		private void OnConditionComplete(AchievementCondition condition)
		{
			this._completedCount++;
			Invariant.Assert(this._conditions.Count >= this._completedCount, "The number of conditions completed has exceeded the total number of achievements. This should never happen.");
			if (this._completedCount == this._conditions.Count)
			{
				if (this._tracker == null && SocialAPI.Achievements != null)
				{
					SocialAPI.Achievements.CompleteAchievement(this.Name);
				}
				if (this.OnCompleted != null)
				{
					this.OnCompleted(this);
				}
			}
		}

		// Token: 0x06005337 RID: 21303 RVA: 0x00701551 File Offset: 0x006FF751
		private void UseTracker(IAchievementTracker tracker)
		{
			tracker.ReportAs("STAT_" + this.Name);
			this._tracker = tracker;
		}

		// Token: 0x06005338 RID: 21304 RVA: 0x00701570 File Offset: 0x006FF770
		public void UseTrackerFromCondition(string conditionName)
		{
			this.UseTracker(this.GetConditionTracker(conditionName));
		}

		// Token: 0x06005339 RID: 21305 RVA: 0x00701580 File Offset: 0x006FF780
		public void UseConditionsCompletedTracker()
		{
			ConditionsCompletedTracker conditionsCompletedTracker = new ConditionsCompletedTracker();
			foreach (KeyValuePair<string, AchievementCondition> keyValuePair in this._conditions)
			{
				conditionsCompletedTracker.AddCondition(keyValuePair.Value);
			}
			this.UseTracker(conditionsCompletedTracker);
		}

		// Token: 0x0600533A RID: 21306 RVA: 0x007015E8 File Offset: 0x006FF7E8
		public void UseConditionsCompletedTracker(params string[] conditions)
		{
			ConditionsCompletedTracker conditionsCompletedTracker = new ConditionsCompletedTracker();
			foreach (string key in conditions)
			{
				Invariant.Assert(this._conditions.ContainsKey(key), "UseConditionsCompletedTracker must contain valid condition names.");
				conditionsCompletedTracker.AddCondition(this._conditions[key]);
			}
			this.UseTracker(conditionsCompletedTracker);
		}

		// Token: 0x0600533B RID: 21307 RVA: 0x0070163C File Offset: 0x006FF83C
		public void ClearTracker()
		{
			this._tracker = null;
		}

		// Token: 0x0600533C RID: 21308 RVA: 0x00701645 File Offset: 0x006FF845
		private IAchievementTracker GetConditionTracker(string name)
		{
			Invariant.Assert(this._conditions.ContainsKey(name), "GetConditionTracker must reference a valid condition!");
			IAchievementTracker achievementTracker = this._conditions[name].GetAchievementTracker();
			Invariant.Assert(achievementTracker != null, "GetConditionTracker should not be called on a condition with a null tracker.");
			return achievementTracker;
		}

		// Token: 0x0600533D RID: 21309 RVA: 0x0070167C File Offset: 0x006FF87C
		public void AddConditions(params AchievementCondition[] conditions)
		{
			for (int i = 0; i < conditions.Length; i++)
			{
				this.AddCondition(conditions[i]);
			}
		}

		// Token: 0x0600533E RID: 21310 RVA: 0x007016A0 File Offset: 0x006FF8A0
		public AchievementCondition GetCondition(string conditionName)
		{
			AchievementCondition result;
			if (this._conditions.TryGetValue(conditionName, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x0600533F RID: 21311 RVA: 0x007016C0 File Offset: 0x006FF8C0
		public void SetCategory(AchievementCategory category)
		{
			this._category = category;
		}

		// Token: 0x04007988 RID: 31112
		private static int _totalAchievements;

		// Token: 0x04007989 RID: 31113
		public readonly string Name;

		// Token: 0x0400798A RID: 31114
		public readonly LocalizedText FriendlyName;

		// Token: 0x0400798B RID: 31115
		public readonly LocalizedText Description;

		// Token: 0x0400798C RID: 31116
		public readonly int Id = Achievement._totalAchievements++;

		// Token: 0x0400798D RID: 31117
		private AchievementCategory _category;

		// Token: 0x0400798E RID: 31118
		private IAchievementTracker _tracker;

		// Token: 0x04007990 RID: 31120
		[JsonProperty("Conditions")]
		private Dictionary<string, AchievementCondition> _conditions = new Dictionary<string, AchievementCondition>();

		// Token: 0x04007991 RID: 31121
		private int _completedCount;

		// Token: 0x02000B39 RID: 2873
		// (Invoke) Token: 0x06005341 RID: 21313
		public delegate void AchievementCompleted(Achievement achievement);
	}
}
