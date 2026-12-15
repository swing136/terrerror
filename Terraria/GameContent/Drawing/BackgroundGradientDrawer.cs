using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008CC RID: 2252
	public class BackgroundGradientDrawer
	{
		// Token: 0x060045C1 RID: 17857 RVA: 0x006565C2 File Offset: 0x006547C2
		public BackgroundGradientDrawer(Color gradientColor, GetBackgroundDrawWeightMethod weightGetter, BackgroundArrayGetterMethod textureGetter, params int[] textureIndexesToCheck)
		{
			this._color = gradientColor;
			this._weightGetter = weightGetter;
			this._textureGetter = textureGetter;
			this._textureIndexesToCheck = textureIndexesToCheck;
		}

		// Token: 0x060045C2 RID: 17858 RVA: 0x006565E8 File Offset: 0x006547E8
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

		// Token: 0x060045C3 RID: 17859 RVA: 0x0065669C File Offset: 0x0065489C
		private static Rectangle GetGradientRect()
		{
			int num = 400;
			int y = Math.Max(0, (int)((Main.worldSurface * 16.0 - (double)Main.screenPosition.Y - 2400.0) * 0.10000000149011612)) - num;
			return new Rectangle(0, y, Main.screenWidth, Main.screenHeight + num);
		}

		// Token: 0x060045C4 RID: 17860 RVA: 0x006566FC File Offset: 0x006548FC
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

		// Token: 0x04006FEB RID: 28651
		private Color _color;

		// Token: 0x04006FEC RID: 28652
		private GetBackgroundDrawWeightMethod _weightGetter;

		// Token: 0x04006FED RID: 28653
		private BackgroundArrayGetterMethod _textureGetter;

		// Token: 0x04006FEE RID: 28654
		private int[] _textureIndexesToCheck;

		// Token: 0x04006FEF RID: 28655
		private static Asset<Texture2D> _sunflareGradientDitherTexture;
	}
}
