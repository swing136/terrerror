using System;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004A9 RID: 1193
	public interface IParticleRepel : IParticle
	{
		// Token: 0x06002D7D RID: 11645
		void BeRepelled(ref ParticleRepelDetails details);
	}
}
