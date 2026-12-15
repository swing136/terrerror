using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;
using Terraria.GameContent;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004AB RID: 1195
	public class ShockIconParticle : ABasicParticle
	{
		// Token: 0x06002C7F RID: 11391 RVA: 0x005A029C File Offset: 0x0059E49C
		public override void FetchFromPool()
		{
			base.FetchFromPool();
			this._timeSinceSpawn = 0f;
			this.Opacity = 0f;
			this.FadeInNormalizedTime = 0.1f;
			this.FadeOutNormalizedTime = 0.9f;
			this.TimeToLive = 20f;
			this.InitialScale = 1f;
			this.ColorTint = Color.White;
		}

		// Token: 0x06002C80 RID: 11392 RVA: 0x005A02FC File Offset: 0x0059E4FC
		public override void Update(ref ParticleRendererSettings settings)
		{
			if (this._timeSinceSpawn == 0f)
			{
				this.initialPosition = this.LocalPosition;
			}
			base.Update(ref settings);
			this._timeSinceSpawn += 1f;
			float num = this._timeSinceSpawn / this.TimeToLive;
			this.Scale = Vector2.One * this.InitialScale * Utils.MultiLerp(num, new float[]
			{
				0.2f,
				0.9f,
				1.3f,
				0.9f
			});
			this.Opacity = MathHelper.Clamp(Utils.Remap(num, 0f, this.FadeInNormalizedTime, 0f, 1f, true) * Utils.Remap(num, this.FadeOutNormalizedTime, 1f, 1f, 0f, true), 0f, 1f) * 0.5f;
			Projectile projectile;
			if (this.ParentProjectileKey.TryGetActive(out projectile))
			{
				this.LocalPosition = projectile.Top + num * this.OffsetFromParent;
			}
			else
			{
				this.LocalPosition = this.initialPosition + num * this.OffsetFromParent;
			}
			if (this._timeSinceSpawn >= this.TimeToLive)
			{
				base.ShouldBeRemovedFromRenderer = true;
			}
		}

		// Token: 0x06002C81 RID: 11393 RVA: 0x005A0430 File Offset: 0x0059E630
		public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
		{
			Vector2 position = settings.AnchorPosition + this.LocalPosition;
			Texture2D value = TextureAssets.Extra[268].Value;
			Vector2 origin = new Vector2((float)(value.Width / 2), (float)(value.Height / 2));
			Vector2 scale = this.Scale;
			Color color = Color.Lerp(Lighting.GetColor(this.LocalPosition.ToTileCoordinates()).MultiplyRGBA(this.ColorTint), this.ColorTint, 0.75f) * this.Opacity;
			spritebatch.Draw(value, position, new Rectangle?(value.Frame(1, 1, 0, 0, 0, 0)), color, this.Rotation, origin, scale, SpriteEffects.None, 0f);
		}

		// Token: 0x04005DAB RID: 23979
		public float FadeInNormalizedTime = 0.25f;

		// Token: 0x04005DAC RID: 23980
		public float FadeOutNormalizedTime = 0.75f;

		// Token: 0x04005DAD RID: 23981
		public float TimeToLive = 20f;

		// Token: 0x04005DAE RID: 23982
		public float Opacity;

		// Token: 0x04005DAF RID: 23983
		public float InitialScale = 1f;

		// Token: 0x04005DB0 RID: 23984
		public Color ColorTint = Color.White;

		// Token: 0x04005DB1 RID: 23985
		public ProjectileKey ParentProjectileKey;

		// Token: 0x04005DB2 RID: 23986
		public Vector2 OffsetFromParent;

		// Token: 0x04005DB3 RID: 23987
		private Vector2 initialPosition;

		// Token: 0x04005DB4 RID: 23988
		private float _timeSinceSpawn;
	}
}
