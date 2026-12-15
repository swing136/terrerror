using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004BA RID: 1210
	public class FadingParticle : ABasicParticle
	{
		// Token: 0x06002DE4 RID: 11748 RVA: 0x005AC35C File Offset: 0x005AA55C
		public override void FetchFromPool()
		{
			base.FetchFromPool();
			this.FadeInNormalizedTime = 0f;
			this.FadeOutNormalizedTime = 1f;
			this.ColorTint = Color.White;
			this.timeTolive = 0f;
			this.timeSinceSpawn = 0f;
			this.followPlayerIndex = -1;
			this.Delay = 0;
		}

		// Token: 0x06002DE5 RID: 11749 RVA: 0x005AC3B4 File Offset: 0x005AA5B4
		public void SetTypeInfo(float timeToLive, bool fullbright = true)
		{
			this.timeTolive = timeToLive;
			this.fullbright = fullbright;
		}

		// Token: 0x06002DE6 RID: 11750 RVA: 0x005AC3C4 File Offset: 0x005AA5C4
		public override void Update(ref ParticleRendererSettings settings)
		{
			if (this.Delay > 0)
			{
				this.Delay--;
				return;
			}
			base.Update(ref settings);
			this.timeSinceSpawn += 1f;
			if (this.timeSinceSpawn >= this.timeTolive)
			{
				base.ShouldBeRemovedFromRenderer = true;
			}
		}

		// Token: 0x06002DE7 RID: 11751 RVA: 0x005AC418 File Offset: 0x005AA618
		public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
		{
			Vector2 vector = settings.AnchorPosition + this.LocalPosition;
			if (this.followPlayerIndex != -1)
			{
				vector += Main.player[this.followPlayerIndex].MountedCenter;
			}
			Color color = (this.fullbright ? this.ColorTint : this.ColorTint.MultiplyRGB(Lighting.GetColor(this.LocalPosition.ToTileCoordinates()))) * Utils.GetLerpValue(0f, this.FadeInNormalizedTime, this.timeSinceSpawn / this.timeTolive, true) * Utils.GetLerpValue(1f, this.FadeOutNormalizedTime, this.timeSinceSpawn / this.timeTolive, true);
			spritebatch.Draw(this._texture.Value, vector, new Rectangle?(this._frame), color, this.Rotation, this._origin, this.Scale, SpriteEffects.None, 0f);
		}

		// Token: 0x04005E92 RID: 24210
		public float FadeInNormalizedTime;

		// Token: 0x04005E93 RID: 24211
		public float FadeOutNormalizedTime = 1f;

		// Token: 0x04005E94 RID: 24212
		public Color ColorTint = Color.White;

		// Token: 0x04005E95 RID: 24213
		public int Delay;

		// Token: 0x04005E96 RID: 24214
		protected float timeTolive;

		// Token: 0x04005E97 RID: 24215
		protected float timeSinceSpawn;

		// Token: 0x04005E98 RID: 24216
		protected bool fullbright = true;

		// Token: 0x04005E99 RID: 24217
		public int followPlayerIndex = -1;
	}
}
