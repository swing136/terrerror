using System;
using Microsoft.Xna.Framework;

namespace Terraria.Physics
{
	// Token: 0x0200044B RID: 1099
	public interface IBallContactListener
	{
		// Token: 0x06002B5A RID: 11098
		void OnCollision(PhysicsProperties properties, ref Vector2 position, ref Vector2 velocity, ref BallCollisionEvent collision);

		// Token: 0x06002B5B RID: 11099
		void OnPassThrough(PhysicsProperties properties, ref Vector2 position, ref Vector2 velocity, ref float angularVelocity, ref BallPassThroughEvent passThrough);
	}
}
