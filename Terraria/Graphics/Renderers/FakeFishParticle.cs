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
	// Token: 0x020004B3 RID: 1203
	public class FakeFishParticle : IPooledParticle, IParticle, IParticleRepel
	{
		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06002DAE RID: 11694 RVA: 0x005AA446 File Offset: 0x005A8646
		// (set) Token: 0x06002DAF RID: 11695 RVA: 0x005AA44E File Offset: 0x005A864E
		public bool ShouldBeRemovedFromRenderer { get; private set; }

		// Token: 0x06002DB0 RID: 11696 RVA: 0x005AA457 File Offset: 0x005A8657
		public FakeFishParticle()
		{
			this._itemInstance = new Item();
		}

		// Token: 0x06002DB1 RID: 11697 RVA: 0x005AA46C File Offset: 0x005A866C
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

		// Token: 0x06002DB2 RID: 11698 RVA: 0x005AA4B8 File Offset: 0x005A86B8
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

		// Token: 0x06002DB3 RID: 11699 RVA: 0x005AA540 File Offset: 0x005A8740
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

		// Token: 0x06002DB4 RID: 11700 RVA: 0x005AA5DC File Offset: 0x005A87DC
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

		// Token: 0x06002DB5 RID: 11701 RVA: 0x005AA630 File Offset: 0x005A8830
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

		// Token: 0x06002DB6 RID: 11702 RVA: 0x005AA6F6 File Offset: 0x005A88F6
		private void RemoveLatch()
		{
			this._state = FakeFishParticle.State.FreeRoaming;
			this.PickNewVelocity();
		}

		// Token: 0x06002DB7 RID: 11703 RVA: 0x005AA708 File Offset: 0x005A8908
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

		// Token: 0x06002DB8 RID: 11704 RVA: 0x005AA7D8 File Offset: 0x005A89D8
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

		// Token: 0x06002DB9 RID: 11705 RVA: 0x005AAC54 File Offset: 0x005A8E54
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

		// Token: 0x06002DBA RID: 11706 RVA: 0x005AB09C File Offset: 0x005A929C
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

		// Token: 0x06002DBB RID: 11707 RVA: 0x005AB1A0 File Offset: 0x005A93A0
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

		// Token: 0x06002DBC RID: 11708 RVA: 0x005AB240 File Offset: 0x005A9440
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

		// Token: 0x06002DBD RID: 11709 RVA: 0x005AB2F0 File Offset: 0x005A94F0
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

		// Token: 0x06002DBE RID: 11710 RVA: 0x005AB3C4 File Offset: 0x005A95C4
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

		// Token: 0x06002DBF RID: 11711 RVA: 0x005AB410 File Offset: 0x005A9610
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

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06002DC0 RID: 11712 RVA: 0x005AB78A File Offset: 0x005A998A
		// (set) Token: 0x06002DC1 RID: 11713 RVA: 0x005AB792 File Offset: 0x005A9992
		public bool IsRestingInPool { get; private set; }

		// Token: 0x06002DC2 RID: 11714 RVA: 0x005AB79B File Offset: 0x005A999B
		public void RestInPool()
		{
			this.IsRestingInPool = true;
		}

		// Token: 0x06002DC3 RID: 11715 RVA: 0x005AB7A4 File Offset: 0x005A99A4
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

		// Token: 0x06002DC4 RID: 11716 RVA: 0x005AB7F4 File Offset: 0x005A99F4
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

		// Token: 0x04005E4C RID: 24140
		public Vector2 Position;

		// Token: 0x04005E4D RID: 24141
		public Vector2 Velocity;

		// Token: 0x04005E4E RID: 24142
		public float Rotation;

		// Token: 0x04005E4F RID: 24143
		private int _latchedProjectileType;

		// Token: 0x04005E50 RID: 24144
		private Projectile _latchedProjectile;

		// Token: 0x04005E51 RID: 24145
		private Item _itemInstance;

		// Token: 0x04005E52 RID: 24146
		private int _lifeTimeCounted;

		// Token: 0x04005E53 RID: 24147
		private int _lifeTimeTotal;

		// Token: 0x04005E54 RID: 24148
		private float _totalScale;

		// Token: 0x04005E55 RID: 24149
		private int _waitTime;

		// Token: 0x04005E56 RID: 24150
		private FakeFishParticle.State _state;

		// Token: 0x04005E57 RID: 24151
		private int _jumpTimeLeft;

		// Token: 0x04005E58 RID: 24152
		private bool _itemLooksDiagonal;

		// Token: 0x04005E59 RID: 24153
		private Vector2 _targetVelocity;

		// Token: 0x04005E5A RID: 24154
		private Vector2 _bobberLocation;

		// Token: 0x04005E5B RID: 24155
		private int _steerTime;

		// Token: 0x04005E5C RID: 24156
		private bool _isInanimate;

		// Token: 0x04005E5D RID: 24157
		private Color _sonarColor;

		// Token: 0x04005E5E RID: 24158
		private int _sonarTimeleft;

		// Token: 0x04005E5F RID: 24159
		private int _sonarStartTime;

		// Token: 0x04005E60 RID: 24160
		private bool _isSelectedSonarType;

		// Token: 0x04005E61 RID: 24161
		private bool _wasWet;

		// Token: 0x04005E62 RID: 24162
		private int _delayTime;

		// Token: 0x04005E63 RID: 24163
		private bool _gotRepelled;

		// Token: 0x020004B4 RID: 1204
		private enum State
		{
			// Token: 0x04005E66 RID: 24166
			FreeRoaming,
			// Token: 0x04005E67 RID: 24167
			InterestedInBobber,
			// Token: 0x04005E68 RID: 24168
			Latched,
			// Token: 0x04005E69 RID: 24169
			Jumping
		}
	}
}
