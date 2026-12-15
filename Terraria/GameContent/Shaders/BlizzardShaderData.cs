using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.GameContent.Shaders
{
	// Token: 0x020005C6 RID: 1478
	public class BlizzardShaderData : ScreenShaderData
	{
		// Token: 0x06003367 RID: 13159 RVA: 0x005D58EC File Offset: 0x005D3AEC
		public BlizzardShaderData(string passName) : base(passName)
		{
		}

		// Token: 0x06003368 RID: 13160 RVA: 0x005D590C File Offset: 0x005D3B0C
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

		// Token: 0x06003369 RID: 13161 RVA: 0x005D5A1B File Offset: 0x005D3C1B
		public override void Apply()
		{
			base.UseTargetPosition(this._texturePosition);
			base.Apply();
		}

		// Token: 0x040063AC RID: 25516
		private Vector2 _texturePosition = Vector2.Zero;

		// Token: 0x040063AD RID: 25517
		private float windSpeed = 0.1f;
	}
}
