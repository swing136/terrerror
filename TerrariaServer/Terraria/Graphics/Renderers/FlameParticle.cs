using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004A8 RID: 1192
	public class FlameParticle : ABasicParticle
	{
		// Token: 0x06002C6F RID: 11375 RVA: 0x0059FA38 File Offset: 0x0059DC38
		public override void FetchFromPool()
		{
			base.FetchFromPool();
			this.FadeOutNormalizedTime = 1f;
			this._timeTolive = 0f;
			this._timeSinceSpawn = 0f;
			this._indexOfPlayerWhoSpawnedThis = 0;
			this._packedShaderIndex = 0;
		}

		// Token: 0x06002C70 RID: 11376 RVA: 0x0059FA6F File Offset: 0x0059DC6F
		public override void SetBasicInfo(Asset<Texture2D> textureAsset, Rectangle? frame, Vector2 initialVelocity, Vector2 initialLocalPosition)
		{
			base.SetBasicInfo(textureAsset, frame, initialVelocity, initialLocalPosition);
			this._origin = new Vector2((float)(this._frame.Width / 2), (float)(this._frame.Height - 2));
		}

		// Token: 0x06002C71 RID: 11377 RVA: 0x0059FAA3 File Offset: 0x0059DCA3
		public void SetTypeInfo(float timeToLive, int indexOfPlayerWhoSpawnedIt, int packedShaderIndex)
		{
			this._timeTolive = timeToLive;
			this._indexOfPlayerWhoSpawnedThis = indexOfPlayerWhoSpawnedIt;
			this._packedShaderIndex = packedShaderIndex;
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x0059FABA File Offset: 0x0059DCBA
		public override void Update(ref ParticleRendererSettings settings)
		{
			base.Update(ref settings);
			this._timeSinceSpawn += 1f;
			if (this._timeSinceSpawn >= this._timeTolive)
			{
				base.ShouldBeRemovedFromRenderer = true;
			}
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x0059FAEC File Offset: 0x0059DCEC
		public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
		{
			Color color = new Color(120, 120, 120, 60) * Utils.GetLerpValue(1f, this.FadeOutNormalizedTime, this._timeSinceSpawn / this._timeTolive, true);
			Vector2 value = settings.AnchorPosition + this.LocalPosition;
			ulong num = Main.TileFrameSeed ^ ((ulong)this.LocalPosition.X << 32 | (ulong)((uint)this.LocalPosition.Y));
			Player player = Main.player[this._indexOfPlayerWhoSpawnedThis];
			for (int i = 0; i < 4; i++)
			{
				Vector2 value2 = new Vector2((float)Utils.RandomInt(ref num, -2, 3), (float)Utils.RandomInt(ref num, -2, 3));
				DrawData drawData = new DrawData(this._texture.Value, value + value2 * this.Scale, new Rectangle?(this._frame), color, this.Rotation, this._origin, this.Scale, SpriteEffects.None, 0f)
				{
					shader = this._packedShaderIndex
				};
				PlayerDrawHelper.SetShaderForData(player, 0, ref drawData);
				drawData.Draw(spritebatch);
			}
			Main.pixelShader.CurrentTechnique.Passes[0].Apply();
		}

		// Token: 0x04005D95 RID: 23957
		public float FadeOutNormalizedTime = 1f;

		// Token: 0x04005D96 RID: 23958
		private float _timeTolive;

		// Token: 0x04005D97 RID: 23959
		private float _timeSinceSpawn;

		// Token: 0x04005D98 RID: 23960
		private int _indexOfPlayerWhoSpawnedThis;

		// Token: 0x04005D99 RID: 23961
		private int _packedShaderIndex;
	}
}
