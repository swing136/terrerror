using System;
using System.Collections.Generic;

namespace Terraria.Achievements
{
	// Token: 0x02000B41 RID: 2881
	public class ConditionsCompletedTracker : ConditionIntTracker
	{
		// Token: 0x06005379 RID: 21369 RVA: 0x00701F5A File Offset: 0x0070015A
		public void AddCondition(AchievementCondition condition)
		{
			this._maxValue++;
			condition.OnComplete += this.OnConditionCompleted;
			this._conditions.Add(condition);
		}

		// Token: 0x0600537A RID: 21370 RVA: 0x00701F88 File Offset: 0x00700188
		private void OnConditionCompleted(AchievementCondition condition)
		{
			base.SetValue(Math.Min(this._value + 1, this._maxValue), true);
		}

		// Token: 0x0600537B RID: 21371 RVA: 0x00701FA4 File Offset: 0x007001A4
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

		// Token: 0x040079A3 RID: 31139
		private List<AchievementCondition> _conditions = new List<AchievementCondition>();
	}
}
