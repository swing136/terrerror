using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.GameContent.Shaders
{
	// Token: 0x020005C5 RID: 1477
	public class SandstormShaderData : ScreenShaderData
	{
		// Token: 0x06003364 RID: 13156 RVA: 0x005D580F File Offset: 0x005D3A0F
		public SandstormShaderData(string passName) : base(passName)
		{
		}

		// Token: 0x06003365 RID: 13157 RVA: 0x005D5824 File Offset: 0x005D3A24
		public override void Update(GameTime gameTime)
		{
			Vector2 vector = new Vector2(-Main.windSpeedCurrent, -1f) * new Vector2(20f, 0.1f);
			vector.Normalize();
			vector *= new Vector2(2f, 0.2f);
			if (FocusHelper.UpdateVisualEffects)
			{
				this._texturePosition += vector * (float)gameTime.ElapsedGameTime.TotalSeconds;
			}
			this._texturePosition.X = this._texturePosition.X % 10f;
			this._texturePosition.Y = this._texturePosition.Y % 10f;
			base.UseDirection(vector);
			base.Update(gameTime);
		}

		// Token: 0x06003366 RID: 13158 RVA: 0x005D58D7 File Offset: 0x005D3AD7
		public override void Apply()
		{
			base.UseTargetPosition(this._texturePosition);
			base.Apply();
		}

		// Token: 0x040063AB RID: 25515
		private Vector2 _texturePosition = Vector2.Zero;
	}
}
