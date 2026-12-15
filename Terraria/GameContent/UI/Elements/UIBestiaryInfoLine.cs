using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200085E RID: 2142
	public class UIBestiaryInfoLine<T> : UIElement, IManuallyOrderedUIElement
	{
		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x060042AF RID: 17071 RVA: 0x006412CA File Offset: 0x0063F4CA
		// (set) Token: 0x060042B0 RID: 17072 RVA: 0x006412D2 File Offset: 0x0063F4D2
		public int OrderInUIList { get; set; }

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x060042B1 RID: 17073 RVA: 0x006412DB File Offset: 0x0063F4DB
		// (set) Token: 0x060042B2 RID: 17074 RVA: 0x006412E3 File Offset: 0x0063F4E3
		public float TextScale
		{
			get
			{
				return this._textScale;
			}
			set
			{
				this._textScale = value;
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x060042B3 RID: 17075 RVA: 0x006412EC File Offset: 0x0063F4EC
		public Vector2 TextSize
		{
			get
			{
				return this._textSize;
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x060042B4 RID: 17076 RVA: 0x006412F4 File Offset: 0x0063F4F4
		public string Text
		{
			get
			{
				if (this._text != null)
				{
					return this._text.ToString();
				}
				return "";
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x060042B5 RID: 17077 RVA: 0x0064131A File Offset: 0x0063F51A
		// (set) Token: 0x060042B6 RID: 17078 RVA: 0x00641322 File Offset: 0x0063F522
		public Color TextColor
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

		// Token: 0x060042B7 RID: 17079 RVA: 0x0064132B File Offset: 0x0063F52B
		public UIBestiaryInfoLine(T text, float textScale = 1f)
		{
			this.SetText(text, textScale);
		}

		// Token: 0x060042B8 RID: 17080 RVA: 0x0064135C File Offset: 0x0063F55C
		public override void Recalculate()
		{
			this.SetText(this._text, this._textScale);
			base.Recalculate();
		}

		// Token: 0x060042B9 RID: 17081 RVA: 0x00641376 File Offset: 0x0063F576
		public void SetText(T text)
		{
			this.SetText(text, this._textScale);
		}

		// Token: 0x060042BA RID: 17082 RVA: 0x00641388 File Offset: 0x0063F588
		public virtual void SetText(T text, float textScale)
		{
			Vector2 vector = new Vector2(FontAssets.MouseText.Value.MeasureString(text.ToString()).X, 16f) * textScale;
			this._text = text;
			this._textScale = textScale;
			this._textSize = vector;
			this.MinWidth.Set(vector.X + this.PaddingLeft + this.PaddingRight, 0f);
			this.MinHeight.Set(vector.Y + this.PaddingTop + this.PaddingBottom, 0f);
		}

		// Token: 0x060042BB RID: 17083 RVA: 0x00641424 File Offset: 0x0063F624
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle innerDimensions = base.GetInnerDimensions();
			Vector2 pos = innerDimensions.Position();
			pos.Y -= 2f * this._textScale;
			pos.X += (innerDimensions.Width - this._textSize.X) * 0.5f;
			Utils.DrawBorderString(spriteBatch, this.Text, pos, this._color, this._textScale, 0f, 0f, -1);
		}

		// Token: 0x060042BC RID: 17084 RVA: 0x006414A0 File Offset: 0x0063F6A0
		public override int CompareTo(object obj)
		{
			IManuallyOrderedUIElement manuallyOrderedUIElement = obj as IManuallyOrderedUIElement;
			if (manuallyOrderedUIElement != null)
			{
				return this.OrderInUIList.CompareTo(manuallyOrderedUIElement.OrderInUIList);
			}
			return base.CompareTo(obj);
		}

		// Token: 0x04006DCB RID: 28107
		private T _text;

		// Token: 0x04006DCC RID: 28108
		private float _textScale = 1f;

		// Token: 0x04006DCD RID: 28109
		private Vector2 _textSize = Vector2.Zero;

		// Token: 0x04006DCE RID: 28110
		private Color _color = Color.White;
	}
}
