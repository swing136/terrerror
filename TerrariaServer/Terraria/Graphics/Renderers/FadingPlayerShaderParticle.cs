using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004A6 RID: 1190
	public class FadingPlayerShaderParticle : FadingParticle
	{
		// Token: 0x06002C66 RID: 11366 RVA: 0x0059F6E7 File Offset: 0x0059D8E7
		public override void FetchFromPool()
		{
			base.FetchFromPool();
			this._player = null;
			this._shader = 0;
		}

		// Token: 0x06002C67 RID: 11367 RVA: 0x0059F6FD File Offset: 0x0059D8FD
		public void SetTypeInfo(float timeToLive, Player player, int shader, bool fullbright = true)
		{
			base.SetTypeInfo(timeToLive, fullbright);
			this._player = player;
			this._shader = shader;
		}

		// Token: 0x06002C68 RID: 11368 RVA: 0x0059F718 File Offset: 0x0059D918
		public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
		{
			if (this._player == null || this._shader == 0)
			{
				base.Draw(ref settings, spritebatch);
				return;
			}
			Effect pixelShader = Main.pixelShader;
			Color color = (this.fullbright ? this.ColorTint : this.ColorTint.MultiplyRGB(Lighting.GetColor(this.LocalPosition.ToTileCoordinates()))) * Utils.GetLerpValue(0f, this.FadeInNormalizedTime, this.timeSinceSpawn / this.timeTolive, true) * Utils.GetLerpValue(1f, this.FadeOutNormalizedTime, this.timeSinceSpawn / this.timeTolive, true);
			DrawData drawData = default(DrawData);
			drawData.texture = this._texture.Value;
			drawData.sourceRect = new Rectangle?(this._texture.Frame(1, 1, 0, 0, 0, 0));
			drawData.shader = this._shader;
			PlayerDrawHelper.SetShaderForData(this._player, this._shader, ref drawData);
			spritebatch.Draw(this._texture.Value, settings.AnchorPosition + this.LocalPosition, new Rectangle?(this._frame), color, this.Rotation, this._origin, this.Scale, SpriteEffects.None, 0f);
			pixelShader.CurrentTechnique.Passes[0].Apply();
		}

		// Token: 0x04005D8B RID: 23947
		private Player _player;

		// Token: 0x04005D8C RID: 23948
		private int _shader;
	}
}
