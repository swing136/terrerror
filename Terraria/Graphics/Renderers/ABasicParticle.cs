using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004B8 RID: 1208
	public abstract class ABasicParticle : IPooledParticle, IParticle
	{
		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06002DD6 RID: 11734 RVA: 0x005ABFC0 File Offset: 0x005AA1C0
		// (set) Token: 0x06002DD7 RID: 11735 RVA: 0x005ABFC8 File Offset: 0x005AA1C8
		public bool ShouldBeRemovedFromRenderer { get; protected set; }

		// Token: 0x06002DD8 RID: 11736 RVA: 0x005ABFD4 File Offset: 0x005AA1D4
		public ABasicParticle()
		{
			this._texture = null;
			this._frame = Rectangle.Empty;
			this._origin = Vector2.Zero;
			this.Velocity = Vector2.Zero;
			this.LocalPosition = Vector2.Zero;
			this.ShouldBeRemovedFromRenderer = false;
		}

		// Token: 0x06002DD9 RID: 11737 RVA: 0x005AC024 File Offset: 0x005AA224
		public virtual void SetBasicInfo(Asset<Texture2D> textureAsset, Rectangle? frame, Vector2 initialVelocity, Vector2 initialLocalPosition)
		{
			this._texture = textureAsset;
			this._frame = ((frame != null) ? frame.Value : this._texture.Frame(1, 1, 0, 0, 0, 0));
			this._origin = this._frame.Size() / 2f;
			this.Velocity = initialVelocity;
			this.LocalPosition = initialLocalPosition;
			this.ShouldBeRemovedFromRenderer = false;
		}

		// Token: 0x06002DDA RID: 11738 RVA: 0x005AC094 File Offset: 0x005AA294
		public virtual void Update(ref ParticleRendererSettings settings)
		{
			this.Velocity += this.AccelerationPerFrame;
			this.LocalPosition += this.Velocity;
			this.RotationVelocity += this.RotationAcceleration;
			this.Rotation += this.RotationVelocity;
			this.ScaleVelocity += this.ScaleAcceleration;
			this.Scale += this.ScaleVelocity;
		}

		// Token: 0x06002DDB RID: 11739
		public abstract void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch);

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06002DDC RID: 11740 RVA: 0x005AC123 File Offset: 0x005AA323
		// (set) Token: 0x06002DDD RID: 11741 RVA: 0x005AC12B File Offset: 0x005AA32B
		public bool IsRestingInPool { get; private set; }

		// Token: 0x06002DDE RID: 11742 RVA: 0x005AC134 File Offset: 0x005AA334
		public void RestInPool()
		{
			this.IsRestingInPool = true;
		}

		// Token: 0x06002DDF RID: 11743 RVA: 0x005AC140 File Offset: 0x005AA340
		public virtual void FetchFromPool()
		{
			this.IsRestingInPool = false;
			this.ShouldBeRemovedFromRenderer = false;
			this.AccelerationPerFrame = Vector2.Zero;
			this.Velocity = Vector2.Zero;
			this.LocalPosition = Vector2.Zero;
			this._texture = null;
			this._frame = Rectangle.Empty;
			this._origin = Vector2.Zero;
			this.Rotation = 0f;
			this.RotationVelocity = 0f;
			this.RotationAcceleration = 0f;
			this.Scale = Vector2.Zero;
			this.ScaleVelocity = Vector2.Zero;
			this.ScaleAcceleration = Vector2.Zero;
		}

		// Token: 0x04005E83 RID: 24195
		public Vector2 AccelerationPerFrame;

		// Token: 0x04005E84 RID: 24196
		public Vector2 Velocity;

		// Token: 0x04005E85 RID: 24197
		public Vector2 LocalPosition;

		// Token: 0x04005E86 RID: 24198
		protected Asset<Texture2D> _texture;

		// Token: 0x04005E87 RID: 24199
		protected Rectangle _frame;

		// Token: 0x04005E88 RID: 24200
		protected Vector2 _origin;

		// Token: 0x04005E89 RID: 24201
		public float Rotation;

		// Token: 0x04005E8A RID: 24202
		public float RotationVelocity;

		// Token: 0x04005E8B RID: 24203
		public float RotationAcceleration;

		// Token: 0x04005E8C RID: 24204
		public Vector2 Scale;

		// Token: 0x04005E8D RID: 24205
		public Vector2 ScaleVelocity;

		// Token: 0x04005E8E RID: 24206
		public Vector2 ScaleAcceleration;
	}
}
