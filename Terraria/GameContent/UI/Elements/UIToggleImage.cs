using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000892 RID: 2194
	public class UIToggleImage : UIElement
	{
		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x0600443E RID: 17470 RVA: 0x0064C111 File Offset: 0x0064A311
		public bool IsOn
		{
			get
			{
				return this._isOn;
			}
		}

		// Token: 0x0600443F RID: 17471 RVA: 0x0064C11C File Offset: 0x0064A31C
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

		// Token: 0x06004440 RID: 17472 RVA: 0x0064C198 File Offset: 0x0064A398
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

		// Token: 0x06004441 RID: 17473 RVA: 0x0064C23A File Offset: 0x0064A43A
		public override void LeftClick(UIMouseEvent evt)
		{
			this.Toggle();
			base.LeftClick(evt);
		}

		// Token: 0x06004442 RID: 17474 RVA: 0x0064C249 File Offset: 0x0064A449
		public void SetState(bool value)
		{
			this._isOn = value;
		}

		// Token: 0x06004443 RID: 17475 RVA: 0x0064C252 File Offset: 0x0064A452
		public void Toggle()
		{
			this._isOn = !this._isOn;
		}

		// Token: 0x04006F30 RID: 28464
		private Asset<Texture2D> _onTexture;

		// Token: 0x04006F31 RID: 28465
		private Asset<Texture2D> _offTexture;

		// Token: 0x04006F32 RID: 28466
		private int _drawWidth;

		// Token: 0x04006F33 RID: 28467
		private int _drawHeight;

		// Token: 0x04006F34 RID: 28468
		private Point _onTextureOffset = Point.Zero;

		// Token: 0x04006F35 RID: 28469
		private Point _offTextureOffset = Point.Zero;

		// Token: 0x04006F36 RID: 28470
		private bool _isOn;
	}
}
