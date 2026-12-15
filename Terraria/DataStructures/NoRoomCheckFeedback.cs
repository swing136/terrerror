using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A66 RID: 2662
	public class NoRoomCheckFeedback : IRoomCheckFeedback, IRoomCheckFeedback_Spread, IRoomCheckFeedback_Scoring
	{
		// Token: 0x06004E85 RID: 20101 RVA: 0x006D2885 File Offset: 0x006D0A85
		public NoRoomCheckFeedback(bool displayText)
		{
			this.DisplayText = displayText;
		}

		// Token: 0x06004E86 RID: 20102 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void BeginSpread(int x, int y)
		{
		}

		// Token: 0x06004E87 RID: 20103 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void StartedInASolidTile(int x, int y)
		{
		}

		// Token: 0x06004E88 RID: 20104 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void TooCloseToWorldEdge(int x, int y, int iteration)
		{
		}

		// Token: 0x06004E89 RID: 20105 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void AnyBlockScannedHere(int x, int y, int iteration)
		{
		}

		// Token: 0x06004E8A RID: 20106 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void RoomTooBig(int x, int y, int iteration)
		{
		}

		// Token: 0x06004E8B RID: 20107 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void BlockingWall(int x, int y, int iteration)
		{
		}

		// Token: 0x06004E8C RID: 20108 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void BlockingOpenGate(int x, int y, int iteration)
		{
		}

		// Token: 0x06004E8D RID: 20109 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void Stinkbug(int x, int y, int iteration)
		{
		}

		// Token: 0x06004E8E RID: 20110 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void EchoStinkbug(int x, int y, int iteration)
		{
		}

		// Token: 0x06004E8F RID: 20111 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void MissingAWall(int x, int y, int iteration)
		{
		}

		// Token: 0x06004E90 RID: 20112 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void UnsafeWall(int x, int y, int iteration)
		{
		}

		// Token: 0x06004E91 RID: 20113 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void EndSpread()
		{
		}

		// Token: 0x06004E92 RID: 20114 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void BeginScoring()
		{
		}

		// Token: 0x06004E93 RID: 20115 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void ReportScore(int x, int y, int score)
		{
		}

		// Token: 0x06004E94 RID: 20116 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void SetAsHighScore(int x, int y, int score)
		{
		}

		// Token: 0x06004E95 RID: 20117 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void EndScoring()
		{
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06004E96 RID: 20118 RVA: 0x0003AE5D File Offset: 0x0003905D
		public bool StopOnFail
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06004E97 RID: 20119 RVA: 0x006D2894 File Offset: 0x006D0A94
		// (set) Token: 0x06004E98 RID: 20120 RVA: 0x006D289C File Offset: 0x006D0A9C
		public bool DisplayText { get; private set; }

		// Token: 0x04007635 RID: 30261
		public static NoRoomCheckFeedback WithText = new NoRoomCheckFeedback(true);

		// Token: 0x04007636 RID: 30262
		public static NoRoomCheckFeedback WithoutText = new NoRoomCheckFeedback(false);
	}
}
