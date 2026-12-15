using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004AD RID: 1197
	public class PrettySparkleParticle : ABasicParticle
	{
		// Token: 0x06002C87 RID: 11399 RVA: 0x005A0894 File Offset: 0x0059EA94
		public override void FetchFromPool()
		{
			base.FetchFromPool();
			this.ColorTint = Color.Transparent;
			this._timeSinceSpawn = 0f;
			this.Opacity = 0f;
			this.FadeInNormalizedTime = 0.05f;
			this.FadeOutNormalizedTime = 0.9f;
			this.TimeToLive = 60f;
			this.AdditiveAmount = 1f;
			this.FadeInEnd = 20f;
			this.FadeOutStart = 30f;
			this.FadeOutEnd = 45f;
			this.DrawVerticalAxis = (this.DrawHorizontalAxis = true);
		}

		// Token: 0x06002C88 RID: 11400 RVA: 0x005A0928 File Offset: 0x0059EB28
		public override void Update(ref ParticleRendererSettings settings)
		{
			base.Update(ref settings);
			this._timeSinceSpawn += 1f;
			this.Opacity = Utils.GetLerpValue(0f, this.FadeInNormalizedTime, this._timeSinceSpawn / this.TimeToLive, true) * Utils.GetLerpValue(1f, this.FadeOutNormalizedTime, this._timeSinceSpawn / this.TimeToLive, true);
			if (this._timeSinceSpawn >= this.TimeToLive)
			{
				base.ShouldBeRemovedFromRenderer = true;
			}
		}

		// Token: 0x06002C89 RID: 11401 RVA: 0x005A09A8 File Offset: 0x0059EBA8
		public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
		{
			Color value = Color.White * this.Opacity * 0.9f;
			value.A /= 2;
			Texture2D value2 = TextureAssets.Extra[98].Value;
			Color color = this.ColorTint * this.Opacity * 0.5f;
			color.A = (byte)((float)color.A * (1f - this.AdditiveAmount));
			Vector2 origin = value2.Size() / 2f;
			Color color2 = value * 0.5f;
			float t = this._timeSinceSpawn / this.TimeToLive * 60f;
			float num = Utils.GetLerpValue(0f, this.FadeInEnd, t, true) * Utils.GetLerpValue(this.FadeOutEnd, this.FadeOutStart, t, true);
			Vector2 vector = new Vector2(0.3f, 2f) * num * this.Scale;
			Vector2 vector2 = new Vector2(0.3f, 1f) * num * this.Scale;
			color *= num;
			color2 *= num;
			Vector2 position = settings.AnchorPosition + this.LocalPosition;
			SpriteEffects effects = SpriteEffects.None;
			if (this.DrawHorizontalAxis)
			{
				spritebatch.Draw(value2, position, null, color, 1.5707964f + this.Rotation, origin, vector, effects, 0f);
			}
			if (this.DrawVerticalAxis)
			{
				spritebatch.Draw(value2, position, null, color, 0f + this.Rotation, origin, vector2, effects, 0f);
			}
			if (this.DrawHorizontalAxis)
			{
				spritebatch.Draw(value2, position, null, color2, 1.5707964f + this.Rotation, origin, vector * 0.6f, effects, 0f);
			}
			if (this.DrawVerticalAxis)
			{
				spritebatch.Draw(value2, position, null, color2, 0f + this.Rotation, origin, vector2 * 0.6f, effects, 0f);
			}
		}

		// Token: 0x04005DC3 RID: 24003
		public float FadeInNormalizedTime = 0.05f;

		// Token: 0x04005DC4 RID: 24004
		public float FadeOutNormalizedTime = 0.9f;

		// Token: 0x04005DC5 RID: 24005
		public float TimeToLive = 60f;

		// Token: 0x04005DC6 RID: 24006
		public Color ColorTint;

		// Token: 0x04005DC7 RID: 24007
		public float Opacity;

		// Token: 0x04005DC8 RID: 24008
		public float AdditiveAmount = 1f;

		// Token: 0x04005DC9 RID: 24009
		public float FadeInEnd = 20f;

		// Token: 0x04005DCA RID: 24010
		public float FadeOutStart = 30f;

		// Token: 0x04005DCB RID: 24011
		public float FadeOutEnd = 45f;

		// Token: 0x04005DCC RID: 24012
		public bool DrawHorizontalAxis = true;

		// Token: 0x04005DCD RID: 24013
		public bool DrawVerticalAxis = true;

		// Token: 0x04005DCE RID: 24014
		private float _timeSinceSpawn;
	}
}
