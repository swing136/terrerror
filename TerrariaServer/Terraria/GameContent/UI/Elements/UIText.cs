using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x020006B4 RID: 1716
	public class UIText : UIElement
	{
		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06003BE2 RID: 15330 RVA: 0x0061D88E File Offset: 0x0061BA8E
		public string Text
		{
			get
			{
				return this._text.ToString();
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06003BE3 RID: 15331 RVA: 0x0061D89B File Offset: 0x0061BA9B
		// (set) Token: 0x06003BE4 RID: 15332 RVA: 0x0061D8A3 File Offset: 0x0061BAA3
		public float TextOriginX { get; set; }

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06003BE5 RID: 15333 RVA: 0x0061D8AC File Offset: 0x0061BAAC
		// (set) Token: 0x06003BE6 RID: 15334 RVA: 0x0061D8B4 File Offset: 0x0061BAB4
		public float TextOriginY { get; set; }

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06003BE7 RID: 15335 RVA: 0x0061D8BD File Offset: 0x0061BABD
		// (set) Token: 0x06003BE8 RID: 15336 RVA: 0x0061D8C5 File Offset: 0x0061BAC5
		public float WrappedTextBottomPadding { get; set; }

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06003BE9 RID: 15337 RVA: 0x0061D8CE File Offset: 0x0061BACE
		// (set) Token: 0x06003BEA RID: 15338 RVA: 0x0061D8D6 File Offset: 0x0061BAD6
		public bool IsWrapped
		{
			get
			{
				return this._isWrapped;
			}
			set
			{
				this._isWrapped = value;
				this.InternalSetText(this._text, this._textScale, this._isLarge);
			}
		}

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x06003BEB RID: 15339 RVA: 0x0061D8F8 File Offset: 0x0061BAF8
		// (remove) Token: 0x06003BEC RID: 15340 RVA: 0x0061D930 File Offset: 0x0061BB30
		public event Action OnInternalTextChange;

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06003BED RID: 15341 RVA: 0x0061D965 File Offset: 0x0061BB65
		// (set) Token: 0x06003BEE RID: 15342 RVA: 0x0061D96D File Offset: 0x0061BB6D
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

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06003BEF RID: 15343 RVA: 0x0061D976 File Offset: 0x0061BB76
		// (set) Token: 0x06003BF0 RID: 15344 RVA: 0x0061D97E File Offset: 0x0061BB7E
		public Color ShadowColor
		{
			get
			{
				return this._shadowColor;
			}
			set
			{
				this._shadowColor = value;
			}
		}

		// Token: 0x06003BF1 RID: 15345 RVA: 0x0061D988 File Offset: 0x0061BB88
		public UIText(string text, float textScale = 1f, bool large = false)
		{
			this.TextOriginX = 0.5f;
			this.TextOriginY = 0f;
			this.IsWrapped = false;
			this.WrappedTextBottomPadding = 20f;
			this.InternalSetText(text, textScale, large);
		}

		// Token: 0x06003BF2 RID: 15346 RVA: 0x0061DA04 File Offset: 0x0061BC04
		public UIText(LocalizedText text, float textScale = 1f, bool large = false)
		{
			this.TextOriginX = 0.5f;
			this.TextOriginY = 0f;
			this.IsWrapped = false;
			this.WrappedTextBottomPadding = 20f;
			this.InternalSetText(text, textScale, large);
		}

		// Token: 0x06003BF3 RID: 15347 RVA: 0x0061DA7F File Offset: 0x0061BC7F
		public override void Recalculate()
		{
			this.InternalSetText(this._text, this._textScale, this._isLarge);
			base.Recalculate();
		}

		// Token: 0x06003BF4 RID: 15348 RVA: 0x0061DA9F File Offset: 0x0061BC9F
		public void SetText(string text)
		{
			this.InternalSetText(text, this._textScale, this._isLarge);
		}

		// Token: 0x06003BF5 RID: 15349 RVA: 0x0061DA9F File Offset: 0x0061BC9F
		public void SetText(LocalizedText text)
		{
			this.InternalSetText(text, this._textScale, this._isLarge);
		}

		// Token: 0x06003BF6 RID: 15350 RVA: 0x0061DAB4 File Offset: 0x0061BCB4
		public void SetText(string text, float textScale, bool large)
		{
			this.InternalSetText(text, textScale, large);
		}

		// Token: 0x06003BF7 RID: 15351 RVA: 0x0061DAB4 File Offset: 0x0061BCB4
		public void SetText(LocalizedText text, float textScale, bool large)
		{
			this.InternalSetText(text, textScale, large);
		}

		// Token: 0x06003BF8 RID: 15352 RVA: 0x0061DAC0 File Offset: 0x0061BCC0
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			base.DrawSelf(spriteBatch);
			this.VerifyTextState();
			CalculatedStyle innerDimensions = base.GetInnerDimensions();
			Vector2 position = innerDimensions.Position();
			if (this._isLarge)
			{
				position.Y -= 10f * this._textScale;
			}
			else
			{
				position.Y -= 2f * this._textScale;
			}
			List<PositionedSnippet> list = this._textLayout;
			Vector2 vector = new Vector2(this._textScale);
			Vector2 vector2 = this._textSize;
			if (this.DynamicallyScaleDownToWidth && vector2.X > innerDimensions.Width)
			{
				float num = innerDimensions.Width / vector2.X;
				list = new List<PositionedSnippet>();
				for (int i = 0; i < list.Count; i++)
				{
					list[i].Scale(num);
				}
				vector *= num;
				vector2 *= num;
			}
			position.X += (innerDimensions.Width - vector2.X) * this.TextOriginX;
			position.Y += (innerDimensions.Height - vector2.Y) * this.TextOriginY;
			Color shadowColor = this._shadowColor * ((float)this._color.A / 255f);
			DynamicSpriteFont font = this._isLarge ? FontAssets.DeathText.Value : FontAssets.MouseText.Value;
			ChatManager.DrawColorCodedStringShadow(spriteBatch, font, this._textLayout, position, shadowColor, 0f, Vector2.Zero, vector, 1.5f);
			int num2;
			ChatManager.DrawColorCodedString(spriteBatch, font, this._textLayout, position, 0f, Vector2.Zero, vector, out num2, null);
		}

		// Token: 0x06003BF9 RID: 15353 RVA: 0x0061DC6C File Offset: 0x0061BE6C
		private void VerifyTextState()
		{
			if (this._lastTextReference == this.Text)
			{
				return;
			}
			this.InternalSetText(this._text, this._textScale, this._isLarge);
		}

		// Token: 0x06003BFA RID: 15354 RVA: 0x0061DC98 File Offset: 0x0061BE98
		private void InternalSetText(object text, float textScale, bool large)
		{
			this._text = text;
			this._isLarge = large;
			this._textScale = textScale;
			this._lastTextReference = this._text.ToString();
			List<TextSnippet> snippets = ChatManager.ParseMessage(this._lastTextReference, this._color);
			ChatManager.ConvertNormalSnippets(snippets);
			DynamicSpriteFont font = large ? FontAssets.DeathText.Value : FontAssets.MouseText.Value;
			this._textLayout = ChatManager.LayoutSnippets(font, snippets, new Vector2(this._textScale), this.IsWrapped ? base.GetInnerDimensions().Width : -1f).ToList<PositionedSnippet>();
			this._textSize = ChatManager.GetStringSize(this._textLayout);
			if (this.IsWrapped)
			{
				this._textSize.Y = this._textSize.Y + this.WrappedTextBottomPadding * this._textScale;
			}
			else
			{
				this._textSize.Y = (large ? 32f : 16f) * this._textScale;
			}
			this.MinWidth.Set((this.IsWrapped || this.DynamicallyScaleDownToWidth) ? 0f : (this._textSize.X + this.PaddingLeft + this.PaddingRight), 0f);
			this.MinHeight.Set(this._textSize.Y + this.PaddingTop + this.PaddingBottom, 0f);
			if (this.OnInternalTextChange != null)
			{
				this.OnInternalTextChange();
			}
		}

		// Token: 0x04006A97 RID: 27287
		private object _text = "";

		// Token: 0x04006A98 RID: 27288
		private float _textScale = 1f;

		// Token: 0x04006A99 RID: 27289
		private Vector2 _textSize = Vector2.Zero;

		// Token: 0x04006A9A RID: 27290
		private bool _isLarge;

		// Token: 0x04006A9B RID: 27291
		private Color _color = Color.White;

		// Token: 0x04006A9C RID: 27292
		private Color _shadowColor = Color.Black;

		// Token: 0x04006A9D RID: 27293
		private bool _isWrapped;

		// Token: 0x04006AA1 RID: 27297
		public bool DynamicallyScaleDownToWidth;

		// Token: 0x04006AA2 RID: 27298
		private List<PositionedSnippet> _textLayout;

		// Token: 0x04006AA3 RID: 27299
		private string _lastTextReference;
	}
}
