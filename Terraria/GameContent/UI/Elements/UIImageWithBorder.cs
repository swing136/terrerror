using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000840 RID: 2112
	public class UIImageWithBorder : UIImage
	{
		// Token: 0x0600420C RID: 16908 RVA: 0x0063CF84 File Offset: 0x0063B184
		public UIImageWithBorder(Asset<Texture2D> texture, Asset<Texture2D> borderTexture) : base(texture)
		{
			this.SetBorder(borderTexture);
		}

		// Token: 0x0600420D RID: 16909 RVA: 0x0063CF94 File Offset: 0x0063B194
		public UIImageWithBorder(Texture2D nonReloadingTexture, Texture2D nonReloadingBorderTexture) : base(nonReloadingTexture)
		{
			this.SetBorder(nonReloadingBorderTexture);
		}

		// Token: 0x0600420E RID: 16910 RVA: 0x0063CFA4 File Offset: 0x0063B1A4
		public void SetBorder(Asset<Texture2D> texture)
		{
			this._borderTexture = texture;
			this._nonReloadingBorderTexture = null;
			this.Width.Set((float)this._borderTexture.Width(), 0f);
			this.Height.Set((float)this._borderTexture.Height(), 0f);
		}

		// Token: 0x0600420F RID: 16911 RVA: 0x0063CFF8 File Offset: 0x0063B1F8
		public void SetBorder(Texture2D nonReloadingTexture)
		{
			this._borderTexture = null;
			this._nonReloadingBorderTexture = nonReloadingTexture;
			this.Width.Set((float)this._nonReloadingBorderTexture.Width, 0f);
			this.Height.Set((float)this._nonReloadingBorderTexture.Height, 0f);
		}

		// Token: 0x06004210 RID: 16912 RVA: 0x0063D04C File Offset: 0x0063B24C
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			base.DrawSelf(spriteBatch);
			CalculatedStyle dimensions = base.GetDimensions();
			Texture2D texture2D = null;
			if (this._borderTexture != null)
			{
				texture2D = this._borderTexture.Value;
			}
			if (this._nonReloadingBorderTexture != null)
			{
				texture2D = this._nonReloadingBorderTexture;
			}
			if (this.ScaleToFit)
			{
				spriteBatch.Draw(texture2D, dimensions.ToRectangle(), this.Color);
				return;
			}
			Vector2 vector = texture2D.Size();
			Vector2 vector2 = dimensions.Position() + vector * (1f - this.ImageScale) / 2f + vector * this.NormalizedOrigin;
			if (this.RemoveFloatingPointsFromDrawPosition)
			{
				vector2 = vector2.Floor();
			}
			spriteBatch.Draw(texture2D, vector2, null, this.Color, this.Rotation, vector * this.NormalizedOrigin, this.ImageScale, SpriteEffects.None, 0f);
		}

		// Token: 0x04006D51 RID: 27985
		private Asset<Texture2D> _borderTexture;

		// Token: 0x04006D52 RID: 27986
		private Texture2D _nonReloadingBorderTexture;
	}
}
