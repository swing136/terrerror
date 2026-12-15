using System;
using Microsoft.Xna.Framework;

namespace Terraria.Physics
{
	// Token: 0x0200034D RID: 845
	public struct BallCollisionEvent
	{
		// Token: 0x0600267E RID: 9854 RVA: 0x0054016C File Offset: 0x0053E36C
		public BallCollisionEvent(float timeScale, Vector2 normal, Vector2 impactPoint, Tile tile, Entity entity)
		{
			this.Normal = normal;
			this.ImpactPoint = impactPoint;
			this.Tile = tile;
			this.Entity = entity;
			this.TimeScale = timeScale;
		}

		// Token: 0x04001EBE RID: 7870
		public readonly Vector2 Normal;

		// Token: 0x04001EBF RID: 7871
		public readonly Vector2 ImpactPoint;

		// Token: 0x04001EC0 RID: 7872
		public readonly Tile Tile;

		// Token: 0x04001EC1 RID: 7873
		public readonly Entity Entity;

		// Token: 0x04001EC2 RID: 7874
		public readonly float TimeScale;
	}
}
