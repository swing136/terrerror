using System;
using Terraria.Social;

namespace Terraria.Achievements
{
	// Token: 0x02000B3D RID: 2877
	public class ConditionFloatTracker : AchievementTracker<float>
	{
		// Token: 0x0600535C RID: 21340 RVA: 0x006FFE9E File Offset: 0x006FE09E
		public ConditionFloatTracker(float maxValue) : base(TrackerType.Float)
		{
			this._maxValue = maxValue;
		}

		// Token: 0x0600535D RID: 21341 RVA: 0x006FFEAE File Offset: 0x006FE0AE
		public ConditionFloatTracker() : base(TrackerType.Float)
		{
		}

		// Token: 0x0600535E RID: 21342 RVA: 0x006FFEB7 File Offset: 0x006FE0B7
		public override void ReportUpdate()
		{
			if (SocialAPI.Achievements != null && this._name != null)
			{
				SocialAPI.Achievements.UpdateFloatStat(this._name, this._value);
			}
		}

		// Token: 0x0600535F RID: 21343 RVA: 0x0001997E File Offset: 0x00017B7E
		protected override void Load()
		{
		}
	}
}
