using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000860 RID: 2144
	public class UISearchBar : UIElement
	{
		// Token: 0x14000055 RID: 85
		// (add) Token: 0x060042BF RID: 17087 RVA: 0x00641568 File Offset: 0x0063F768
		// (remove) Token: 0x060042C0 RID: 17088 RVA: 0x006415A0 File Offset: 0x0063F7A0
		public event Action<string> OnContentsChanged;

		// Token: 0x14000056 RID: 86
		// (add) Token: 0x060042C1 RID: 17089 RVA: 0x006415D8 File Offset: 0x0063F7D8
		// (remove) Token: 0x060042C2 RID: 17090 RVA: 0x00641610 File Offset: 0x0063F810
		public event Action OnStartTakingInput;

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x060042C3 RID: 17091 RVA: 0x00641648 File Offset: 0x0063F848
		// (remove) Token: 0x060042C4 RID: 17092 RVA: 0x00641680 File Offset: 0x0063F880
		public event Action OnEndTakingInput;

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x060042C5 RID: 17093 RVA: 0x006416B8 File Offset: 0x0063F8B8
		// (remove) Token: 0x060042C6 RID: 17094 RVA: 0x006416F0 File Offset: 0x0063F8F0
		public event Action OnNeedingVirtualKeyboard;

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x060042C7 RID: 17095 RVA: 0x00641725 File Offset: 0x0063F925
		public bool HasContents
		{
			get
			{
				return !string.IsNullOrWhiteSpace(this.actualContents);
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x060042C8 RID: 17096 RVA: 0x00641735 File Offset: 0x0063F935
		// (set) Token: 0x060042C9 RID: 17097 RVA: 0x0064173D File Offset: 0x0063F93D
		public bool IsWritingText { get; private set; }

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x060042CA RID: 17098 RVA: 0x00641746 File Offset: 0x0063F946
		// (set) Token: 0x060042CB RID: 17099 RVA: 0x0064174E File Offset: 0x0063F94E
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

		// Token: 0x060042CC RID: 17100 RVA: 0x00641768 File Offset: 0x0063F968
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

		// Token: 0x060042CD RID: 17101 RVA: 0x00641818 File Offset: 0x0063FA18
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

		// Token: 0x060042CE RID: 17102 RVA: 0x006418C8 File Offset: 0x0063FAC8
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

		// Token: 0x060042CF RID: 17103 RVA: 0x00641ADB File Offset: 0x0063FCDB
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x060042D0 RID: 17104 RVA: 0x00641AF9 File Offset: 0x0063FCF9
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

		// Token: 0x060042D1 RID: 17105 RVA: 0x00635898 File Offset: 0x00633A98
		private bool NeedsVirtualkeyboard()
		{
			return PlayerInput.SettingsForUI.ShowGamepadHints;
		}

		// Token: 0x060042D2 RID: 17106 RVA: 0x00641B34 File Offset: 0x0063FD34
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

		// Token: 0x060042D3 RID: 17107 RVA: 0x00641BD8 File Offset: 0x0063FDD8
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

		// Token: 0x060042D4 RID: 17108 RVA: 0x00641C49 File Offset: 0x0063FE49
		public override void OnDeactivate()
		{
			if (this.IsWritingText)
			{
				this.ToggleTakingText();
			}
		}

		// Token: 0x060042D5 RID: 17109 RVA: 0x00641C59 File Offset: 0x0063FE59
		public override void OnActivate()
		{
			this.SetContents(this.actualContents, true);
		}

		// Token: 0x04006DD2 RID: 28114
		private readonly LocalizedText _textToShowWhenEmpty;

		// Token: 0x04006DD3 RID: 28115
		private UITextBox _text;

		// Token: 0x04006DD4 RID: 28116
		private string actualContents;

		// Token: 0x04006DD5 RID: 28117
		private float _textScale;

		// Token: 0x04006DDB RID: 28123
		private int _maxInputLength;
	}
}
