using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004B7 RID: 1207
	public class CreativeSacrificeParticle : IParticle
	{
		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06002DD1 RID: 11729 RVA: 0x005ABE37 File Offset: 0x005AA037
		// (set) Token: 0x06002DD2 RID: 11730 RVA: 0x005ABE3F File Offset: 0x005AA03F
		public bool ShouldBeRemovedFromRenderer { get; private set; }

		// Token: 0x06002DD3 RID: 11731 RVA: 0x005ABE48 File Offset: 0x005AA048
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

		// Token: 0x06002DD4 RID: 11732 RVA: 0x005ABED4 File Offset: 0x005AA0D4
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

		// Token: 0x06002DD5 RID: 11733 RVA: 0x005ABF38 File Offset: 0x005AA138
		public void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
		{
			Color color = Color.Lerp(Color.White, new Color(255, 255, 255, 0), Utils.GetLerpValue(0.1f, 0.5f, this._scale, false));
			spritebatch.Draw(this._texture.Value, settings.AnchorPosition + this.LocalPosition, new Rectangle?(this._frame), color, 0f, this._origin, this._scale, SpriteEffects.None, 0f);
		}

		// Token: 0x04005E79 RID: 24185
		public Vector2 AccelerationPerFrame;

		// Token: 0x04005E7A RID: 24186
		public Vector2 Velocity;

		// Token: 0x04005E7B RID: 24187
		public Vector2 LocalPosition;

		// Token: 0x04005E7C RID: 24188
		public float ScaleOffsetPerFrame;

		// Token: 0x04005E7D RID: 24189
		public float StopWhenBelowXScale;

		// Token: 0x04005E7E RID: 24190
		private Asset<Texture2D> _texture;

		// Token: 0x04005E7F RID: 24191
		private Rectangle _frame;

		// Token: 0x04005E80 RID: 24192
		private Vector2 _origin;

		// Token: 0x04005E81 RID: 24193
		private float _scale;
	}
}
