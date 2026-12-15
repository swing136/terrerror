using System;

namespace Terraria.Physics
{
	// Token: 0x02000354 RID: 852
	public class PhysicsProperties
	{
		// Token: 0x0600268C RID: 9868 RVA: 0x00540452 File Offset: 0x0053E652
		public PhysicsProperties(float gravity, float drag)
		{
			this.Gravity = gravity;
			this.Drag = drag;
		}

		// Token: 0x04001ED5 RID: 7893
		public readonly float Gravity;

		// Token: 0x04001ED6 RID: 7894
		public readonly float Drag;
	}
}
