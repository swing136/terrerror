using System;
using Terraria.Social;

namespace Terraria.Achievements
{
	// Token: 0x02000B3D RID: 2877
	public class ConditionIntTracker : AchievementTracker<int>
	{
		// Token: 0x06005355 RID: 21333 RVA: 0x007017F3 File Offset: 0x006FF9F3
		public ConditionIntTracker() : base(TrackerType.Int)
		{
		}

		// Token: 0x06005356 RID: 21334 RVA: 0x007017FC File Offset: 0x006FF9FC
		public ConditionIntTracker(int maxValue) : base(TrackerType.Int)
		{
			this._maxValue = maxValue;
		}

		// Token: 0x06005357 RID: 21335 RVA: 0x0070180C File Offset: 0x006FFA0C
		public override void ReportUpdate()
		{
			if (SocialAPI.Achievements != null && this._name != null)
			{
				SocialAPI.Achievements.UpdateIntStat(this._name, this._value);
			}
		}

		// Token: 0x06005358 RID: 21336 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected override void Load()
		{
		}
	}
}
