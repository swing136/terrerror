using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004A7 RID: 1191
	public class FadingParticle : ABasicParticle
	{
		// Token: 0x06002C6A RID: 11370 RVA: 0x0059F868 File Offset: 0x0059DA68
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

		// Token: 0x06002C6B RID: 11371 RVA: 0x0059F8C0 File Offset: 0x0059DAC0
		public void SetTypeInfo(float timeToLive, bool fullbright = true)
		{
			this.timeTolive = timeToLive;
			this.fullbright = fullbright;
		}

		// Token: 0x06002C6C RID: 11372 RVA: 0x0059F8D0 File Offset: 0x0059DAD0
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

		// Token: 0x06002C6D RID: 11373 RVA: 0x0059F924 File Offset: 0x0059DB24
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

		// Token: 0x04005D8D RID: 23949
		public float FadeInNormalizedTime;

		// Token: 0x04005D8E RID: 23950
		public float FadeOutNormalizedTime = 1f;

		// Token: 0x04005D8F RID: 23951
		public Color ColorTint = Color.White;

		// Token: 0x04005D90 RID: 23952
		public int Delay;

		// Token: 0x04005D91 RID: 23953
		protected float timeTolive;

		// Token: 0x04005D92 RID: 23954
		protected float timeSinceSpawn;

		// Token: 0x04005D93 RID: 23955
		protected bool fullbright = true;

		// Token: 0x04005D94 RID: 23956
		public int followPlayerIndex = -1;
	}
}
