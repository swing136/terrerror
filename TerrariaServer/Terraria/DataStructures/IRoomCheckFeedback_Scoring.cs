using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A85 RID: 2693
	public interface IRoomCheckFeedback_Scoring
	{
		// Token: 0x06004F22 RID: 20258
		void BeginScoring();

		// Token: 0x06004F23 RID: 20259
		void ReportScore(int x, int y, int score);

		// Token: 0x06004F24 RID: 20260
		void SetAsHighScore(int x, int y, int score);

		// Token: 0x06004F25 RID: 20261
		void EndScoring();
	}
}
