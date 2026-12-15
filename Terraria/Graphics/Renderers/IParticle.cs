using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004A7 RID: 1191
	public interface IParticle
	{
		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06002D7A RID: 11642
		bool ShouldBeRemovedFromRenderer { get; }

		// Token: 0x06002D7B RID: 11643
		void Update(ref ParticleRendererSettings settings);

		// Token: 0x06002D7C RID: 11644
		void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch);
	}
}
