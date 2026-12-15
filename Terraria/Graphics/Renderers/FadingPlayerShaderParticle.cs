using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004B9 RID: 1209
	public class FadingPlayerShaderParticle : FadingParticle
	{
		// Token: 0x06002DE0 RID: 11744 RVA: 0x005AC1DB File Offset: 0x005AA3DB
		public override void FetchFromPool()
		{
			base.FetchFromPool();
			this._player = null;
			this._shader = 0;
		}

		// Token: 0x06002DE1 RID: 11745 RVA: 0x005AC1F1 File Offset: 0x005AA3F1
		public void SetTypeInfo(float timeToLive, Player player, int shader, bool fullbright = true)
		{
			base.SetTypeInfo(timeToLive, fullbright);
			this._player = player;
			this._shader = shader;
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x005AC20C File Offset: 0x005AA40C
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

		// Token: 0x04005E90 RID: 24208
		private Player _player;

		// Token: 0x04005E91 RID: 24209
		private int _shader;
	}
}
