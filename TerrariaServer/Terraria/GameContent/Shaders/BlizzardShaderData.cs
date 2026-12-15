using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.GameContent.Shaders
{
	// Token: 0x020006F6 RID: 1782
	public class BlizzardShaderData : ScreenShaderData
	{
		// Token: 0x06003DA5 RID: 15781 RVA: 0x00628A57 File Offset: 0x00626C57
		public BlizzardShaderData(string passName) : base(passName)
		{
		}

		// Token: 0x06003DA6 RID: 15782 RVA: 0x00628A78 File Offset: 0x00626C78
		public override void Update(GameTime gameTime)
		{
			float num = Main.windSpeedCurrent;
			if (num >= 0f && num <= 0.1f)
			{
				num = 0.1f;
			}
			else if (num <= 0f && num >= -0.1f)
			{
				num = -0.1f;
			}
			this.windSpeed = num * 0.05f + this.windSpeed * 0.95f;
			Vector2 vector = new Vector2(-this.windSpeed, -1f) * new Vector2(10f, 2f);
			vector.Normalize();
			vector *= new Vector2(0.8f, 0.6f);
			if (FocusHelper.UpdateVisualEffects)
			{
				this._texturePosition += vector * (float)gameTime.ElapsedGameTime.TotalSeconds;
			}
			this._texturePosition.X = this._texturePosition.X % 10f;
			this._texturePosition.Y = this._texturePosition.Y % 10f;
			base.UseDirection(vector);
			base.UseTargetPosition(this._texturePosition);
			base.Update(gameTime);
		}

		// Token: 0x06003DA7 RID: 15783 RVA: 0x00628B87 File Offset: 0x00626D87
		public override void Apply()
		{
			base.UseTargetPosition(this._texturePosition);
			base.Apply();
		}

		// Token: 0x04006B6E RID: 27502
		private Vector2 _texturePosition = Vector2.Zero;

		// Token: 0x04006B6F RID: 27503
		private float windSpeed = 0.1f;
	}
}
