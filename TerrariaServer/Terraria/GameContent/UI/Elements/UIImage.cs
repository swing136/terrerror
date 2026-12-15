using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x020006A8 RID: 1704
	public class UIImage : UIElement
	{
		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06003B9C RID: 15260 RVA: 0x0061C41D File Offset: 0x0061A61D
		public Asset<Texture2D> Texture
		{
			get
			{
				return this._texture;
			}
		}

		// Token: 0x06003B9D RID: 15261 RVA: 0x0061C425 File Offset: 0x0061A625
		public UIImage()
		{
		}

		// Token: 0x06003B9E RID: 15262 RVA: 0x0061C45C File Offset: 0x0061A65C
		public UIImage(Asset<Texture2D> texture)
		{
			this.SetImage(texture);
		}

		// Token: 0x06003B9F RID: 15263 RVA: 0x0061C49A File Offset: 0x0061A69A
		public UIImage(Texture2D nonReloadingTexture)
		{
			this.SetImage(nonReloadingTexture);
		}

		// Token: 0x06003BA0 RID: 15264 RVA: 0x0061C4D8 File Offset: 0x0061A6D8
		public void SetImage(Asset<Texture2D> texture)
		{
			this._texture = texture;
			this._nonReloadingTexture = null;
			if (this.AllowResizingDimensions)
			{
				this.Width.Set((float)this._texture.Width(), 0f);
				this.Height.Set((float)this._texture.Height(), 0f);
			}
		}

		// Token: 0x06003BA1 RID: 15265 RVA: 0x0061C534 File Offset: 0x0061A734
		public void SetImage(Texture2D nonReloadingTexture)
		{
			this._texture = null;
			this._nonReloadingTexture = nonReloadingTexture;
			if (this.AllowResizingDimensions)
			{
				this.Width.Set((float)this._nonReloadingTexture.Width, 0f);
				this.Height.Set((float)this._nonReloadingTexture.Height, 0f);
			}
		}

		// Token: 0x06003BA2 RID: 15266 RVA: 0x0061C590 File Offset: 0x0061A790
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			Texture2D texture2D = null;
			if (this._texture != null)
			{
				texture2D = this._texture.Value;
			}
			if (this._nonReloadingTexture != null)
			{
				texture2D = this._nonReloadingTexture;
			}
			if (texture2D == null)
			{
				return;
			}
			if (this.ScaleToFit)
			{
				spriteBatch.Draw(texture2D, dimensions.ToRectangle(), this.Frame, this.Color);
				return;
			}
			Vector2 vector = texture2D.Size();
			Vector2 vector2 = new Vector2(dimensions.Width, dimensions.Height);
			if (this.UseTextureSizeForOrigin)
			{
				vector2 = vector;
			}
			Vector2 vector3 = dimensions.Position() + vector2 * (1f - this.ImageScale) / 2f + vector2 * this.NormalizedOrigin;
			if (this.RemoveFloatingPointsFromDrawPosition)
			{
				vector3 = vector3.Floor();
			}
			spriteBatch.Draw(texture2D, vector3, this.Frame, this.Color, this.Rotation, vector * this.NormalizedOrigin, this.ImageScale, SpriteEffects.None, 0f);
		}

		// Token: 0x04006A65 RID: 27237
		private Asset<Texture2D> _texture;

		// Token: 0x04006A66 RID: 27238
		public float ImageScale = 1f;

		// Token: 0x04006A67 RID: 27239
		public float Rotation;

		// Token: 0x04006A68 RID: 27240
		public bool ScaleToFit;

		// Token: 0x04006A69 RID: 27241
		public bool AllowResizingDimensions = true;

		// Token: 0x04006A6A RID: 27242
		public Color Color = Color.White;

		// Token: 0x04006A6B RID: 27243
		public Vector2 NormalizedOrigin = Vector2.Zero;

		// Token: 0x04006A6C RID: 27244
		public Rectangle? Frame;

		// Token: 0x04006A6D RID: 27245
		public bool RemoveFloatingPointsFromDrawPosition;

		// Token: 0x04006A6E RID: 27246
		public bool UseTextureSizeForOrigin = true;

		// Token: 0x04006A6F RID: 27247
		private Texture2D _nonReloadingTexture;
	}
}
