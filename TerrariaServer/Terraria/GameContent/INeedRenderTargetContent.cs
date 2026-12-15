using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent
{
	// Token: 0x020004F1 RID: 1265
	public interface INeedRenderTargetContent
	{
		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06002F05 RID: 12037
		bool IsReady { get; }

		// Token: 0x06002F06 RID: 12038
		void PrepareRenderTarget(GraphicsDevice device, SpriteBatch spriteBatch);

		// Token: 0x06002F07 RID: 12039
		void Reset();
	}
}
