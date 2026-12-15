using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics.Effects
{
	// Token: 0x02000493 RID: 1171
	public abstract class Overlay : GameEffect
	{
		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06002D09 RID: 11529 RVA: 0x0059F9CC File Offset: 0x0059DBCC
		public RenderLayers Layer
		{
			get
			{
				return this._layer;
			}
		}

		// Token: 0x06002D0A RID: 11530 RVA: 0x0059F9D4 File Offset: 0x0059DBD4
		public Overlay(EffectPriority priority, RenderLayers layer)
		{
			this._priority = priority;
			this._layer = layer;
		}

		// Token: 0x06002D0B RID: 11531
		public abstract void Draw(SpriteBatch spriteBatch);

		// Token: 0x06002D0C RID: 11532
		public abstract void Update(GameTime gameTime);

		// Token: 0x04005DA4 RID: 23972
		public OverlayMode Mode = OverlayMode.Inactive;

		// Token: 0x04005DA5 RID: 23973
		private RenderLayers _layer = RenderLayers.All;
	}
}
