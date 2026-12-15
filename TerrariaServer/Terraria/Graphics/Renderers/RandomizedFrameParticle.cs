using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004A9 RID: 1193
	public class RandomizedFrameParticle : ABasicParticle
	{
		// Token: 0x06002C75 RID: 11381 RVA: 0x0059FC38 File Offset: 0x0059DE38
		public override void FetchFromPool()
		{
			base.FetchFromPool();
			this.FadeInNormalizedTime = 0f;
			this.FadeOutNormalizedTime = 1f;
			this.ColorTint = Color.White;
			this.AnimationFramesAmount = 0;
			this.GameFramesPerAnimationFrame = 0;
			this._timeTolive = 0f;
			this._timeSinceSpawn = 0f;
			this._gameFramesCounted = 0;
		}

		// Token: 0x06002C76 RID: 11382 RVA: 0x0059FC97 File Offset: 0x0059DE97
		public void SetTypeInfo(int animationFramesAmount, int gameFramesPerAnimationFrame, float timeToLive)
		{
			this._timeTolive = timeToLive;
			this.GameFramesPerAnimationFrame = gameFramesPerAnimationFrame;
			this.AnimationFramesAmount = animationFramesAmount;
			this.RandomizeFrame();
		}

		// Token: 0x06002C77 RID: 11383 RVA: 0x0059FCB4 File Offset: 0x0059DEB4
		private void RandomizeFrame()
		{
			this._frame = this._texture.Frame(1, this.AnimationFramesAmount, 0, Main.rand.Next(this.AnimationFramesAmount), 0, 0);
			this._origin = this._frame.Size() / 2f;
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x0059FD08 File Offset: 0x0059DF08
		public override void Update(ref ParticleRendererSettings settings)
		{
			base.Update(ref settings);
			this._timeSinceSpawn += 1f;
			if (this._timeSinceSpawn >= this._timeTolive)
			{
				base.ShouldBeRemovedFromRenderer = true;
			}
			int num = this._gameFramesCounted + 1;
			this._gameFramesCounted = num;
			if (num >= this.GameFramesPerAnimationFrame)
			{
				this._gameFramesCounted = 0;
				this.RandomizeFrame();
			}
		}

		// Token: 0x06002C79 RID: 11385 RVA: 0x0059FD6C File Offset: 0x0059DF6C
		public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
		{
			Color color = this.ColorTint * Utils.GetLerpValue(0f, this.FadeInNormalizedTime, this._timeSinceSpawn / this._timeTolive, true) * Utils.GetLerpValue(1f, this.FadeOutNormalizedTime, this._timeSinceSpawn / this._timeTolive, true);
			spritebatch.Draw(this._texture.Value, settings.AnchorPosition + this.LocalPosition, new Rectangle?(this._frame), color, this.Rotation, this._origin, this.Scale, SpriteEffects.None, 0f);
		}

		// Token: 0x04005D9A RID: 23962
		public float FadeInNormalizedTime;

		// Token: 0x04005D9B RID: 23963
		public float FadeOutNormalizedTime = 1f;

		// Token: 0x04005D9C RID: 23964
		public Color ColorTint = Color.White;

		// Token: 0x04005D9D RID: 23965
		public int AnimationFramesAmount;

		// Token: 0x04005D9E RID: 23966
		public int GameFramesPerAnimationFrame;

		// Token: 0x04005D9F RID: 23967
		private float _timeTolive;

		// Token: 0x04005DA0 RID: 23968
		private float _timeSinceSpawn;

		// Token: 0x04005DA1 RID: 23969
		private int _gameFramesCounted;
	}
}
