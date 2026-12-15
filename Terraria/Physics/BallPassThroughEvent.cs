using System;

namespace Terraria.Physics
{
	// Token: 0x0200044C RID: 1100
	public struct BallPassThroughEvent
	{
		// Token: 0x06002B5C RID: 11100 RVA: 0x00594EEF File Offset: 0x005930EF
		public BallPassThroughEvent(float timeScale, Tile tile, Entity entity, BallPassThroughType type)
		{
			this.Tile = tile;
			this.Entity = entity;
			this.Type = type;
			this.TimeScale = timeScale;
		}

		// Token: 0x04005C11 RID: 23569
		public readonly Tile Tile;

		// Token: 0x04005C12 RID: 23570
		public readonly Entity Entity;

		// Token: 0x04005C13 RID: 23571
		public readonly BallPassThroughType Type;

		// Token: 0x04005C14 RID: 23572
		public readonly float TimeScale;
	}
}
