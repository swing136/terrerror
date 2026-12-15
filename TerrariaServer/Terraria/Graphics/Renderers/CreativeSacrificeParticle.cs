using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004A4 RID: 1188
	public class CreativeSacrificeParticle : IParticle
	{
		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06002C57 RID: 11351 RVA: 0x0059F343 File Offset: 0x0059D543
		// (set) Token: 0x06002C58 RID: 11352 RVA: 0x0059F34B File Offset: 0x0059D54B
		public bool ShouldBeRemovedFromRenderer { get; private set; }

		// Token: 0x06002C59 RID: 11353 RVA: 0x0059F354 File Offset: 0x0059D554
		public CreativeSacrificeParticle(Asset<Texture2D> textureAsset, Rectangle? frame, Vector2 initialVelocity, Vector2 initialLocalPosition)
		{
			this._texture = textureAsset;
			this._frame = ((frame != null) ? frame.Value : this._texture.Frame(1, 1, 0, 0, 0, 0));
			this._origin = this._frame.Size() / 2f;
			this.Velocity = initialVelocity;
			this.LocalPosition = initialLocalPosition;
			this.StopWhenBelowXScale = 0f;
			this.ShouldBeRemovedFromRenderer = false;
			this._scale = 0.6f;
		}

		// Token: 0x06002C5A RID: 11354 RVA: 0x0059F3E0 File Offset: 0x0059D5E0
		public void Update(ref ParticleRendererSettings settings)
		{
			this.Velocity += this.AccelerationPerFrame;
			this.LocalPosition += this.Velocity;
			this._scale += this.ScaleOffsetPerFrame;
			if (this._scale <= this.StopWhenBelowXScale)
			{
				this.ShouldBeRemovedFromRenderer = true;
			}
		}

		// Token: 0x06002C5B RID: 11355 RVA: 0x0059F444 File Offset: 0x0059D644
		public void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
		{
			Color color = Color.Lerp(Color.White, new Color(255, 255, 255, 0), Utils.GetLerpValue(0.1f, 0.5f, this._scale, false));
			spritebatch.Draw(this._texture.Value, settings.AnchorPosition + this.LocalPosition, new Rectangle?(this._frame), color, 0f, this._origin, this._scale, SpriteEffects.None, 0f);
		}

		// Token: 0x04005D74 RID: 23924
		public Vector2 AccelerationPerFrame;

		// Token: 0x04005D75 RID: 23925
		public Vector2 Velocity;

		// Token: 0x04005D76 RID: 23926
		public Vector2 LocalPosition;

		// Token: 0x04005D77 RID: 23927
		public float ScaleOffsetPerFrame;

		// Token: 0x04005D78 RID: 23928
		public float StopWhenBelowXScale;

		// Token: 0x04005D79 RID: 23929
		private Asset<Texture2D> _texture;

		// Token: 0x04005D7A RID: 23930
		private Rectangle _frame;

		// Token: 0x04005D7B RID: 23931
		private Vector2 _origin;

		// Token: 0x04005D7C RID: 23932
		private float _scale;
	}
}
