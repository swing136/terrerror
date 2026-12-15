using System;

namespace Terraria.Physics
{
	// Token: 0x02000351 RID: 849
	public struct BallStepResult
	{
		// Token: 0x06002680 RID: 9856 RVA: 0x005401B2 File Offset: 0x0053E3B2
		private BallStepResult(BallState state)
		{
			this.State = state;
		}

		// Token: 0x06002681 RID: 9857 RVA: 0x005401BB File Offset: 0x0053E3BB
		public static BallStepResult OutOfBounds()
		{
			return new BallStepResult(BallState.OutOfBounds);
		}

		// Token: 0x06002682 RID: 9858 RVA: 0x005401C3 File Offset: 0x0053E3C3
		public static BallStepResult Moving()
		{
			return new BallStepResult(BallState.Moving);
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x005401CB File Offset: 0x0053E3CB
		public static BallStepResult Resting()
		{
			return new BallStepResult(BallState.Resting);
		}

		// Token: 0x04001ED1 RID: 7889
		public readonly BallState State;
	}
}
