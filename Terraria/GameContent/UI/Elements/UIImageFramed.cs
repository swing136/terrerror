using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000888 RID: 2184
	public class UIImageFramed : UIElement, IColorable
	{
		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x060043E0 RID: 17376 RVA: 0x0064A9B2 File Offset: 0x00648BB2
		// (set) Token: 0x060043E1 RID: 17377 RVA: 0x0064A9BA File Offset: 0x00648BBA
		public Color Color { get; set; }

		// Token: 0x060043E2 RID: 17378 RVA: 0x0064A9C4 File Offset: 0x00648BC4
		public UIImageFramed(Asset<Texture2D> texture, Rectangle frame)
		{
			this._texture = texture;
			this._frame = frame;
			this.Width.Set((float)this._frame.Width, 0f);
			this.Height.Set((float)this._frame.Height, 0f);
			this.Color = Color.White;
		}

		// Token: 0x060043E3 RID: 17379 RVA: 0x0064AA28 File Offset: 0x00648C28
		public void SetImage(Asset<Texture2D> texture, Rectangle frame)
		{
			this._texture = texture;
			this._frame = frame;
			this.Width.Set((float)this._frame.Width, 0f);
			this.Height.Set((float)this._frame.Height, 0f);
		}

		// Token: 0x060043E4 RID: 17380 RVA: 0x0064AA7C File Offset: 0x00648C7C
		public void SetFrame(Rectangle frame)
		{
			this._frame = frame;
			this.Width.Set((float)this._frame.Width, 0f);
			this.Height.Set((float)this._frame.Height, 0f);
		}

		// Token: 0x060043E5 RID: 17381 RVA: 0x0064AAC8 File Offset: 0x00648CC8
		public void SetFrame(int frameCountHorizontal, int frameCountVertical, int frameX, int frameY, int sizeOffsetX, int sizeOffsetY)
		{
			this.SetFrame(this._texture.Frame(frameCountHorizontal, frameCountVertical, frameX, frameY, 0, 0).OffsetSize(sizeOffsetX, sizeOffsetY));
		}

		// Token: 0x060043E6 RID: 17382 RVA: 0x0064AAEC File Offset: 0x00648CEC
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			spriteBatch.Draw(this._texture.Value, dimensions.Position(), new Rectangle?(this._frame), this.Color);
		}

		// Token: 0x04006EFD RID: 28413
		private Asset<Texture2D> _texture;

		// Token: 0x04006EFE RID: 28414
		private Rectangle _frame;
	}
}
