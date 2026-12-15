using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000686 RID: 1670
	public class UISearchBar : UIElement
	{
		// Token: 0x14000052 RID: 82
		// (add) Token: 0x06003AAB RID: 15019 RVA: 0x006141F8 File Offset: 0x006123F8
		// (remove) Token: 0x06003AAC RID: 15020 RVA: 0x00614230 File Offset: 0x00612430
		public event Action<string> OnContentsChanged;

		// Token: 0x14000053 RID: 83
		// (add) Token: 0x06003AAD RID: 15021 RVA: 0x00614268 File Offset: 0x00612468
		// (remove) Token: 0x06003AAE RID: 15022 RVA: 0x006142A0 File Offset: 0x006124A0
		public event Action OnStartTakingInput;

		// Token: 0x14000054 RID: 84
		// (add) Token: 0x06003AAF RID: 15023 RVA: 0x006142D8 File Offset: 0x006124D8
		// (remove) Token: 0x06003AB0 RID: 15024 RVA: 0x00614310 File Offset: 0x00612510
		public event Action OnEndTakingInput;

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x06003AB1 RID: 15025 RVA: 0x00614348 File Offset: 0x00612548
		// (remove) Token: 0x06003AB2 RID: 15026 RVA: 0x00614380 File Offset: 0x00612580
		public event Action OnNeedingVirtualKeyboard;

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06003AB3 RID: 15027 RVA: 0x006143B5 File Offset: 0x006125B5
		public bool HasContents
		{
			get
			{
				return !string.IsNullOrWhiteSpace(this.actualContents);
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06003AB4 RID: 15028 RVA: 0x006143C5 File Offset: 0x006125C5
		// (set) Token: 0x06003AB5 RID: 15029 RVA: 0x006143CD File Offset: 0x006125CD
		public bool IsWritingText { get; private set; }

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06003AB6 RID: 15030 RVA: 0x006143D6 File Offset: 0x006125D6
		// (set) Token: 0x06003AB7 RID: 15031 RVA: 0x006143DE File Offset: 0x006125DE
		public int MaxInputLength
		{
			get
			{
				return this._maxInputLength;
			}
			set
			{
				this._maxInputLength = value;
				this._text.SetTextMaxLength(this._maxInputLength);
			}
		}

		// Token: 0x06003AB8 RID: 15032 RVA: 0x006143F8 File Offset: 0x006125F8
		public UISearchBar(LocalizedText emptyContentText, float scale)
		{
			this._textToShowWhenEmpty = emptyContentText;
			this._textScale = scale;
			this._text = new UITextBox("", scale, false)
			{
				HAlign = 0f,
				VAlign = 0.5f,
				BackgroundColor = Color.Transparent,
				BorderColor = Color.Transparent,
				Width = new StyleDimension(0f, 1f),
				Height = new StyleDimension(0f, 1f),
				TextHAlign = 0f,
				ShowInputTicker = false
			};
			this.MaxInputLength = 50;
			base.Append(this._text);
		}

		// Token: 0x06003AB9 RID: 15033 RVA: 0x006144A8 File Offset: 0x006126A8
		public void SetContents(string contents, bool forced = false)
		{
			if (this.actualContents == contents && !forced)
			{
				return;
			}
			this.actualContents = contents;
			if (string.IsNullOrEmpty(this.actualContents))
			{
				this._text.TextColor = Color.Gray;
				this._text.SetText(this._textToShowWhenEmpty.Value, this._textScale, false);
			}
			else
			{
				this._text.TextColor = Color.White;
				this._text.SetText(this.actualContents);
				this.actualContents = this._text.Text;
			}
			this.TrimDisplayIfOverElementDimensions(0);
			if (this.OnContentsChanged != null)
			{
				this.OnContentsChanged(contents);
			}
		}

		// Token: 0x06003ABA RID: 15034 RVA: 0x00614558 File Offset: 0x00612758
		public void TrimDisplayIfOverElementDimensions(int padding)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			if (dimensions.Width == 0f && dimensions.Height == 0f)
			{
				return;
			}
			Point point = new Point((int)dimensions.X, (int)dimensions.Y);
			Point point2 = new Point(point.X + (int)dimensions.Width, point.Y + (int)dimensions.Height);
			Rectangle rectangle = new Rectangle(point.X, point.Y, point2.X - point.X, point2.Y - point.Y);
			CalculatedStyle dimensions2 = this._text.GetDimensions();
			Point point3 = new Point((int)dimensions2.X, (int)dimensions2.Y);
			Point point4 = new Point(point3.X + (int)this._text.MinWidth.Pixels, point3.Y + (int)this._text.MinHeight.Pixels);
			Rectangle rectangle2 = new Rectangle(point3.X, point3.Y, point4.X - point3.X, point4.Y - point3.Y);
			while (rectangle2.Right > rectangle.Right - padding && this._text.Text.Length > 0)
			{
				this._text.SetText(Utils.TrimLastCharacter(this._text.Text));
				this.RecalculateChildren();
				dimensions2 = this._text.GetDimensions();
				point3 = new Point((int)dimensions2.X, (int)dimensions2.Y);
				point4 = new Point(point3.X + (int)this._text.MinWidth.Pixels, point3.Y + (int)this._text.MinHeight.Pixels);
				rectangle2 = new Rectangle(point3.X, point3.Y, point4.X - point3.X, point4.Y - point3.Y);
				this.actualContents = this._text.Text;
			}
		}

		// Token: 0x06003ABB RID: 15035 RVA: 0x0061476B File Offset: 0x0061296B
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x06003ABC RID: 15036 RVA: 0x00614789 File Offset: 0x00612989
		public override void Update(GameTime gameTime)
		{
			if (this.IsWritingText)
			{
				if (this.NeedsVirtualkeyboard())
				{
					if (this.OnNeedingVirtualKeyboard != null)
					{
						this.OnNeedingVirtualKeyboard();
					}
					return;
				}
				PlayerInput.WritingText = true;
				Main.CurrentInputTextTakerOverride = this;
			}
			base.Update(gameTime);
		}

		// Token: 0x06003ABD RID: 15037 RVA: 0x00607064 File Offset: 0x00605264
		private bool NeedsVirtualkeyboard()
		{
			return PlayerInput.SettingsForUI.ShowGamepadHints;
		}

		// Token: 0x06003ABE RID: 15038 RVA: 0x006147C4 File Offset: 0x006129C4
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			base.DrawSelf(spriteBatch);
			if (!this.IsWritingText)
			{
				return;
			}
			PlayerInput.WritingText = true;
			Main.instance.HandleIME();
			Rectangle rectangle = this._text.GetDimensions().ToRectangle();
			Vector2 position = new Vector2((float)rectangle.Left, (float)(rectangle.Bottom + 32));
			Main.instance.SetIMEPanelAnchor(position, 0f);
			string inputText = Main.GetInputText(this.actualContents, false);
			if (Main.inputTextEnter)
			{
				this.ToggleTakingText();
			}
			else if (Main.inputTextEscape)
			{
				Main.inputTextEscape = false;
				this.ToggleTakingText();
			}
			this.SetContents(inputText, false);
		}

		// Token: 0x06003ABF RID: 15039 RVA: 0x00614868 File Offset: 0x00612A68
		public void ToggleTakingText()
		{
			this.IsWritingText = !this.IsWritingText;
			this._text.ShowInputTicker = this.IsWritingText;
			Main.clrInput();
			if (this.IsWritingText)
			{
				if (this.OnStartTakingInput != null)
				{
					this.OnStartTakingInput();
					return;
				}
			}
			else
			{
				if (this.OnEndTakingInput != null)
				{
					this.OnEndTakingInput();
				}
				PlayerInput.WritingText = false;
				Main.instance.HandleIME();
			}
		}

		// Token: 0x06003AC0 RID: 15040 RVA: 0x006148D9 File Offset: 0x00612AD9
		public override void OnDeactivate()
		{
			if (this.IsWritingText)
			{
				this.ToggleTakingText();
			}
		}

		// Token: 0x06003AC1 RID: 15041 RVA: 0x006148E9 File Offset: 0x00612AE9
		public override void OnActivate()
		{
			this.SetContents(this.actualContents, true);
		}

		// Token: 0x0400698A RID: 27018
		private readonly LocalizedText _textToShowWhenEmpty;

		// Token: 0x0400698B RID: 27019
		private UITextBox _text;

		// Token: 0x0400698C RID: 27020
		private string actualContents;

		// Token: 0x0400698D RID: 27021
		private float _textScale;

		// Token: 0x04006993 RID: 27027
		private int _maxInputLength;
	}
}
