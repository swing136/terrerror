using System;
using System.Collections.Generic;

namespace Terraria.Achievements
{
	// Token: 0x02000B3F RID: 2879
	public class ConditionsCompletedTracker : ConditionIntTracker
	{
		// Token: 0x06005364 RID: 21348 RVA: 0x006FFF1E File Offset: 0x006FE11E
		public void AddCondition(AchievementCondition condition)
		{
			this._maxValue++;
			condition.OnComplete += this.OnConditionCompleted;
			this._conditions.Add(condition);
		}

		// Token: 0x06005365 RID: 21349 RVA: 0x006FFF4C File Offset: 0x006FE14C
		private void OnConditionCompleted(AchievementCondition condition)
		{
			base.SetValue(Math.Min(this._value + 1, this._maxValue), true);
		}

		// Token: 0x06005366 RID: 21350 RVA: 0x006FFF68 File Offset: 0x006FE168
		protected override void Load()
		{
			for (int i = 0; i < this._conditions.Count; i++)
			{
				if (this._conditions[i].IsCompleted)
				{
					this._value++;
				}
			}
		}

		// Token: 0x0400799D RID: 31133
		private List<AchievementCondition> _conditions = new List<AchievementCondition>();
	}
}
