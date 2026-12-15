using System;

namespace Terraria.Physics
{
	// Token: 0x0200044E RID: 1102
	public struct BallStepResult
	{
		// Token: 0x06002B5D RID: 11101 RVA: 0x00594F0E File Offset: 0x0059310E
		private BallStepResult(BallState state)
		{
			this.State = state;
		}

		// Token: 0x06002B5E RID: 11102 RVA: 0x00594F17 File Offset: 0x00593117
		public static BallStepResult OutOfBounds()
		{
			return new BallStepResult(BallState.OutOfBounds);
		}

		// Token: 0x06002B5F RID: 11103 RVA: 0x00594F1F File Offset: 0x0059311F
		public static BallStepResult Moving()
		{
			return new BallStepResult(BallState.Moving);
		}

		// Token: 0x06002B60 RID: 11104 RVA: 0x00594F27 File Offset: 0x00593127
		public static BallStepResult Resting()
		{
			return new BallStepResult(BallState.Resting);
		}

		// Token: 0x04005C19 RID: 23577
		public readonly BallState State;
	}
}
