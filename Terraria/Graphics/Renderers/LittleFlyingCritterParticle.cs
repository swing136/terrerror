using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004B1 RID: 1201
	public class LittleFlyingCritterParticle : IPooledParticle, IParticle, IParticleRepel
	{
		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06002DA0 RID: 11680 RVA: 0x005A9D15 File Offset: 0x005A7F15
		// (set) Token: 0x06002DA1 RID: 11681 RVA: 0x005A9D1D File Offset: 0x005A7F1D
		public bool IsRestingInPool { get; private set; }

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06002DA2 RID: 11682 RVA: 0x005A9D26 File Offset: 0x005A7F26
		// (set) Token: 0x06002DA3 RID: 11683 RVA: 0x005A9D2E File Offset: 0x005A7F2E
		public bool ShouldBeRemovedFromRenderer { get; private set; }

		// Token: 0x06002DA5 RID: 11685 RVA: 0x005A9D38 File Offset: 0x005A7F38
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

		// Token: 0x06002DA6 RID: 11686 RVA: 0x005A9DE4 File Offset: 0x005A7FE4
		private void RandomizeVelocity()
		{
			this._velocity = Main.rand.NextVector2Circular(1f, 1f);
		}

		// Token: 0x06002DA7 RID: 11687 RVA: 0x005A9E00 File Offset: 0x005A8000
		public void RestInPool()
		{
			this.IsRestingInPool = true;
		}

		// Token: 0x06002DA8 RID: 11688 RVA: 0x005A9E09 File Offset: 0x005A8009
		public virtual void FetchFromPool()
		{
			this.IsRestingInPool = false;
			this.ShouldBeRemovedFromRenderer = false;
			this._addedVelocity = Vector2.Zero;
		}

		// Token: 0x06002DA9 RID: 11689 RVA: 0x005A9E24 File Offset: 0x005A8024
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

		// Token: 0x06002DAA RID: 11690 RVA: 0x005A9FD4 File Offset: 0x005A81D4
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

		// Token: 0x06002DAB RID: 11691 RVA: 0x005AA058 File Offset: 0x005A8258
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

		// Token: 0x06002DAC RID: 11692 RVA: 0x005AA1B4 File Offset: 0x005A83B4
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

		// Token: 0x06002DAD RID: 11693 RVA: 0x005AA3A4 File Offset: 0x005A85A4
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

		// Token: 0x04005E3A RID: 24122
		private int _lifeTimeCounted;

		// Token: 0x04005E3B RID: 24123
		private int _lifeTimeTotal;

		// Token: 0x04005E3E RID: 24126
		private Vector2 _spawnPosition;

		// Token: 0x04005E3F RID: 24127
		private Vector2 _localPosition;

		// Token: 0x04005E40 RID: 24128
		private Vector2 _velocity;

		// Token: 0x04005E41 RID: 24129
		private float _neverGoBelowThis;

		// Token: 0x04005E42 RID: 24130
		private Vector2 _addedVelocity;

		// Token: 0x04005E43 RID: 24131
		private int _repelLifetimeDecay;

		// Token: 0x04005E44 RID: 24132
		private Color _overrideColor;

		// Token: 0x04005E45 RID: 24133
		private LittleFlyingCritterParticle.FlyType _type;

		// Token: 0x04005E46 RID: 24134
		private int _variantRow;

		// Token: 0x04005E47 RID: 24135
		private int _variantColumn;

		// Token: 0x020004B2 RID: 1202
		public enum FlyType
		{
			// Token: 0x04005E49 RID: 24137
			RegularFly,
			// Token: 0x04005E4A RID: 24138
			ButterFly
		}
	}
}
