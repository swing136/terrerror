using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004BC RID: 1212
	public class RandomizedFrameParticle : ABasicParticle
	{
		// Token: 0x06002DEF RID: 11759 RVA: 0x005AC72C File Offset: 0x005AA92C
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

		// Token: 0x06002DF0 RID: 11760 RVA: 0x005AC78B File Offset: 0x005AA98B
		public void SetTypeInfo(int animationFramesAmount, int gameFramesPerAnimationFrame, float timeToLive)
		{
			this._timeTolive = timeToLive;
			this.GameFramesPerAnimationFrame = gameFramesPerAnimationFrame;
			this.AnimationFramesAmount = animationFramesAmount;
			this.RandomizeFrame();
		}

		// Token: 0x06002DF1 RID: 11761 RVA: 0x005AC7A8 File Offset: 0x005AA9A8
		private void RandomizeFrame()
		{
			this._frame = this._texture.Frame(1, this.AnimationFramesAmount, 0, Main.rand.Next(this.AnimationFramesAmount), 0, 0);
			this._origin = this._frame.Size() / 2f;
		}

		// Token: 0x06002DF2 RID: 11762 RVA: 0x005AC7FC File Offset: 0x005AA9FC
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

		// Token: 0x06002DF3 RID: 11763 RVA: 0x005AC860 File Offset: 0x005AAA60
		public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
		{
			Color color = this.ColorTint * Utils.GetLerpValue(0f, this.FadeInNormalizedTime, this._timeSinceSpawn / this._timeTolive, true) * Utils.GetLerpValue(1f, this.FadeOutNormalizedTime, this._timeSinceSpawn / this._timeTolive, true);
			spritebatch.Draw(this._texture.Value, settings.AnchorPosition + this.LocalPosition, new Rectangle?(this._frame), color, this.Rotation, this._origin, this.Scale, SpriteEffects.None, 0f);
		}

		// Token: 0x04005E9F RID: 24223
		public float FadeInNormalizedTime;

		// Token: 0x04005EA0 RID: 24224
		public float FadeOutNormalizedTime = 1f;

		// Token: 0x04005EA1 RID: 24225
		public Color ColorTint = Color.White;

		// Token: 0x04005EA2 RID: 24226
		public int AnimationFramesAmount;

		// Token: 0x04005EA3 RID: 24227
		public int GameFramesPerAnimationFrame;

		// Token: 0x04005EA4 RID: 24228
		private float _timeTolive;

		// Token: 0x04005EA5 RID: 24229
		private float _timeSinceSpawn;

		// Token: 0x04005EA6 RID: 24230
		private int _gameFramesCounted;
	}
}
