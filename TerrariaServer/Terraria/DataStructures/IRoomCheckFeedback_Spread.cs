using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A84 RID: 2692
	public interface IRoomCheckFeedback_Spread
	{
		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06004F14 RID: 20244
		bool StopOnFail { get; }

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06004F15 RID: 20245
		bool DisplayText { get; }

		// Token: 0x06004F16 RID: 20246
		void BeginSpread(int x, int y);

		// Token: 0x06004F17 RID: 20247
		void StartedInASolidTile(int x, int y);

		// Token: 0x06004F18 RID: 20248
		void TooCloseToWorldEdge(int x, int y, int iteration);

		// Token: 0x06004F19 RID: 20249
		void AnyBlockScannedHere(int x, int y, int iteration);

		// Token: 0x06004F1A RID: 20250
		void RoomTooBig(int x, int y, int iteration);

		// Token: 0x06004F1B RID: 20251
		void BlockingWall(int x, int y, int iteration);

		// Token: 0x06004F1C RID: 20252
		void BlockingOpenGate(int x, int y, int iteration);

		// Token: 0x06004F1D RID: 20253
		void Stinkbug(int x, int y, int iteration);

		// Token: 0x06004F1E RID: 20254
		void EchoStinkbug(int x, int y, int iteration);

		// Token: 0x06004F1F RID: 20255
		void MissingAWall(int x, int y, int iteration);

		// Token: 0x06004F20 RID: 20256
		void UnsafeWall(int x, int y, int iteration);

		// Token: 0x06004F21 RID: 20257
		void EndSpread();
	}
}
