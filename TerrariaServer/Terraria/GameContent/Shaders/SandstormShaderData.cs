using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.GameContent.Shaders
{
	// Token: 0x020006F7 RID: 1783
	public class SandstormShaderData : ScreenShaderData
	{
		// Token: 0x06003DA8 RID: 15784 RVA: 0x00628B9C File Offset: 0x00626D9C
		public SandstormShaderData(string passName) : base(passName)
		{
		}

		// Token: 0x06003DA9 RID: 15785 RVA: 0x00628BB0 File Offset: 0x00626DB0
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

		// Token: 0x06003DAA RID: 15786 RVA: 0x00628C63 File Offset: 0x00626E63
		public override void Apply()
		{
			base.UseTargetPosition(this._texturePosition);
			base.Apply();
		}

		// Token: 0x04006B70 RID: 27504
		private Vector2 _texturePosition = Vector2.Zero;
	}
}
