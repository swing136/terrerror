using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A63 RID: 2659
	public interface IRoomCheckFeedback_Spread
	{
		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06004E73 RID: 20083
		bool StopOnFail { get; }

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06004E74 RID: 20084
		bool DisplayText { get; }

		// Token: 0x06004E75 RID: 20085
		void BeginSpread(int x, int y);

		// Token: 0x06004E76 RID: 20086
		void StartedInASolidTile(int x, int y);

		// Token: 0x06004E77 RID: 20087
		void TooCloseToWorldEdge(int x, int y, int iteration);

		// Token: 0x06004E78 RID: 20088
		void AnyBlockScannedHere(int x, int y, int iteration);

		// Token: 0x06004E79 RID: 20089
		void RoomTooBig(int x, int y, int iteration);

		// Token: 0x06004E7A RID: 20090
		void BlockingWall(int x, int y, int iteration);

		// Token: 0x06004E7B RID: 20091
		void BlockingOpenGate(int x, int y, int iteration);

		// Token: 0x06004E7C RID: 20092
		void Stinkbug(int x, int y, int iteration);

		// Token: 0x06004E7D RID: 20093
		void EchoStinkbug(int x, int y, int iteration);

		// Token: 0x06004E7E RID: 20094
		void MissingAWall(int x, int y, int iteration);

		// Token: 0x06004E7F RID: 20095
		void UnsafeWall(int x, int y, int iteration);

		// Token: 0x06004E80 RID: 20096
		void EndSpread();
	}
}
