using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;
using Terraria.GameContent;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004BE RID: 1214
	public class ShockIconParticle : ABasicParticle
	{
		// Token: 0x06002DF9 RID: 11769 RVA: 0x005ACD90 File Offset: 0x005AAF90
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

		// Token: 0x06002DFA RID: 11770 RVA: 0x005ACDF0 File Offset: 0x005AAFF0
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

		// Token: 0x06002DFB RID: 11771 RVA: 0x005ACF24 File Offset: 0x005AB124
		public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
		{
			Vector2 position = settings.AnchorPosition + this.LocalPosition;
			Texture2D value = TextureAssets.Extra[268].Value;
			Vector2 origin = new Vector2((float)(value.Width / 2), (float)(value.Height / 2));
			Vector2 scale = this.Scale;
			Color color = Color.Lerp(Lighting.GetColor(this.LocalPosition.ToTileCoordinates()).MultiplyRGBA(this.ColorTint), this.ColorTint, 0.75f) * this.Opacity;
			spritebatch.Draw(value, position, new Rectangle?(value.Frame(1, 1, 0, 0, 0, 0)), color, this.Rotation, origin, scale, SpriteEffects.None, 0f);
		}

		// Token: 0x04005EB0 RID: 24240
		public float FadeInNormalizedTime = 0.25f;

		// Token: 0x04005EB1 RID: 24241
		public float FadeOutNormalizedTime = 0.75f;

		// Token: 0x04005EB2 RID: 24242
		public float TimeToLive = 20f;

		// Token: 0x04005EB3 RID: 24243
		public float Opacity;

		// Token: 0x04005EB4 RID: 24244
		public float InitialScale = 1f;

		// Token: 0x04005EB5 RID: 24245
		public Color ColorTint = Color.White;

		// Token: 0x04005EB6 RID: 24246
		public ProjectileKey ParentProjectileKey;

		// Token: 0x04005EB7 RID: 24247
		public Vector2 OffsetFromParent;

		// Token: 0x04005EB8 RID: 24248
		private Vector2 initialPosition;

		// Token: 0x04005EB9 RID: 24249
		private float _timeSinceSpawn;
	}
}
