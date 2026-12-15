using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000886 RID: 2182
	public class UIImage : UIElement
	{
		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x060043D2 RID: 17362 RVA: 0x0064A52C File Offset: 0x0064872C
		public Asset<Texture2D> Texture
		{
			get
			{
				return this._texture;
			}
		}

		// Token: 0x060043D3 RID: 17363 RVA: 0x0064A534 File Offset: 0x00648734
		public UIImage()
		{
		}

		// Token: 0x060043D4 RID: 17364 RVA: 0x0064A56B File Offset: 0x0064876B
		public UIImage(Asset<Texture2D> texture)
		{
			this.SetImage(texture);
		}

		// Token: 0x060043D5 RID: 17365 RVA: 0x0064A5A9 File Offset: 0x006487A9
		public UIImage(Texture2D nonReloadingTexture)
		{
			this.SetImage(nonReloadingTexture);
		}

		// Token: 0x060043D6 RID: 17366 RVA: 0x0064A5E8 File Offset: 0x006487E8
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

		// Token: 0x060043D7 RID: 17367 RVA: 0x0064A644 File Offset: 0x00648844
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

		// Token: 0x060043D8 RID: 17368 RVA: 0x0064A6A0 File Offset: 0x006488A0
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

		// Token: 0x04006EEA RID: 28394
		private Asset<Texture2D> _texture;

		// Token: 0x04006EEB RID: 28395
		public float ImageScale = 1f;

		// Token: 0x04006EEC RID: 28396
		public float Rotation;

		// Token: 0x04006EED RID: 28397
		public bool ScaleToFit;

		// Token: 0x04006EEE RID: 28398
		public bool AllowResizingDimensions = true;

		// Token: 0x04006EEF RID: 28399
		public Color Color = Color.White;

		// Token: 0x04006EF0 RID: 28400
		public Vector2 NormalizedOrigin = Vector2.Zero;

		// Token: 0x04006EF1 RID: 28401
		public Rectangle? Frame;

		// Token: 0x04006EF2 RID: 28402
		public bool RemoveFloatingPointsFromDrawPosition;

		// Token: 0x04006EF3 RID: 28403
		public bool UseTextureSizeForOrigin = true;

		// Token: 0x04006EF4 RID: 28404
		private Texture2D _nonReloadingTexture;
	}
}
