using System;

namespace Terraria.Physics
{
	// Token: 0x0200044F RID: 1103
	public class PhysicsProperties
	{
		// Token: 0x06002B61 RID: 11105 RVA: 0x00594F2F File Offset: 0x0059312F
		public PhysicsProperties(float gravity, float drag)
		{
			this.Gravity = gravity;
			this.Drag = drag;
		}

		// Token: 0x04005C1A RID: 23578
		public readonly float Gravity;

		// Token: 0x04005C1B RID: 23579
		public readonly float Drag;
	}
}
