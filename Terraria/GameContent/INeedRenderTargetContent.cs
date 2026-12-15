using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent
{
	// Token: 0x0200054D RID: 1357
	public interface INeedRenderTargetContent
	{
		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x060030B0 RID: 12464
		bool IsReady { get; }

		// Token: 0x060030B1 RID: 12465
		void PrepareRenderTarget(GraphicsDevice device, SpriteBatch spriteBatch);

		// Token: 0x060030B2 RID: 12466
		void Reset();
	}
}
