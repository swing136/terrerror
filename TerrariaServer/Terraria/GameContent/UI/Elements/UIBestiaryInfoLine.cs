using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000670 RID: 1648
	public class UIBestiaryInfoLine<T> : UIElement, IManuallyOrderedUIElement
	{
		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06003A12 RID: 14866 RVA: 0x0061083D File Offset: 0x0060EA3D
		// (set) Token: 0x06003A13 RID: 14867 RVA: 0x00610845 File Offset: 0x0060EA45
		public int OrderInUIList { get; set; }

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06003A14 RID: 14868 RVA: 0x0061084E File Offset: 0x0060EA4E
		// (set) Token: 0x06003A15 RID: 14869 RVA: 0x00610856 File Offset: 0x0060EA56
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

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06003A16 RID: 14870 RVA: 0x0061085F File Offset: 0x0060EA5F
		public Vector2 TextSize
		{
			get
			{
				return this._textSize;
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06003A17 RID: 14871 RVA: 0x00610867 File Offset: 0x0060EA67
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

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06003A18 RID: 14872 RVA: 0x0061088D File Offset: 0x0060EA8D
		// (set) Token: 0x06003A19 RID: 14873 RVA: 0x00610895 File Offset: 0x0060EA95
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

		// Token: 0x06003A1A RID: 14874 RVA: 0x0061089E File Offset: 0x0060EA9E
		public UIBestiaryInfoLine(T text, float textScale = 1f)
		{
			this.SetText(text, textScale);
		}

		// Token: 0x06003A1B RID: 14875 RVA: 0x006108CF File Offset: 0x0060EACF
		public override void Recalculate()
		{
			this.SetText(this._text, this._textScale);
			base.Recalculate();
		}

		// Token: 0x06003A1C RID: 14876 RVA: 0x006108E9 File Offset: 0x0060EAE9
		public void SetText(T text)
		{
			this.SetText(text, this._textScale);
		}

		// Token: 0x06003A1D RID: 14877 RVA: 0x006108F8 File Offset: 0x0060EAF8
		public virtual void SetText(T text, float textScale)
		{
			Vector2 vector = new Vector2(FontAssets.MouseText.Value.MeasureString(text.ToString()).X, 16f) * textScale;
			this._text = text;
			this._textScale = textScale;
			this._textSize = vector;
			this.MinWidth.Set(vector.X + this.PaddingLeft + this.PaddingRight, 0f);
			this.MinHeight.Set(vector.Y + this.PaddingTop + this.PaddingBottom, 0f);
		}

		// Token: 0x06003A1E RID: 14878 RVA: 0x00610994 File Offset: 0x0060EB94
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle innerDimensions = base.GetInnerDimensions();
			Vector2 pos = innerDimensions.Position();
			pos.Y -= 2f * this._textScale;
			pos.X += (innerDimensions.Width - this._textSize.X) * 0.5f;
			Utils.DrawBorderString(spriteBatch, this.Text, pos, this._color, this._textScale, 0f, 0f, -1);
		}

		// Token: 0x06003A1F RID: 14879 RVA: 0x00610A10 File Offset: 0x0060EC10
		public override int CompareTo(object obj)
		{
			IManuallyOrderedUIElement manuallyOrderedUIElement = obj as IManuallyOrderedUIElement;
			if (manuallyOrderedUIElement != null)
			{
				return this.OrderInUIList.CompareTo(manuallyOrderedUIElement.OrderInUIList);
			}
			return base.CompareTo(obj);
		}

		// Token: 0x04006909 RID: 26889
		private T _text;

		// Token: 0x0400690A RID: 26890
		private float _textScale = 1f;

		// Token: 0x0400690B RID: 26891
		private Vector2 _textSize = Vector2.Zero;

		// Token: 0x0400690C RID: 26892
		private Color _color = Color.White;
	}
}
