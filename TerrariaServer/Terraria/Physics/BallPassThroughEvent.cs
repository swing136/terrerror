using System;

namespace Terraria.Physics
{
	// Token: 0x0200034E RID: 846
	public struct BallPassThroughEvent
	{
		// Token: 0x0600267F RID: 9855 RVA: 0x00540193 File Offset: 0x0053E393
		public BallPassThroughEvent(float timeScale, Tile tile, Entity entity, BallPassThroughType type)
		{
			this.Tile = tile;
			this.Entity = entity;
			this.Type = type;
			this.TimeScale = timeScale;
		}

		// Token: 0x04001EC3 RID: 7875
		public readonly Tile Tile;

		// Token: 0x04001EC4 RID: 7876
		public readonly Entity Entity;

		// Token: 0x04001EC5 RID: 7877
		public readonly BallPassThroughType Type;

		// Token: 0x04001EC6 RID: 7878
		public readonly float TimeScale;
	}
}
