using System;
using Microsoft.Xna.Framework;

namespace Terraria.Physics
{
	// Token: 0x02000449 RID: 1097
	public struct BallCollisionEvent
	{
		// Token: 0x06002B59 RID: 11097 RVA: 0x00594EC8 File Offset: 0x005930C8
		public BallCollisionEvent(float timeScale, Vector2 normal, Vector2 impactPoint, Tile tile, Entity entity)
		{
			this.Normal = normal;
			this.ImpactPoint = impactPoint;
			this.Tile = tile;
			this.Entity = entity;
			this.TimeScale = timeScale;
		}

		// Token: 0x04005C06 RID: 23558
		public readonly Vector2 Normal;

		// Token: 0x04005C07 RID: 23559
		public readonly Vector2 ImpactPoint;

		// Token: 0x04005C08 RID: 23560
		public readonly Tile Tile;

		// Token: 0x04005C09 RID: 23561
		public readonly Entity Entity;

		// Token: 0x04005C0A RID: 23562
		public readonly float TimeScale;
	}
}
