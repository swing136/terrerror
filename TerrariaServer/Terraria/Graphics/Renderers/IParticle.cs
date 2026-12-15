using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x02000494 RID: 1172
	public interface IParticle
	{
		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06002C00 RID: 11264
		bool ShouldBeRemovedFromRenderer { get; }

		// Token: 0x06002C01 RID: 11265
		void Update(ref ParticleRendererSettings settings);

		// Token: 0x06002C02 RID: 11266
		void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch);
	}
}
