using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200086F RID: 2159
	public class UISlicedImage : UIElement
	{
		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06004344 RID: 17220 RVA: 0x00645036 File Offset: 0x00643236
		// (set) Token: 0x06004345 RID: 17221 RVA: 0x0064503E File Offset: 0x0064323E
		public Color Color
		{
			get
			{
				return this._color;
			}
			set
			{
				this._color = value;
			}
		}

		// Token: 0x06004346 RID: 17222 RVA: 0x00645048 File Offset: 0x00643248
		public UISlicedImage(Asset<Texture2D> texture)
		{
			this._texture = texture;
			this.Width.Set((float)this._texture.Width(), 0f);
			this.Height.Set((float)this._texture.Height(), 0f);
		}

		// Token: 0x06004347 RID: 17223 RVA: 0x0064509A File Offset: 0x0064329A
		public void SetImage(Asset<Texture2D> texture)
		{
			this._texture = texture;
		}

		// Token: 0x06004348 RID: 17224 RVA: 0x006450A4 File Offset: 0x006432A4
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			Utils.DrawSplicedPanel(spriteBatch, this._texture.Value, (int)dimensions.X, (int)dimensions.Y, (int)dimensions.Width, (int)dimensions.Height, this._leftSliceDepth, this._rightSliceDepth, this._topSliceDepth, this._bottomSliceDepth, this._color);
		}

		// Token: 0x06004349 RID: 17225 RVA: 0x00645103 File Offset: 0x00643303
		public void SetSliceDepths(int top, int bottom, int left, int right)
		{
			this._leftSliceDepth = left;
			this._rightSliceDepth = right;
			this._topSliceDepth = top;
			this._bottomSliceDepth = bottom;
		}

		// Token: 0x0600434A RID: 17226 RVA: 0x00645122 File Offset: 0x00643322
		public void SetSliceDepths(int fluff)
		{
			this._leftSliceDepth = fluff;
			this._rightSliceDepth = fluff;
			this._topSliceDepth = fluff;
			this._bottomSliceDepth = fluff;
		}

		// Token: 0x04006E5C RID: 28252
		private Asset<Texture2D> _texture;

		// Token: 0x04006E5D RID: 28253
		private Color _color;

		// Token: 0x04006E5E RID: 28254
		private int _leftSliceDepth;

		// Token: 0x04006E5F RID: 28255
		private int _rightSliceDepth;

		// Token: 0x04006E60 RID: 28256
		private int _topSliceDepth;

		// Token: 0x04006E61 RID: 28257
		private int _bottomSliceDepth;
	}
}
