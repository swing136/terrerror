using System;
using Terraria.Social;

namespace Terraria.Achievements
{
	// Token: 0x02000B3E RID: 2878
	public class ConditionIntTracker : AchievementTracker<int>
	{
		// Token: 0x06005360 RID: 21344 RVA: 0x006FFEDE File Offset: 0x006FE0DE
		public ConditionIntTracker() : base(TrackerType.Int)
		{
		}

		// Token: 0x06005361 RID: 21345 RVA: 0x006FFEE7 File Offset: 0x006FE0E7
		public ConditionIntTracker(int maxValue) : base(TrackerType.Int)
		{
			this._maxValue = maxValue;
		}

		// Token: 0x06005362 RID: 21346 RVA: 0x006FFEF7 File Offset: 0x006FE0F7
		public override void ReportUpdate()
		{
			if (SocialAPI.Achievements != null && this._name != null)
			{
				SocialAPI.Achievements.UpdateIntStat(this._name, this._value);
			}
		}

		// Token: 0x06005363 RID: 21347 RVA: 0x0001997E File Offset: 0x00017B7E
		protected override void Load()
		{
		}
	}
}
