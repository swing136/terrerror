using System;

namespace Terraria.Achievements
{
	// Token: 0x02000B43 RID: 2883
	public interface IAchievementTracker
	{
		// Token: 0x0600537D RID: 21373
		void ReportAs(string name);

		// Token: 0x0600537E RID: 21374
		TrackerType GetTrackerType();

		// Token: 0x0600537F RID: 21375
		void Load();

		// Token: 0x06005380 RID: 21376
		void Clear();
	}
}
