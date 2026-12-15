using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004BB RID: 1211
	public class FlameParticle : ABasicParticle
	{
		// Token: 0x06002DE9 RID: 11753 RVA: 0x005AC52C File Offset: 0x005AA72C
		public override void FetchFromPool()
		{
			base.FetchFromPool();
			this.FadeOutNormalizedTime = 1f;
			this._timeTolive = 0f;
			this._timeSinceSpawn = 0f;
			this._indexOfPlayerWhoSpawnedThis = 0;
			this._packedShaderIndex = 0;
		}

		// Token: 0x06002DEA RID: 11754 RVA: 0x005AC563 File Offset: 0x005AA763
		public override void SetBasicInfo(Asset<Texture2D> textureAsset, Rectangle? frame, Vector2 initialVelocity, Vector2 initialLocalPosition)
		{
			base.SetBasicInfo(textureAsset, frame, initialVelocity, initialLocalPosition);
			this._origin = new Vector2((float)(this._frame.Width / 2), (float)(this._frame.Height - 2));
		}

		// Token: 0x06002DEB RID: 11755 RVA: 0x005AC597 File Offset: 0x005AA797
		public void SetTypeInfo(float timeToLive, int indexOfPlayerWhoSpawnedIt, int packedShaderIndex)
		{
			this._timeTolive = timeToLive;
			this._indexOfPlayerWhoSpawnedThis = indexOfPlayerWhoSpawnedIt;
			this._packedShaderIndex = packedShaderIndex;
		}

		// Token: 0x06002DEC RID: 11756 RVA: 0x005AC5AE File Offset: 0x005AA7AE
		public override void Update(ref ParticleRendererSettings settings)
		{
			base.Update(ref settings);
			this._timeSinceSpawn += 1f;
			if (this._timeSinceSpawn >= this._timeTolive)
			{
				base.ShouldBeRemovedFromRenderer = true;
			}
		}

		// Token: 0x06002DED RID: 11757 RVA: 0x005AC5E0 File Offset: 0x005AA7E0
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

		// Token: 0x04005E9A RID: 24218
		public float FadeOutNormalizedTime = 1f;

		// Token: 0x04005E9B RID: 24219
		private float _timeTolive;

		// Token: 0x04005E9C RID: 24220
		private float _timeSinceSpawn;

		// Token: 0x04005E9D RID: 24221
		private int _indexOfPlayerWhoSpawnedThis;

		// Token: 0x04005E9E RID: 24222
		private int _packedShaderIndex;
	}
}
