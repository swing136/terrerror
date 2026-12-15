using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Shaders;
using Terraria.Graphics.Effects;
using Terraria.ID;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004A0 RID: 1184
	public class FakeFishParticle : IPooledParticle, IParticle, IParticleRepel
	{
		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06002C34 RID: 11316 RVA: 0x0059D952 File Offset: 0x0059BB52
		// (set) Token: 0x06002C35 RID: 11317 RVA: 0x0059D95A File Offset: 0x0059BB5A
		public bool ShouldBeRemovedFromRenderer { get; private set; }

		// Token: 0x06002C36 RID: 11318 RVA: 0x0059D963 File Offset: 0x0059BB63
		public FakeFishParticle()
		{
			this._itemInstance = new Item();
		}

		// Token: 0x06002C37 RID: 11319 RVA: 0x0059D978 File Offset: 0x0059BB78
		public bool TryToMagnetizeTo(Projectile projectile, int requiredItemType = -1)
		{
			if (!this.CanHit(projectile, requiredItemType, 80f))
			{
				return false;
			}
			this._latchedProjectile = projectile;
			this._latchedProjectileType = projectile.type;
			this._state = FakeFishParticle.State.Latched;
			Vector2 vector;
			Vector2 vector2;
			this.SetAndGetLatchDetails(out vector, out vector2);
			this.Rotate(true);
			return true;
		}

		// Token: 0x06002C38 RID: 11320 RVA: 0x0059D9C4 File Offset: 0x0059BBC4
		public bool TryToPushAway(Projectile projectile, int requiredItemType = -1)
		{
			if (this._state == FakeFishParticle.State.Jumping)
			{
				return false;
			}
			if (requiredItemType == this._itemInstance.type)
			{
				return false;
			}
			if (!this.CanHit(projectile, -1, 160f))
			{
				return false;
			}
			this.Velocity += projectile.DirectionTo(this.Position).SafeNormalize(Vector2.UnitY) * (1f + 1f * Main.rand.NextFloat()) * 1f;
			return true;
		}

		// Token: 0x06002C39 RID: 11321 RVA: 0x0059DA4C File Offset: 0x0059BC4C
		public bool TryToBePinged(Projectile projectile, int requiredItemType = -1)
		{
			if (!this.CanHit(projectile, -1, 1000f))
			{
				return false;
			}
			int num = (int)projectile.Center.Distance(this.Position) / 10;
			int num2 = 60;
			this._sonarStartTime = num2;
			this._sonarTimeleft = num2 + num;
			this._isSelectedSonarType = (requiredItemType == this._itemInstance.type);
			this._sonarColor = (this._isSelectedSonarType ? new Color(255, 220, 30, 0) : (new Color(30, 200, 255, 0) * 0.05f));
			return true;
		}

		// Token: 0x06002C3A RID: 11322 RVA: 0x0059DAE8 File Offset: 0x0059BCE8
		public bool CanHit(Projectile projectile, int requiredItemType = -1, float allowedRange = 80f)
		{
			if (requiredItemType != -1 && this._itemInstance.type != requiredItemType)
			{
				return false;
			}
			Vector2 center = projectile.Center;
			int num = 80;
			return center.Distance(this.Position) <= (float)num && Collision.CanHitLine(center, 0, 0, this.Position, 0, 0);
		}

		// Token: 0x06002C3B RID: 11323 RVA: 0x0059DB3C File Offset: 0x0059BD3C
		private void CheckLatch()
		{
			if (this._state != FakeFishParticle.State.Latched)
			{
				return;
			}
			int num = 80;
			if (!this._latchedProjectile.active || this._latchedProjectile.type != this._latchedProjectileType || this.Position.Distance(this._latchedProjectile.Center) > (float)num)
			{
				this.RemoveLatch();
				return;
			}
			if (this._latchedProjectile.ai[0] == 0f && this._latchedProjectile.ai[1] >= 0f)
			{
				this.RemoveLatch();
				return;
			}
			if (this._latchedProjectile.ai[0] == 1f)
			{
				this.RemoveLatch();
				if (this._latchedProjectile.ai[1] == (float)this._itemInstance.type)
				{
					this.ShouldBeRemovedFromRenderer = true;
				}
			}
		}

		// Token: 0x06002C3C RID: 11324 RVA: 0x0059DC02 File Offset: 0x0059BE02
		private void RemoveLatch()
		{
			this._state = FakeFishParticle.State.FreeRoaming;
			this.PickNewVelocity();
		}

		// Token: 0x06002C3D RID: 11325 RVA: 0x0059DC14 File Offset: 0x0059BE14
		private void EmitWaterPulse()
		{
			if (Main.netMode == 2)
			{
				return;
			}
			Vector2 position = this.Position - new Vector2(4f, 4f);
			int width = 8;
			int height = 8;
			bool lavaWet = Collision.LavaCollision(position, width, height);
			Collision.WetCollision(position, width, height);
			this.DoStandardWaterSplash(this.Position, Collision.shimmer, Collision.honey, lavaWet);
			WaterShaderData waterShaderData = (WaterShaderData)Filters.Scene["WaterDistortion"].GetShader();
			float value = 1.4f;
			waterShaderData.QueueRipple(this.Position, new Color(0.5f, 0.1f * (float)Math.Sign(value) + 0.5f, 0f, 1f) * Math.Abs(value), new Vector2(4f, 4f), RippleShape.Circle, 0f);
		}

		// Token: 0x06002C3E RID: 11326 RVA: 0x0059DCE4 File Offset: 0x0059BEE4
		private void DoStandardWaterSplash(Vector2 castPosition, bool shimmerWet, bool honeyWet, bool lavaWet)
		{
			Vector2 vector = castPosition - new Vector2(4f, 4f);
			int num = 8;
			int num2 = 8;
			if (shimmerWet)
			{
				for (int i = 0; i < 10; i++)
				{
					int num3 = Dust.NewDust(new Vector2(vector.X - 6f, vector.Y + (float)(num2 / 2) - 8f), num + 12, 24, 308, 0f, 0f, 0, default(Color), 1f);
					Dust dust = Main.dust[num3];
					dust.velocity.Y = dust.velocity.Y - 4f;
					Dust dust2 = Main.dust[num3];
					dust2.velocity.X = dust2.velocity.X * 2.5f;
					Main.dust[num3].scale = 1.3f;
					Main.dust[num3].noGravity = true;
					int num4 = Main.rand.Next(6);
					if (num4 == 0)
					{
						Main.dust[num3].color = new Color(255, 255, 210);
					}
					else if (num4 == 1)
					{
						Main.dust[num3].color = new Color(190, 245, 255);
					}
					else if (num4 == 2)
					{
						Main.dust[num3].color = new Color(255, 150, 255);
					}
					else
					{
						Main.dust[num3].color = new Color(190, 175, 255);
					}
					SoundEngine.PlaySound(SoundID.FishSplash, (int)vector.X, (int)vector.Y, 5f, 1f);
				}
				return;
			}
			if (honeyWet)
			{
				for (int j = 0; j < 10; j++)
				{
					int num5 = Dust.NewDust(new Vector2(vector.X - 6f, vector.Y + (float)(num2 / 2) - 8f), num + 12, 24, 152, 0f, 0f, 0, default(Color), 1f);
					Dust dust3 = Main.dust[num5];
					dust3.velocity.Y = dust3.velocity.Y - 1f;
					Dust dust4 = Main.dust[num5];
					dust4.velocity.X = dust4.velocity.X * 2.5f;
					Main.dust[num5].scale = 1.3f;
					Main.dust[num5].alpha = 100;
					Main.dust[num5].noGravity = true;
				}
				SoundEngine.PlaySound(SoundID.FishSplash, (int)vector.X, (int)vector.Y, 1f, 1f);
				return;
			}
			if (lavaWet)
			{
				for (int k = 0; k < 10; k++)
				{
					int num6 = Dust.NewDust(new Vector2(vector.X - 6f, vector.Y + (float)(num2 / 2) - 8f), num + 12, 24, 35, 0f, 0f, 0, default(Color), 1f);
					Dust dust5 = Main.dust[num6];
					dust5.velocity.Y = dust5.velocity.Y - 1.5f;
					Dust dust6 = Main.dust[num6];
					dust6.velocity.X = dust6.velocity.X * 2.5f;
					Main.dust[num6].scale = 1.3f;
					Main.dust[num6].alpha = 100;
					Main.dust[num6].noGravity = true;
				}
				SoundEngine.PlaySound(SoundID.FishSplash, (int)vector.X, (int)vector.Y, 1f, 1f);
				return;
			}
			for (int l = 0; l < 10; l++)
			{
				int num7 = Dust.NewDust(new Vector2(vector.X - 6f, vector.Y + (float)(num2 / 2)), num + 12, 24, Dust.dustWater(), 0f, 0f, 0, default(Color), 1f);
				Dust dust7 = Main.dust[num7];
				dust7.velocity.Y = dust7.velocity.Y - 4f;
				Dust dust8 = Main.dust[num7];
				dust8.velocity.X = dust8.velocity.X * 2.5f;
				Main.dust[num7].scale = 1.3f;
				Main.dust[num7].alpha = 100;
				Main.dust[num7].noGravity = true;
			}
			SoundEngine.PlaySound(SoundID.FishSplash, (int)vector.X, (int)vector.Y, 1f, 1f);
		}

		// Token: 0x06002C3F RID: 11327 RVA: 0x0059E160 File Offset: 0x0059C360
		public void Update(ref ParticleRendererSettings settings)
		{
			int num = this._delayTime;
			this._delayTime = num - 1;
			if (num >= 0)
			{
				return;
			}
			num = this._lifeTimeCounted + 1;
			this._lifeTimeCounted = num;
			if (num >= this._lifeTimeTotal)
			{
				this.ShouldBeRemovedFromRenderer = true;
			}
			num = this._sonarTimeleft - 1;
			this._sonarTimeleft = num;
			if (num < 0)
			{
				this._sonarTimeleft = 0;
			}
			bool flag = Collision.WetCollision(this.Position, 2, 2);
			if (flag != this._wasWet)
			{
				this.EmitWaterPulse();
			}
			this._wasWet = flag;
			if (this._state == FakeFishParticle.State.Jumping)
			{
				this.Velocity.Y = this.Velocity.Y + 0.2f;
				this.Rotation = this.Velocity.ToRotation();
				this.Position += this.Velocity;
				num = this._jumpTimeLeft - 1;
				this._jumpTimeLeft = num;
				if (num > 0)
				{
					return;
				}
				this._state = FakeFishParticle.State.FreeRoaming;
				this.PickNewVelocity();
				this.Velocity *= 0.15f;
			}
			if ((float)this._lifeTimeCounted / (float)this._lifeTimeTotal >= 0.15f && this.Velocity.Length() < 0.1f)
			{
				num = this._waitTime - 1;
				this._waitTime = num;
				if (num <= 0)
				{
					this._waitTime = Main.rand.Next(30, 121);
					this.PickNewVelocity();
					this._steerTime = Main.rand.Next(30, 121);
				}
			}
			num = this._steerTime - 1;
			this._steerTime = num;
			if (num > 0)
			{
				this.Velocity = Vector2.Lerp(this.Velocity, this.Rotation.ToRotationVector2() * 1f, 0.033333335f);
				this.Velocity = Vector2.Lerp(this.Velocity, this._targetVelocity, 0.05f);
			}
			else if (this.Velocity.Length() > 0.3f)
			{
				this.Velocity *= 0.975f;
			}
			if (this._state == FakeFishParticle.State.InterestedInBobber && this.Position.Distance(this._bobberLocation) < 16f)
			{
				this.Velocity *= 0.9f;
				if (this.Velocity.Length() < 0.02f)
				{
					float num2 = 0.3f + 1.4f * Main.rand.NextFloat();
					this.Velocity = (this._bobberLocation - this.Position).SafeNormalize(Vector2.Zero) * -num2;
				}
			}
			this.CheckLatch();
			if (this._state == FakeFishParticle.State.Latched)
			{
				Vector2 value;
				Vector2 value2;
				this.SetAndGetLatchDetails(out value, out value2);
				this.Position = Vector2.Lerp(this.Position, value - value2, 0.05f);
			}
			this.Position += this.Velocity;
			this.Rotate(false);
			int num3 = 20;
			if (this._lifeTimeTotal - this._lifeTimeCounted > num3 && !flag)
			{
				this._lifeTimeCounted = this._lifeTimeTotal - num3;
			}
			if (this.Velocity.Y < 0f && !Collision.WetCollision(this.Position + new Vector2(0f, -20f), 0, 0))
			{
				this._steerTime = 0;
				this.Velocity.Y = this.Velocity.Y * 0.92f;
			}
			if (this.Velocity != Vector2.Zero && !Collision.WetCollision(this.Position + this.Velocity.SafeNormalize(Vector2.Zero) * 32f, 0, 0))
			{
				this._steerTime = 0;
				this.PickNewVelocity();
				this.Velocity *= 0.92f;
			}
			if (this.Velocity != Vector2.Zero)
			{
				for (float num4 = 0f; num4 < 1f; num4 += 0.25f)
				{
					Vector2 vector = (6.2831855f * num4).ToRotationVector2() * 16f;
					if (Vector2.Dot(vector, this.Velocity.SafeNormalize(Vector2.UnitY)) >= 0f && !Collision.WetCollision(this.Position + vector, 0, 0))
					{
						this._steerTime = 0;
						this.PickNewVelocity();
						this.Velocity *= 0.92f;
						return;
					}
				}
			}
		}

		// Token: 0x06002C40 RID: 11328 RVA: 0x0059E5A8 File Offset: 0x0059C7A8
		private void SetAndGetLatchDetails(out Vector2 idealBobberPosition, out Vector2 idealOffset)
		{
			idealBobberPosition = this._latchedProjectile.Center + new Vector2(0f, 8f) + new Vector2(8f, 5f);
			Vector2 vector = idealBobberPosition - this.Position;
			idealOffset = vector.SafeNormalize(-Vector2.UnitY) * 6f;
			if (idealOffset.Y > 0f)
			{
				idealOffset.Y *= -1f;
			}
			idealOffset.Y -= 3f;
			idealOffset += new Vector2((float)(Math.Sign(vector.X) * -4), 0f);
			this._targetVelocity = idealOffset;
			this._bobberLocation = idealBobberPosition;
			int num = (int)((float)this._lifeTimeTotal * 0.85f);
			if (this._lifeTimeCounted > num)
			{
				this._lifeTimeCounted = num;
			}
		}

		// Token: 0x06002C41 RID: 11329 RVA: 0x0059E6AC File Offset: 0x0059C8AC
		private void Rotate(bool instant = false)
		{
			float num = 0.1f;
			if (this._isInanimate)
			{
				num *= 0.05f;
			}
			if (instant)
			{
				num = 6.2831855f;
			}
			if (this._state == FakeFishParticle.State.InterestedInBobber || this._state == FakeFishParticle.State.Latched)
			{
				this.Rotation = Utils.rotateTowards(this.Position, this.Rotation.ToRotationVector2(), this._bobberLocation, num).ToRotation();
				return;
			}
			if (this.Velocity != Vector2.Zero)
			{
				this.Rotation = Utils.rotateTowards(Vector2.Zero, this.Rotation.ToRotationVector2(), this.Velocity, num).ToRotation();
			}
		}

		// Token: 0x06002C42 RID: 11330 RVA: 0x0059E74C File Offset: 0x0059C94C
		private void PickNewVelocity()
		{
			this._targetVelocity = Main.rand.NextVector2Circular(1.5f, 0.6f);
			if (this._state == FakeFishParticle.State.InterestedInBobber)
			{
				this._targetVelocity = (this._bobberLocation - this.Position).SafeNormalize(-Vector2.UnitY) * (0.7f + 0.5f * Main.rand.NextFloat());
			}
			if (this._state == FakeFishParticle.State.Latched)
			{
				this._targetVelocity = (this._latchedProjectile.Center - this.Position).SafeNormalize(-Vector2.UnitY) * 0.7f;
			}
		}

		// Token: 0x06002C43 RID: 11331 RVA: 0x0059E7FC File Offset: 0x0059C9FC
		public void Prepare(int itemType, int lifeTimeTotal, Vector2 bobberLocation)
		{
			this._itemInstance.SetDefaults(itemType, null);
			this._totalScale = 0.6f + 0.15f * Main.rand.NextFloat();
			this._bobberLocation = bobberLocation + new Vector2(0f, 8f);
			this._isInanimate = false;
			this._lifeTimeTotal = lifeTimeTotal;
			this._state = ((Main.rand.Next(3) != 0) ? FakeFishParticle.State.InterestedInBobber : FakeFishParticle.State.FreeRoaming);
			this._itemLooksDiagonal = ItemID.Sets.ReceivesDiagonalCorrectionAsFakeFish[itemType];
			if (ItemID.Sets.IsFishingCrate[itemType] || ItemID.Sets.FakeFishInanimate[itemType])
			{
				this._state = FakeFishParticle.State.FreeRoaming;
				this._isInanimate = true;
				this._itemLooksDiagonal = false;
			}
			this.PickNewVelocity();
			this._steerTime = Main.rand.Next(30, 121);
			this._wasWet = true;
			this._delayTime = 0;
		}

		// Token: 0x06002C44 RID: 11332 RVA: 0x0059E8D0 File Offset: 0x0059CAD0
		public void TryJumping()
		{
			if (this._isInanimate)
			{
				return;
			}
			int num = (int)(this.Velocity.Y / -0.2f);
			this._jumpTimeLeft = num * 2;
			this._state = FakeFishParticle.State.Jumping;
			this._delayTime = Main.rand.Next(0, 11);
		}

		// Token: 0x06002C45 RID: 11333 RVA: 0x0059E91C File Offset: 0x0059CB1C
		public void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
		{
			Main.instance.LoadItem(this._itemInstance.type);
			float num = (float)this._lifeTimeCounted / (float)this._lifeTimeTotal;
			float toMin = Utils.Remap(num, 0.1f, 0.5f, 0f, 0.85f, true);
			toMin = Utils.Remap(num, 0.5f, 0.9f, toMin, 1f, true);
			Vector2 vector = settings.AnchorPosition + this.Position;
			float scale = Utils.Remap(num, 0f, 0.25f, 0f, 1f, true) * Utils.Remap(num, 0.85f, 1f, 1f, 0f, true);
			Vector2 vector2 = new Vector2(this._itemInstance.scale * this._totalScale);
			Vector2 vector3 = (6.2831855f * num * 6f).ToRotationVector2();
			vector2.X += vector3.Y * 0.014f;
			vector2.Y += vector3.X * 0.012f;
			float num2 = this.Rotation;
			if (this._itemLooksDiagonal)
			{
				num2 += 0.7853982f;
			}
			SpriteEffects effects = SpriteEffects.None;
			Vector2 vector4 = this.Velocity;
			if (this._itemLooksDiagonal)
			{
				if (this._state == FakeFishParticle.State.InterestedInBobber)
				{
					vector4 = this._targetVelocity;
				}
				else if (this._state == FakeFishParticle.State.Latched)
				{
					vector4 = this._targetVelocity;
				}
			}
			if (vector4.X < 0f)
			{
				effects = SpriteEffects.FlipVertically;
				if (this._itemLooksDiagonal)
				{
					num2 -= 1.5707964f;
				}
			}
			Texture2D texture;
			Rectangle rectangle;
			Rectangle rectangle2;
			Main.instance.DrawItem_GetBasics(this._itemInstance, 0, out texture, out rectangle, out rectangle2);
			Color color = Color.Lerp(Color.White, Color.Black, 0.8f) * 0.7f;
			if (this._sonarStartTime > 0 && this._sonarTimeleft <= this._sonarStartTime && this._sonarTimeleft > 0)
			{
				float fromValue = 1f - (float)this._sonarTimeleft / (float)this._sonarStartTime;
				float num3 = Utils.Remap(fromValue, 0f, 0.2f, 0f, 1f, true) * Utils.Remap(fromValue, 0.2f, 1f, 1f, 0f, true);
				color = Color.Lerp(color, Color.White, this._isSelectedSonarType ? num3 : (num3 * 0.4f));
				Color color2 = this._sonarColor * num3 * scale;
				for (float num4 = 0f; num4 < 6.2831855f; num4 += 1.5707964f)
				{
					spritebatch.Draw(texture, vector + (num4 + num2).ToRotationVector2() * 2f * vector2, new Rectangle?(rectangle), color2, num2, rectangle.Size() / 2f, vector2, effects, 0f);
				}
			}
			spritebatch.Draw(texture, vector, new Rectangle?(rectangle), color * scale, num2, rectangle.Size() / 2f, vector2, effects, 0f);
			if (this._itemInstance.glowMask != -1)
			{
				spritebatch.Draw(TextureAssets.GlowMask[(int)this._itemInstance.glowMask].Value, vector, new Rectangle?(rectangle2), Color.Lerp(Color.White, Color.Black, 0.8f) * scale * 0.7f, num2, rectangle2.Size() / 2f, vector2, effects, 0f);
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06002C46 RID: 11334 RVA: 0x0059EC96 File Offset: 0x0059CE96
		// (set) Token: 0x06002C47 RID: 11335 RVA: 0x0059EC9E File Offset: 0x0059CE9E
		public bool IsRestingInPool { get; private set; }

		// Token: 0x06002C48 RID: 11336 RVA: 0x0059ECA7 File Offset: 0x0059CEA7
		public void RestInPool()
		{
			this.IsRestingInPool = true;
		}

		// Token: 0x06002C49 RID: 11337 RVA: 0x0059ECB0 File Offset: 0x0059CEB0
		public virtual void FetchFromPool()
		{
			this._lifeTimeCounted = 0;
			this._lifeTimeTotal = 0;
			this.IsRestingInPool = false;
			this.ShouldBeRemovedFromRenderer = false;
			this.Position = (this.Velocity = Vector2.Zero);
			this.Rotation = 0f;
			this._gotRepelled = false;
		}

		// Token: 0x06002C4A RID: 11338 RVA: 0x0059ED00 File Offset: 0x0059CF00
		public void BeRepelled(ref ParticleRepelDetails details)
		{
			if (this._isInanimate || this._gotRepelled)
			{
				return;
			}
			if (this._state == FakeFishParticle.State.Jumping || this._state == FakeFishParticle.State.Latched)
			{
				return;
			}
			float num = this.Position.Distance(details.SourcePosition) - details.Radius;
			if (num >= 100f)
			{
				return;
			}
			float toMin = 2f;
			if (!this._gotRepelled || Main.rand.Next(10) == 0)
			{
				float scaleFactor = Utils.Remap(num, 100f, 0f, toMin, 5f, true);
				this.Velocity = this.Position.DirectionFrom(details.SourcePosition).SafeNormalize(this.Velocity.ToRotation().ToRotationVector2()).RotatedByRandom(0.7853981852531433) * scaleFactor;
				this.Rotation = this.Velocity.ToRotation();
				this.Position -= this.Velocity;
				this._targetVelocity = this.Velocity;
				if (this.Velocity != Vector2.Zero && !Collision.WetCollision(this.Position + this.Velocity.SafeNormalize(Vector2.Zero) * 32f, 0, 0))
				{
					this._steerTime = 0;
					this.PickNewVelocity();
					this.Velocity = this._targetVelocity * 0.1f;
				}
			}
			this._delayTime = -1;
			this._steerTime = Main.rand.Next(30, 121);
			this._state = FakeFishParticle.State.FreeRoaming;
			this._gotRepelled = true;
			if ((float)this._lifeTimeCounted < (float)this._lifeTimeTotal * 0.7f)
			{
				float num2 = Utils.Remap((float)this._lifeTimeCounted / (float)this._lifeTimeTotal, 0f, 0.25f, 0f, 1f, true);
				float num3 = MathHelper.Lerp(1f, 0.85f, num2);
				if (num2 == 1f)
				{
					num3 = 0.7f;
				}
				this._lifeTimeCounted = (int)((float)this._lifeTimeTotal * num3);
			}
		}

		// Token: 0x04005D47 RID: 23879
		public Vector2 Position;

		// Token: 0x04005D48 RID: 23880
		public Vector2 Velocity;

		// Token: 0x04005D49 RID: 23881
		public float Rotation;

		// Token: 0x04005D4A RID: 23882
		private int _latchedProjectileType;

		// Token: 0x04005D4B RID: 23883
		private Projectile _latchedProjectile;

		// Token: 0x04005D4C RID: 23884
		private Item _itemInstance;

		// Token: 0x04005D4D RID: 23885
		private int _lifeTimeCounted;

		// Token: 0x04005D4E RID: 23886
		private int _lifeTimeTotal;

		// Token: 0x04005D4F RID: 23887
		private float _totalScale;

		// Token: 0x04005D50 RID: 23888
		private int _waitTime;

		// Token: 0x04005D51 RID: 23889
		private FakeFishParticle.State _state;

		// Token: 0x04005D52 RID: 23890
		private int _jumpTimeLeft;

		// Token: 0x04005D53 RID: 23891
		private bool _itemLooksDiagonal;

		// Token: 0x04005D54 RID: 23892
		private Vector2 _targetVelocity;

		// Token: 0x04005D55 RID: 23893
		private Vector2 _bobberLocation;

		// Token: 0x04005D56 RID: 23894
		private int _steerTime;

		// Token: 0x04005D57 RID: 23895
		private bool _isInanimate;

		// Token: 0x04005D58 RID: 23896
		private Color _sonarColor;

		// Token: 0x04005D59 RID: 23897
		private int _sonarTimeleft;

		// Token: 0x04005D5A RID: 23898
		private int _sonarStartTime;

		// Token: 0x04005D5B RID: 23899
		private bool _isSelectedSonarType;

		// Token: 0x04005D5C RID: 23900
		private bool _wasWet;

		// Token: 0x04005D5D RID: 23901
		private int _delayTime;

		// Token: 0x04005D5E RID: 23902
		private bool _gotRepelled;

		// Token: 0x020004A1 RID: 1185
		private enum State
		{
			// Token: 0x04005D61 RID: 23905
			FreeRoaming,
			// Token: 0x04005D62 RID: 23906
			InterestedInBobber,
			// Token: 0x04005D63 RID: 23907
			Latched,
			// Token: 0x04005D64 RID: 23908
			Jumping
		}
	}
}
