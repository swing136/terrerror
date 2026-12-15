using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004AA RID: 1194
	public class BloodyExplosionParticle : ABasicParticle
	{
		// Token: 0x06002C7B RID: 11387 RVA: 0x0059FE2C File Offset: 0x0059E02C
		public override void FetchFromPool()
		{
			base.FetchFromPool();
			this._timeSinceSpawn = 0f;
			this.Opacity = 0f;
			this.InnerOpacity = 0f;
			this.FadeInNormalizedTime = 0.1f;
			this.FadeOutNormalizedTime = 0.9f;
			this.TimeToLive = 20f;
			this.InitialScale = 1f;
			this.ColorTint = Color.White;
			this.LightColorTint = Color.Transparent;
		}

		// Token: 0x06002C7C RID: 11388 RVA: 0x0059FEA4 File Offset: 0x0059E0A4
		public override void Update(ref ParticleRendererSettings settings)
		{
			base.Update(ref settings);
			this._timeSinceSpawn += 1f;
			float fromValue = this._timeSinceSpawn / this.TimeToLive;
			this.Scale = Vector2.One * this.InitialScale * Utils.Remap(fromValue, 0f, 0.3f, 0.5f, 1f, true);
			float num = 0.4f;
			this.Opacity = MathHelper.Clamp(Utils.Remap(fromValue, 0f, this.FadeInNormalizedTime, 0f, 1f, true) * Utils.Remap(fromValue, this.FadeOutNormalizedTime, 1f, 1f, 0f, true), 0f, 1f) * num;
			this.InnerOpacity = MathHelper.Clamp(Utils.Remap(fromValue, 0f, this.FadeInNormalizedTime * 0.75f, 0f, 1f, true) * Utils.Remap(fromValue, 0.3f, 0.45f, 1f, 0f, true), 0f, 1f) * num;
			if (this._timeSinceSpawn == 3f)
			{
				Rectangle rectangle = Utils.CenteredRectangle(this.LocalPosition, new Vector2(16f, 16f));
				for (int i = 0; i < 50; i++)
				{
					Vector2 vector = Main.rand.NextVector2CircularEdge(4f, 4f);
					if (i % 2 == 0)
					{
						vector *= 0.5f;
					}
					Dust dust = Main.dust[Dust.NewDust(rectangle.TopLeft(), rectangle.Width, rectangle.Height, 5, 0f, 0f, 100, default(Color), 1.25f + Main.rand.NextFloat() * 0.5f)];
					dust.velocity = vector;
					dust.noGravity = (i % 3 == 0);
				}
			}
			if (this.LightColorTint != Color.Transparent)
			{
				Color color = this.LightColorTint * this.Opacity;
				Lighting.AddLight(this.LocalPosition, (float)color.R / 255f, (float)color.G / 255f, (float)color.B / 255f);
			}
			if (this._timeSinceSpawn >= this.TimeToLive)
			{
				base.ShouldBeRemovedFromRenderer = true;
			}
		}

		// Token: 0x06002C7D RID: 11389 RVA: 0x005A00EC File Offset: 0x0059E2EC
		public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
		{
			float num = this._timeSinceSpawn / this.TimeToLive;
			Vector2 position = settings.AnchorPosition + this.LocalPosition;
			Color value = Color.Lerp(Lighting.GetColor(this.LocalPosition.ToTileCoordinates()).MultiplyRGBA(this.ColorTint), this.ColorTint, 0.65f);
			Texture2D value2 = TextureAssets.Extra[174].Value;
			Vector2 origin = new Vector2((float)(value2.Width / 2), (float)(value2.Height / 2));
			Vector2 scale = this.Scale * (1.1f + 0.15f * num);
			Color color = value * this.Opacity;
			Texture2D value3 = TextureAssets.Extra[267].Value;
			Vector2 origin2 = new Vector2((float)(value3.Width / 2), (float)(value3.Height / 2));
			Vector2 scale2 = this.Scale * (1f + 0.05f * num);
			Color color2 = value * this.InnerOpacity;
			spritebatch.Draw(value2, position, new Rectangle?(value2.Frame(1, 1, 0, 0, 0, 0)), color, this.Rotation, origin, scale, SpriteEffects.None, 0f);
			spritebatch.Draw(value3, position, new Rectangle?(value3.Frame(1, 1, 0, 0, 0, 0)), color2, this.Rotation, origin2, scale2, SpriteEffects.None, 0f);
		}

		// Token: 0x04005DA2 RID: 23970
		public float FadeInNormalizedTime = 0.25f;

		// Token: 0x04005DA3 RID: 23971
		public float FadeOutNormalizedTime = 0.75f;

		// Token: 0x04005DA4 RID: 23972
		public float TimeToLive = 20f;

		// Token: 0x04005DA5 RID: 23973
		public float Opacity;

		// Token: 0x04005DA6 RID: 23974
		public float InnerOpacity;

		// Token: 0x04005DA7 RID: 23975
		public float InitialScale = 1f;

		// Token: 0x04005DA8 RID: 23976
		public Color ColorTint = Color.White;

		// Token: 0x04005DA9 RID: 23977
		public Color LightColorTint = Color.Transparent;

		// Token: 0x04005DAA RID: 23978
		private float _timeSinceSpawn;
	}
}
