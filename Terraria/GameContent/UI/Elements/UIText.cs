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
	// Token: 0x02000890 RID: 2192
	public class UIText : UIElement
	{
		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06004413 RID: 17427 RVA: 0x0064B88A File Offset: 0x00649A8A
		public string Text
		{
			get
			{
				return this._text.ToString();
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06004414 RID: 17428 RVA: 0x0064B897 File Offset: 0x00649A97
		// (set) Token: 0x06004415 RID: 17429 RVA: 0x0064B89F File Offset: 0x00649A9F
		public float TextOriginX { get; set; }

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06004416 RID: 17430 RVA: 0x0064B8A8 File Offset: 0x00649AA8
		// (set) Token: 0x06004417 RID: 17431 RVA: 0x0064B8B0 File Offset: 0x00649AB0
		public float TextOriginY { get; set; }

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06004418 RID: 17432 RVA: 0x0064B8B9 File Offset: 0x00649AB9
		// (set) Token: 0x06004419 RID: 17433 RVA: 0x0064B8C1 File Offset: 0x00649AC1
		public float WrappedTextBottomPadding { get; set; }

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x0600441A RID: 17434 RVA: 0x0064B8CA File Offset: 0x00649ACA
		// (set) Token: 0x0600441B RID: 17435 RVA: 0x0064B8D2 File Offset: 0x00649AD2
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

		// Token: 0x14000059 RID: 89
		// (add) Token: 0x0600441C RID: 17436 RVA: 0x0064B8F4 File Offset: 0x00649AF4
		// (remove) Token: 0x0600441D RID: 17437 RVA: 0x0064B92C File Offset: 0x00649B2C
		public event Action OnInternalTextChange;

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x0600441E RID: 17438 RVA: 0x0064B961 File Offset: 0x00649B61
		// (set) Token: 0x0600441F RID: 17439 RVA: 0x0064B969 File Offset: 0x00649B69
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

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06004420 RID: 17440 RVA: 0x0064B972 File Offset: 0x00649B72
		// (set) Token: 0x06004421 RID: 17441 RVA: 0x0064B97A File Offset: 0x00649B7A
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

		// Token: 0x06004422 RID: 17442 RVA: 0x0064B984 File Offset: 0x00649B84
		public UIText(string text, float textScale = 1f, bool large = false)
		{
			this.TextOriginX = 0.5f;
			this.TextOriginY = 0f;
			this.IsWrapped = false;
			this.WrappedTextBottomPadding = 20f;
			this.InternalSetText(text, textScale, large);
		}

		// Token: 0x06004423 RID: 17443 RVA: 0x0064BA00 File Offset: 0x00649C00
		public UIText(LocalizedText text, float textScale = 1f, bool large = false)
		{
			this.TextOriginX = 0.5f;
			this.TextOriginY = 0f;
			this.IsWrapped = false;
			this.WrappedTextBottomPadding = 20f;
			this.InternalSetText(text, textScale, large);
		}

		// Token: 0x06004424 RID: 17444 RVA: 0x0064BA7B File Offset: 0x00649C7B
		public override void Recalculate()
		{
			this.InternalSetText(this._text, this._textScale, this._isLarge);
			base.Recalculate();
		}

		// Token: 0x06004425 RID: 17445 RVA: 0x0064BA9B File Offset: 0x00649C9B
		public void SetText(string text)
		{
			this.InternalSetText(text, this._textScale, this._isLarge);
		}

		// Token: 0x06004426 RID: 17446 RVA: 0x0064BA9B File Offset: 0x00649C9B
		public void SetText(LocalizedText text)
		{
			this.InternalSetText(text, this._textScale, this._isLarge);
		}

		// Token: 0x06004427 RID: 17447 RVA: 0x0064BAB0 File Offset: 0x00649CB0
		public void SetText(string text, float textScale, bool large)
		{
			this.InternalSetText(text, textScale, large);
		}

		// Token: 0x06004428 RID: 17448 RVA: 0x0064BAB0 File Offset: 0x00649CB0
		public void SetText(LocalizedText text, float textScale, bool large)
		{
			this.InternalSetText(text, textScale, large);
		}

		// Token: 0x06004429 RID: 17449 RVA: 0x0064BABC File Offset: 0x00649CBC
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

		// Token: 0x0600442A RID: 17450 RVA: 0x0064BC68 File Offset: 0x00649E68
		private void VerifyTextState()
		{
			if (this._lastTextReference == this.Text)
			{
				return;
			}
			this.InternalSetText(this._text, this._textScale, this._isLarge);
		}

		// Token: 0x0600442B RID: 17451 RVA: 0x0064BC94 File Offset: 0x00649E94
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

		// Token: 0x04006F19 RID: 28441
		private object _text = "";

		// Token: 0x04006F1A RID: 28442
		private float _textScale = 1f;

		// Token: 0x04006F1B RID: 28443
		private Vector2 _textSize = Vector2.Zero;

		// Token: 0x04006F1C RID: 28444
		private bool _isLarge;

		// Token: 0x04006F1D RID: 28445
		private Color _color = Color.White;

		// Token: 0x04006F1E RID: 28446
		private Color _shadowColor = Color.Black;

		// Token: 0x04006F1F RID: 28447
		private bool _isWrapped;

		// Token: 0x04006F23 RID: 28451
		public bool DynamicallyScaleDownToWidth;

		// Token: 0x04006F24 RID: 28452
		private List<PositionedSnippet> _textLayout;

		// Token: 0x04006F25 RID: 28453
		private string _lastTextReference;
	}
}
