using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics.Effects
{
	// Token: 0x0200048F RID: 1167
	public abstract class Overlay : GameEffect
	{
		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06002BE2 RID: 11234 RVA: 0x0059BD3C File Offset: 0x00599F3C
		public RenderLayers Layer
		{
			get
			{
				return this._layer;
			}
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x0059BD44 File Offset: 0x00599F44
		public Overlay(EffectPriority priority, RenderLayers layer)
		{
			this._priority = priority;
			this._layer = layer;
		}

		// Token: 0x06002BE4 RID: 11236
		public abstract void Draw(SpriteBatch spriteBatch);

		// Token: 0x06002BE5 RID: 11237
		public abstract void Update(GameTime gameTime);

		// Token: 0x04005D13 RID: 23827
		public OverlayMode Mode = OverlayMode.Inactive;

		// Token: 0x04005D14 RID: 23828
		private RenderLayers _layer = RenderLayers.All;
	}
}
