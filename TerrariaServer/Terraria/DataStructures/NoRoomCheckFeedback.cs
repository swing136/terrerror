using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A87 RID: 2695
	public class NoRoomCheckFeedback : IRoomCheckFeedback, IRoomCheckFeedback_Spread, IRoomCheckFeedback_Scoring
	{
		// Token: 0x06004F26 RID: 20262 RVA: 0x006D331C File Offset: 0x006D151C
		public NoRoomCheckFeedback(bool displayText)
		{
			this.DisplayText = displayText;
		}

		// Token: 0x06004F27 RID: 20263 RVA: 0x0001997E File Offset: 0x00017B7E
		public void BeginSpread(int x, int y)
		{
		}

		// Token: 0x06004F28 RID: 20264 RVA: 0x0001997E File Offset: 0x00017B7E
		public void StartedInASolidTile(int x, int y)
		{
		}

		// Token: 0x06004F29 RID: 20265 RVA: 0x0001997E File Offset: 0x00017B7E
		public void TooCloseToWorldEdge(int x, int y, int iteration)
		{
		}

		// Token: 0x06004F2A RID: 20266 RVA: 0x0001997E File Offset: 0x00017B7E
		public void AnyBlockScannedHere(int x, int y, int iteration)
		{
		}

		// Token: 0x06004F2B RID: 20267 RVA: 0x0001997E File Offset: 0x00017B7E
		public void RoomTooBig(int x, int y, int iteration)
		{
		}

		// Token: 0x06004F2C RID: 20268 RVA: 0x0001997E File Offset: 0x00017B7E
		public void BlockingWall(int x, int y, int iteration)
		{
		}

		// Token: 0x06004F2D RID: 20269 RVA: 0x0001997E File Offset: 0x00017B7E
		public void BlockingOpenGate(int x, int y, int iteration)
		{
		}

		// Token: 0x06004F2E RID: 20270 RVA: 0x0001997E File Offset: 0x00017B7E
		public void Stinkbug(int x, int y, int iteration)
		{
		}

		// Token: 0x06004F2F RID: 20271 RVA: 0x0001997E File Offset: 0x00017B7E
		public void EchoStinkbug(int x, int y, int iteration)
		{
		}

		// Token: 0x06004F30 RID: 20272 RVA: 0x0001997E File Offset: 0x00017B7E
		public void MissingAWall(int x, int y, int iteration)
		{
		}

		// Token: 0x06004F31 RID: 20273 RVA: 0x0001997E File Offset: 0x00017B7E
		public void UnsafeWall(int x, int y, int iteration)
		{
		}

		// Token: 0x06004F32 RID: 20274 RVA: 0x0001997E File Offset: 0x00017B7E
		public void EndSpread()
		{
		}

		// Token: 0x06004F33 RID: 20275 RVA: 0x0001997E File Offset: 0x00017B7E
		public void BeginScoring()
		{
		}

		// Token: 0x06004F34 RID: 20276 RVA: 0x0001997E File Offset: 0x00017B7E
		public void ReportScore(int x, int y, int score)
		{
		}

		// Token: 0x06004F35 RID: 20277 RVA: 0x0001997E File Offset: 0x00017B7E
		public void SetAsHighScore(int x, int y, int score)
		{
		}

		// Token: 0x06004F36 RID: 20278 RVA: 0x0001997E File Offset: 0x00017B7E
		public void EndScoring()
		{
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06004F37 RID: 20279 RVA: 0x0012871C File Offset: 0x0012691C
		public bool StopOnFail
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06004F38 RID: 20280 RVA: 0x006D332B File Offset: 0x006D152B
		// (set) Token: 0x06004F39 RID: 20281 RVA: 0x006D3333 File Offset: 0x006D1533
		public bool DisplayText { get; private set; }

		// Token: 0x04007686 RID: 30342
		public static NoRoomCheckFeedback WithText = new NoRoomCheckFeedback(true);

		// Token: 0x04007687 RID: 30343
		public static NoRoomCheckFeedback WithoutText = new NoRoomCheckFeedback(false);
	}
}
