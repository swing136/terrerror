using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x020006B6 RID: 1718
	public class UIToggleImage : UIElement
	{
		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06003C0D RID: 15373 RVA: 0x0061E115 File Offset: 0x0061C315
		public bool IsOn
		{
			get
			{
				return this._isOn;
			}
		}

		// Token: 0x06003C0E RID: 15374 RVA: 0x0061E120 File Offset: 0x0061C320
		public UIToggleImage(Asset<Texture2D> texture, int width, int height, Point onTextureOffset, Point offTextureOffset)
		{
			this._onTexture = texture;
			this._offTexture = texture;
			this._offTextureOffset = offTextureOffset;
			this._onTextureOffset = onTextureOffset;
			this._drawWidth = width;
			this._drawHeight = height;
			this.Width.Set((float)width, 0f);
			this.Height.Set((float)height, 0f);
		}

		// Token: 0x06003C0F RID: 15375 RVA: 0x0061E19C File Offset: 0x0061C39C
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			Texture2D value;
			Point point;
			if (this._isOn)
			{
				value = this._onTexture.Value;
				point = this._onTextureOffset;
			}
			else
			{
				value = this._offTexture.Value;
				point = this._offTextureOffset;
			}
			Color color = base.IsMouseHovering ? Color.White : Color.Silver;
			spriteBatch.Draw(value, new Rectangle((int)dimensions.X, (int)dimensions.Y, this._drawWidth, this._drawHeight), new Rectangle?(new Rectangle(point.X, point.Y, this._drawWidth, this._drawHeight)), color);
		}

		// Token: 0x06003C10 RID: 15376 RVA: 0x0061E23E File Offset: 0x0061C43E
		public override void LeftClick(UIMouseEvent evt)
		{
			this.Toggle();
			base.LeftClick(evt);
		}

		// Token: 0x06003C11 RID: 15377 RVA: 0x0061E24D File Offset: 0x0061C44D
		public void SetState(bool value)
		{
			this._isOn = value;
		}

		// Token: 0x06003C12 RID: 15378 RVA: 0x0061E256 File Offset: 0x0061C456
		public void Toggle()
		{
			this._isOn = !this._isOn;
		}

		// Token: 0x04006AAE RID: 27310
		private Asset<Texture2D> _onTexture;

		// Token: 0x04006AAF RID: 27311
		private Asset<Texture2D> _offTexture;

		// Token: 0x04006AB0 RID: 27312
		private int _drawWidth;

		// Token: 0x04006AB1 RID: 27313
		private int _drawHeight;

		// Token: 0x04006AB2 RID: 27314
		private Point _onTextureOffset = Point.Zero;

		// Token: 0x04006AB3 RID: 27315
		private Point _offTextureOffset = Point.Zero;

		// Token: 0x04006AB4 RID: 27316
		private bool _isOn;
	}
}
