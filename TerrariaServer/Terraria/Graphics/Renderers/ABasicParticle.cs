using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004A5 RID: 1189
	public abstract class ABasicParticle : IPooledParticle, IParticle
	{
		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06002C5C RID: 11356 RVA: 0x0059F4CC File Offset: 0x0059D6CC
		// (set) Token: 0x06002C5D RID: 11357 RVA: 0x0059F4D4 File Offset: 0x0059D6D4
		public bool ShouldBeRemovedFromRenderer { get; protected set; }

		// Token: 0x06002C5E RID: 11358 RVA: 0x0059F4E0 File Offset: 0x0059D6E0
		public ABasicParticle()
		{
			this._texture = null;
			this._frame = Rectangle.Empty;
			this._origin = Vector2.Zero;
			this.Velocity = Vector2.Zero;
			this.LocalPosition = Vector2.Zero;
			this.ShouldBeRemovedFromRenderer = false;
		}

		// Token: 0x06002C5F RID: 11359 RVA: 0x0059F530 File Offset: 0x0059D730
		public virtual void SetBasicInfo(Asset<Texture2D> textureAsset, Rectangle? frame, Vector2 initialVelocity, Vector2 initialLocalPosition)
		{
			this._texture = textureAsset;
			this._frame = ((frame != null) ? frame.Value : this._texture.Frame(1, 1, 0, 0, 0, 0));
			this._origin = this._frame.Size() / 2f;
			this.Velocity = initialVelocity;
			this.LocalPosition = initialLocalPosition;
			this.ShouldBeRemovedFromRenderer = false;
		}

		// Token: 0x06002C60 RID: 11360 RVA: 0x0059F5A0 File Offset: 0x0059D7A0
		public virtual void Update(ref ParticleRendererSettings settings)
		{
			this.Velocity += this.AccelerationPerFrame;
			this.LocalPosition += this.Velocity;
			this.RotationVelocity += this.RotationAcceleration;
			this.Rotation += this.RotationVelocity;
			this.ScaleVelocity += this.ScaleAcceleration;
			this.Scale += this.ScaleVelocity;
		}

		// Token: 0x06002C61 RID: 11361
		public abstract void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch);

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06002C62 RID: 11362 RVA: 0x0059F62F File Offset: 0x0059D82F
		// (set) Token: 0x06002C63 RID: 11363 RVA: 0x0059F637 File Offset: 0x0059D837
		public bool IsRestingInPool { get; private set; }

		// Token: 0x06002C64 RID: 11364 RVA: 0x0059F640 File Offset: 0x0059D840
		public void RestInPool()
		{
			this.IsRestingInPool = true;
		}

		// Token: 0x06002C65 RID: 11365 RVA: 0x0059F64C File Offset: 0x0059D84C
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

		// Token: 0x04005D7E RID: 23934
		public Vector2 AccelerationPerFrame;

		// Token: 0x04005D7F RID: 23935
		public Vector2 Velocity;

		// Token: 0x04005D80 RID: 23936
		public Vector2 LocalPosition;

		// Token: 0x04005D81 RID: 23937
		protected Asset<Texture2D> _texture;

		// Token: 0x04005D82 RID: 23938
		protected Rectangle _frame;

		// Token: 0x04005D83 RID: 23939
		protected Vector2 _origin;

		// Token: 0x04005D84 RID: 23940
		public float Rotation;

		// Token: 0x04005D85 RID: 23941
		public float RotationVelocity;

		// Token: 0x04005D86 RID: 23942
		public float RotationAcceleration;

		// Token: 0x04005D87 RID: 23943
		public Vector2 Scale;

		// Token: 0x04005D88 RID: 23944
		public Vector2 ScaleVelocity;

		// Token: 0x04005D89 RID: 23945
		public Vector2 ScaleAcceleration;
	}
}
