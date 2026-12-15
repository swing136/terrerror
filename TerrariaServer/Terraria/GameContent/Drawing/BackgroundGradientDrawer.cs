using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008F6 RID: 2294
	public class BackgroundGradientDrawer
	{
		// Token: 0x060046AD RID: 18093 RVA: 0x00674C52 File Offset: 0x00672E52
		public BackgroundGradientDrawer(Color gradientColor, GetBackgroundDrawWeightMethod weightGetter, BackgroundArrayGetterMethod textureGetter, params int[] textureIndexesToCheck)
		{
			this._color = gradientColor;
			this._weightGetter = weightGetter;
			this._textureGetter = textureGetter;
			this._textureIndexesToCheck = textureIndexesToCheck;
		}

		// Token: 0x060046AE RID: 18094 RVA: 0x00674C78 File Offset: 0x00672E78
		public void Draw()
		{
			if (!Main.BackgroundEnabled)
			{
				return;
			}
			float num = this._weightGetter();
			if (num <= 0f)
			{
				return;
			}
			if (!this.ShouldDrawForTextures())
			{
				return;
			}
			if (!Main.ShouldDrawSurfaceBackground())
			{
				return;
			}
			if (BackgroundGradientDrawer._sunflareGradientDitherTexture == null)
			{
				BackgroundGradientDrawer._sunflareGradientDitherTexture = Main.Assets.Request<Texture2D>("Images/Misc/Sunflare/colorgradientdither", 1);
			}
			SpriteBatch spriteBatch = Main.spriteBatch;
			Color value = new Color(this._color.ToVector3() * Main.ColorOfSurfaceBackgroundsBase.ToVector3());
			spriteBatch.Draw(BackgroundGradientDrawer._sunflareGradientDitherTexture.Value, BackgroundGradientDrawer.GetGradientRect(), null, value * num, 0f, Vector2.Zero, SpriteEffects.None, 0f);
		}

		// Token: 0x060046AF RID: 18095 RVA: 0x00674D2C File Offset: 0x00672F2C
		private static Rectangle GetGradientRect()
		{
			int num = 400;
			int y = Math.Max(0, (int)((Main.worldSurface * 16.0 - (double)Main.screenPosition.Y - 2400.0) * 0.10000000149011612)) - num;
			return new Rectangle(0, y, Main.screenWidth, Main.screenHeight + num);
		}

		// Token: 0x060046B0 RID: 18096 RVA: 0x00674D8C File Offset: 0x00672F8C
		private bool ShouldDrawForTextures()
		{
			IEnumerable<int> enumerable = this._textureGetter();
			foreach (int num in this._textureIndexesToCheck)
			{
				foreach (int num2 in enumerable)
				{
					if (num == num2)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0400712E RID: 28974
		private Color _color;

		// Token: 0x0400712F RID: 28975
		private GetBackgroundDrawWeightMethod _weightGetter;

		// Token: 0x04007130 RID: 28976
		private BackgroundArrayGetterMethod _textureGetter;

		// Token: 0x04007131 RID: 28977
		private int[] _textureIndexesToCheck;

		// Token: 0x04007132 RID: 28978
		private static Asset<Texture2D> _sunflareGradientDitherTexture;
	}
}
