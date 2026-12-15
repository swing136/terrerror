using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000688 RID: 1672
	public class UISlicedImage : UIElement
	{
		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06003AC6 RID: 15046 RVA: 0x00614A6E File Offset: 0x00612C6E
		// (set) Token: 0x06003AC7 RID: 15047 RVA: 0x00614A76 File Offset: 0x00612C76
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

		// Token: 0x06003AC8 RID: 15048 RVA: 0x00614A80 File Offset: 0x00612C80
		public UISlicedImage(Asset<Texture2D> texture)
		{
			this._texture = texture;
			this.Width.Set((float)this._texture.Width(), 0f);
			this.Height.Set((float)this._texture.Height(), 0f);
		}

		// Token: 0x06003AC9 RID: 15049 RVA: 0x00614AD2 File Offset: 0x00612CD2
		public void SetImage(Asset<Texture2D> texture)
		{
			this._texture = texture;
		}

		// Token: 0x06003ACA RID: 15050 RVA: 0x00614ADC File Offset: 0x00612CDC
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			Utils.DrawSplicedPanel(spriteBatch, this._texture.Value, (int)dimensions.X, (int)dimensions.Y, (int)dimensions.Width, (int)dimensions.Height, this._leftSliceDepth, this._rightSliceDepth, this._topSliceDepth, this._bottomSliceDepth, this._color);
		}

		// Token: 0x06003ACB RID: 15051 RVA: 0x00614B3B File Offset: 0x00612D3B
		public void SetSliceDepths(int top, int bottom, int left, int right)
		{
			this._leftSliceDepth = left;
			this._rightSliceDepth = right;
			this._topSliceDepth = top;
			this._bottomSliceDepth = bottom;
		}

		// Token: 0x06003ACC RID: 15052 RVA: 0x00614B5A File Offset: 0x00612D5A
		public void SetSliceDepths(int fluff)
		{
			this._leftSliceDepth = fluff;
			this._rightSliceDepth = fluff;
			this._topSliceDepth = fluff;
			this._bottomSliceDepth = fluff;
		}

		// Token: 0x04006997 RID: 27031
		private Asset<Texture2D> _texture;

		// Token: 0x04006998 RID: 27032
		private Color _color;

		// Token: 0x04006999 RID: 27033
		private int _leftSliceDepth;

		// Token: 0x0400699A RID: 27034
		private int _rightSliceDepth;

		// Token: 0x0400699B RID: 27035
		private int _topSliceDepth;

		// Token: 0x0400699C RID: 27036
		private int _bottomSliceDepth;
	}
}
