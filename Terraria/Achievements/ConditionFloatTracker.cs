using System;
using Terraria.Social;

namespace Terraria.Achievements
{
	// Token: 0x02000B3C RID: 2876
	public class ConditionFloatTracker : AchievementTracker<float>
	{
		// Token: 0x06005351 RID: 21329 RVA: 0x007017B3 File Offset: 0x006FF9B3
		public ConditionFloatTracker(float maxValue) : base(TrackerType.Float)
		{
			this._maxValue = maxValue;
		}

		// Token: 0x06005352 RID: 21330 RVA: 0x007017C3 File Offset: 0x006FF9C3
		public ConditionFloatTracker() : base(TrackerType.Float)
		{
		}

		// Token: 0x06005353 RID: 21331 RVA: 0x007017CC File Offset: 0x006FF9CC
		public override void ReportUpdate()
		{
			if (SocialAPI.Achievements != null && this._name != null)
			{
				SocialAPI.Achievements.UpdateFloatStat(this._name, this._value);
			}
		}

		// Token: 0x06005354 RID: 21332 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected override void Load()
		{
		}
	}
}
