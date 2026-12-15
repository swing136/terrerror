using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A64 RID: 2660
	public interface IRoomCheckFeedback_Scoring
	{
		// Token: 0x06004E81 RID: 20097
		void BeginScoring();

		// Token: 0x06004E82 RID: 20098
		void ReportScore(int x, int y, int score);

		// Token: 0x06004E83 RID: 20099
		void SetAsHighScore(int x, int y, int score);

		// Token: 0x06004E84 RID: 20100
		void EndScoring();
	}
}
