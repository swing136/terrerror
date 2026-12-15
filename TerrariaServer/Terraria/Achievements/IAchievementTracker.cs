using System;

namespace Terraria.Achievements
{
	// Token: 0x02000B41 RID: 2881
	public interface IAchievementTracker
	{
		// Token: 0x06005368 RID: 21352
		void ReportAs(string name);

		// Token: 0x06005369 RID: 21353
		TrackerType GetTrackerType();

		// Token: 0x0600536A RID: 21354
		void Load();

		// Token: 0x0600536B RID: 21355
		void Clear();
	}
}
