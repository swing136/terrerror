using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Terraria.Localization;
using Terraria.Social;
using Terraria.Testing;

namespace Terraria.Achievements
{
	// Token: 0x02000B35 RID: 2869
	[JsonObject(1)]
	public class Achievement
	{
		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06005317 RID: 21271 RVA: 0x006FF22B File Offset: 0x006FD42B
		public AchievementCategory Category
		{
			get
			{
				return this._category;
			}
		}

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x06005318 RID: 21272 RVA: 0x006FF234 File Offset: 0x006FD434
		// (remove) Token: 0x06005319 RID: 21273 RVA: 0x006FF26C File Offset: 0x006FD46C
		public event Achievement.AchievementCompleted OnCompleted;

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x0600531A RID: 21274 RVA: 0x006FF2A1 File Offset: 0x006FD4A1
		public bool HasTracker
		{
			get
			{
				return this._tracker != null;
			}
		}

		// Token: 0x0600531B RID: 21275 RVA: 0x006FF2AC File Offset: 0x006FD4AC
		public IAchievementTracker GetTracker()
		{
			return this._tracker;
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x0600531C RID: 21276 RVA: 0x006FF2B4 File Offset: 0x006FD4B4
		public bool IsCompleted
		{
			get
			{
				return this._completedCount == this._conditions.Count;
			}
		}

		// Token: 0x0600531D RID: 21277 RVA: 0x006FF2CC File Offset: 0x006FD4CC
		public Achievement(string name)
		{
			this.Name = name;
			this.FriendlyName = Language.GetText("Achievements." + name + "_Name");
			this.Description = Language.GetText("Achievements." + name + "_Description");
		}

		// Token: 0x0600531E RID: 21278 RVA: 0x006FF33C File Offset: 0x006FD53C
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

		// Token: 0x0600531F RID: 21279 RVA: 0x006FF3B0 File Offset: 0x006FD5B0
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

		// Token: 0x06005320 RID: 21280 RVA: 0x006FF444 File Offset: 0x006FD644
		public void AddCondition(AchievementCondition condition)
		{
			Invariant.Assert(!this._conditions.ContainsKey(condition.Name), "Duplicate condition");
			this._conditions[condition.Name] = condition;
			condition.OnComplete += this.OnConditionComplete;
		}

		// Token: 0x06005321 RID: 21281 RVA: 0x006FF494 File Offset: 0x006FD694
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

		// Token: 0x06005322 RID: 21282 RVA: 0x006FF515 File Offset: 0x006FD715
		private void UseTracker(IAchievementTracker tracker)
		{
			tracker.ReportAs("STAT_" + this.Name);
			this._tracker = tracker;
		}

		// Token: 0x06005323 RID: 21283 RVA: 0x006FF534 File Offset: 0x006FD734
		public void UseTrackerFromCondition(string conditionName)
		{
			this.UseTracker(this.GetConditionTracker(conditionName));
		}

		// Token: 0x06005324 RID: 21284 RVA: 0x006FF544 File Offset: 0x006FD744
		public void UseConditionsCompletedTracker()
		{
			ConditionsCompletedTracker conditionsCompletedTracker = new ConditionsCompletedTracker();
			foreach (KeyValuePair<string, AchievementCondition> keyValuePair in this._conditions)
			{
				conditionsCompletedTracker.AddCondition(keyValuePair.Value);
			}
			this.UseTracker(conditionsCompletedTracker);
		}

		// Token: 0x06005325 RID: 21285 RVA: 0x006FF5AC File Offset: 0x006FD7AC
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

		// Token: 0x06005326 RID: 21286 RVA: 0x006FF600 File Offset: 0x006FD800
		public void ClearTracker()
		{
			this._tracker = null;
		}

		// Token: 0x06005327 RID: 21287 RVA: 0x006FF609 File Offset: 0x006FD809
		private IAchievementTracker GetConditionTracker(string name)
		{
			Invariant.Assert(this._conditions.ContainsKey(name), "GetConditionTracker must reference a valid condition!");
			IAchievementTracker achievementTracker = this._conditions[name].GetAchievementTracker();
			Invariant.Assert(achievementTracker != null, "GetConditionTracker should not be called on a condition with a null tracker.");
			return achievementTracker;
		}

		// Token: 0x06005328 RID: 21288 RVA: 0x006FF640 File Offset: 0x006FD840
		public void AddConditions(params AchievementCondition[] conditions)
		{
			for (int i = 0; i < conditions.Length; i++)
			{
				this.AddCondition(conditions[i]);
			}
		}

		// Token: 0x06005329 RID: 21289 RVA: 0x006FF664 File Offset: 0x006FD864
		public AchievementCondition GetCondition(string conditionName)
		{
			AchievementCondition result;
			if (this._conditions.TryGetValue(conditionName, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x0600532A RID: 21290 RVA: 0x006FF684 File Offset: 0x006FD884
		public void SetCategory(AchievementCategory category)
		{
			this._category = category;
		}

		// Token: 0x0400797C RID: 31100
		private static int _totalAchievements;

		// Token: 0x0400797D RID: 31101
		public readonly string Name;

		// Token: 0x0400797E RID: 31102
		public readonly LocalizedText FriendlyName;

		// Token: 0x0400797F RID: 31103
		public readonly LocalizedText Description;

		// Token: 0x04007980 RID: 31104
		public readonly int Id = Achievement._totalAchievements++;

		// Token: 0x04007981 RID: 31105
		private AchievementCategory _category;

		// Token: 0x04007982 RID: 31106
		private IAchievementTracker _tracker;

		// Token: 0x04007984 RID: 31108
		[JsonProperty("Conditions")]
		private Dictionary<string, AchievementCondition> _conditions = new Dictionary<string, AchievementCondition>();

		// Token: 0x04007985 RID: 31109
		private int _completedCount;

		// Token: 0x02000B36 RID: 2870
		// (Invoke) Token: 0x0600532C RID: 21292
		public delegate void AchievementCompleted(Achievement achievement);
	}
}
