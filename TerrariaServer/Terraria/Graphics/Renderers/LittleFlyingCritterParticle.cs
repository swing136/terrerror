using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x0200049E RID: 1182
	public class LittleFlyingCritterParticle : IPooledParticle, IParticle, IParticleRepel
	{
		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06002C26 RID: 11302 RVA: 0x0059D221 File Offset: 0x0059B421
		// (set) Token: 0x06002C27 RID: 11303 RVA: 0x0059D229 File Offset: 0x0059B429
		public bool IsRestingInPool { get; private set; }

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06002C28 RID: 11304 RVA: 0x0059D232 File Offset: 0x0059B432
		// (set) Token: 0x06002C29 RID: 11305 RVA: 0x0059D23A File Offset: 0x0059B43A
		public bool ShouldBeRemovedFromRenderer { get; private set; }

		// Token: 0x06002C2B RID: 11307 RVA: 0x0059D244 File Offset: 0x0059B444
		public void Prepare(LittleFlyingCritterParticle.FlyType type, Vector2 position, int duration, Color overrideColor = default(Color), int repelLifetimeDecay = 0)
		{
			this._type = type;
			this._variantRow = Main.rand.Next(8);
			this._variantColumn = ((Main.rand.Next(5) == 0) ? 1 : 0);
			this._spawnPosition = position;
			this._localPosition = position + Main.rand.NextVector2Circular(4f, 8f);
			this._neverGoBelowThis = position.Y + 8f;
			this.RandomizeVelocity();
			this._lifeTimeCounted = 0;
			this._lifeTimeTotal = 300 + Main.rand.Next(6) * 60;
			this._overrideColor = overrideColor;
			this._repelLifetimeDecay = repelLifetimeDecay;
		}

		// Token: 0x06002C2C RID: 11308 RVA: 0x0059D2F0 File Offset: 0x0059B4F0
		private void RandomizeVelocity()
		{
			this._velocity = Main.rand.NextVector2Circular(1f, 1f);
		}

		// Token: 0x06002C2D RID: 11309 RVA: 0x0059D30C File Offset: 0x0059B50C
		public void RestInPool()
		{
			this.IsRestingInPool = true;
		}

		// Token: 0x06002C2E RID: 11310 RVA: 0x0059D315 File Offset: 0x0059B515
		public virtual void FetchFromPool()
		{
			this.IsRestingInPool = false;
			this.ShouldBeRemovedFromRenderer = false;
			this._addedVelocity = Vector2.Zero;
		}

		// Token: 0x06002C2F RID: 11311 RVA: 0x0059D330 File Offset: 0x0059B530
		public void Update(ref ParticleRendererSettings settings)
		{
			int num = this._lifeTimeCounted + 1;
			this._lifeTimeCounted = num;
			if (num >= this._lifeTimeTotal)
			{
				this.ShouldBeRemovedFromRenderer = true;
			}
			float num2 = 0.02f;
			int num3 = 30;
			if (this._type == LittleFlyingCritterParticle.FlyType.ButterFly)
			{
				num2 = 0.01f;
				num3 = 600;
			}
			this._velocity += new Vector2((float)Math.Sign(this._spawnPosition.X - this._localPosition.X) * num2, (float)Math.Sign(this._spawnPosition.Y - this._localPosition.Y) * num2);
			if (this._lifeTimeCounted % num3 == 0 && Main.rand.Next(2) == 0)
			{
				this.RandomizeVelocity();
				if (Main.rand.Next(2) == 0)
				{
					this._velocity /= 2f;
				}
			}
			this._addedVelocity *= 0.98f;
			if (this._addedVelocity.Length() < 0.01f)
			{
				this._addedVelocity = new Vector2(0f, 0f);
			}
			this._localPosition += this._velocity + this._addedVelocity;
			if (this._localPosition.Y > this._neverGoBelowThis)
			{
				this._localPosition.Y = this._neverGoBelowThis;
				if (this._velocity.Y > 0f)
				{
					this._velocity.Y = this._velocity.Y * -1f;
				}
				if (this._addedVelocity.Y > 0f)
				{
					this._addedVelocity.Y = this._addedVelocity.Y * -1f;
				}
			}
		}

		// Token: 0x06002C30 RID: 11312 RVA: 0x0059D4E0 File Offset: 0x0059B6E0
		public void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
		{
			Vector2 vector = settings.AnchorPosition + this._localPosition;
			if (vector.X < -10f || vector.X > (float)(Main.screenWidth + 10) || vector.Y < -10f || vector.Y > (float)(Main.screenHeight + 10))
			{
				this.ShouldBeRemovedFromRenderer = true;
				return;
			}
			LittleFlyingCritterParticle.FlyType type = this._type;
			if (type == LittleFlyingCritterParticle.FlyType.RegularFly)
			{
				this.Draw_Fly(ref settings, spritebatch);
				return;
			}
			if (type != LittleFlyingCritterParticle.FlyType.ButterFly)
			{
				return;
			}
			this.Draw_ButterFly(ref settings, spritebatch);
		}

		// Token: 0x06002C31 RID: 11313 RVA: 0x0059D564 File Offset: 0x0059B764
		private void Draw_ButterFly(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
		{
			Vector2 vector = this._velocity + this._addedVelocity;
			Texture2D value = TextureAssets.Extra[281].Value;
			int num = this._lifeTimeCounted % 10 / 5;
			int variantRow = this._variantRow;
			bool flag = this._variantColumn == 1;
			Rectangle rectangle = new Rectangle(flag ? 10 : 0, (variantRow * 2 + num) * 10, flag ? 14 : 8, 8);
			Vector2 origin = rectangle.Size() / 2f;
			float scale = Utils.Remap((float)this._lifeTimeCounted, 0f, 90f, 0f, 1f, true) * Utils.Remap((float)this._lifeTimeCounted, (float)(this._lifeTimeTotal - 90), (float)this._lifeTimeTotal, 1f, 0f, true);
			Color color = Lighting.GetColor(this._localPosition.ToTileCoordinates());
			this._overrideColor = Color.White;
			Vector4 color2 = this._overrideColor.ToVector4() * color.ToVector4();
			Color value2 = new Color(color2);
			float scale2 = 0.75f;
			spritebatch.Draw(value, settings.AnchorPosition + this._localPosition, new Rectangle?(rectangle), value2 * scale, 0f, origin, scale2, (vector.X < 0f) ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
		}

		// Token: 0x06002C32 RID: 11314 RVA: 0x0059D6C0 File Offset: 0x0059B8C0
		private void Draw_Fly(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
		{
			Vector2 vector = this._velocity + this._addedVelocity;
			Texture2D value = TextureAssets.Extra[262].Value;
			int frameY = this._lifeTimeCounted % 6 / 3;
			Rectangle value2 = value.Frame(1, 6, 0, frameY, 0, 0);
			Vector2 origin = new Vector2((float)((vector.X > 0f) ? 3 : 1), 3f);
			float scale = Utils.Remap((float)this._lifeTimeCounted, 0f, 90f, 0f, 1f, true) * Utils.Remap((float)this._lifeTimeCounted, (float)(this._lifeTimeTotal - 90), (float)this._lifeTimeTotal, 1f, 0f, true);
			Color color = Lighting.GetColor(this._localPosition.ToTileCoordinates());
			if (this._overrideColor == default(Color))
			{
				spritebatch.Draw(value, settings.AnchorPosition + this._localPosition, new Rectangle?(value2), color * scale, 0f, origin, 1f, (vector.X > 0f) ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
				return;
			}
			Vector4 color2 = this._overrideColor.ToVector4() * color.ToVector4();
			Color value3 = new Color(color2);
			value2.Offset(0, 12);
			spritebatch.Draw(value, settings.AnchorPosition + this._localPosition, new Rectangle?(value2), value3 * scale, 0f, origin, 1f, (vector.X > 0f) ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
			value2.Offset(0, 12);
			spritebatch.Draw(value, settings.AnchorPosition + this._localPosition, new Rectangle?(value2), color * scale, 0f, origin, 1f, (vector.X > 0f) ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
		}

		// Token: 0x06002C33 RID: 11315 RVA: 0x0059D8B0 File Offset: 0x0059BAB0
		public void BeRepelled(ref ParticleRepelDetails details)
		{
			float num = Utils.Remap(this._localPosition.Distance(details.SourcePosition) - details.Radius, 0f, 100f, 1f, 0f, true);
			if (num <= 0f)
			{
				return;
			}
			Vector2 value = this._localPosition.DirectionFrom(details.SourcePosition).SafeNormalize(-Vector2.UnitY).RotatedByRandom(0.5235987901687622);
			this._addedVelocity = value * 3.5f * num;
			this._lifeTimeCounted += this._repelLifetimeDecay;
		}

		// Token: 0x04005D35 RID: 23861
		private int _lifeTimeCounted;

		// Token: 0x04005D36 RID: 23862
		private int _lifeTimeTotal;

		// Token: 0x04005D39 RID: 23865
		private Vector2 _spawnPosition;

		// Token: 0x04005D3A RID: 23866
		private Vector2 _localPosition;

		// Token: 0x04005D3B RID: 23867
		private Vector2 _velocity;

		// Token: 0x04005D3C RID: 23868
		private float _neverGoBelowThis;

		// Token: 0x04005D3D RID: 23869
		private Vector2 _addedVelocity;

		// Token: 0x04005D3E RID: 23870
		private int _repelLifetimeDecay;

		// Token: 0x04005D3F RID: 23871
		private Color _overrideColor;

		// Token: 0x04005D40 RID: 23872
		private LittleFlyingCritterParticle.FlyType _type;

		// Token: 0x04005D41 RID: 23873
		private int _variantRow;

		// Token: 0x04005D42 RID: 23874
		private int _variantColumn;

		// Token: 0x0200049F RID: 1183
		public enum FlyType
		{
			// Token: 0x04005D44 RID: 23876
			RegularFly,
			// Token: 0x04005D45 RID: 23877
			ButterFly
		}
	}
}
