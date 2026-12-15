using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Localization.IME;
using ReLogic.OS;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x020006A2 RID: 1698
	internal class UITextBox : UITextPanel<string>
	{
		// Token: 0x06003B5D RID: 15197 RVA: 0x006196E0 File Offset: 0x006178E0
		public UITextBox(string text, float textScale = 1f, bool large = false) : base(text, textScale, large)
		{
		}

		// Token: 0x06003B5E RID: 15198 RVA: 0x006196FA File Offset: 0x006178FA
		public void Write(string text)
		{
			base.SetText(base.Text.Insert(this._cursor, text));
			this._cursor += text.Length;
		}

		// Token: 0x06003B5F RID: 15199 RVA: 0x00619727 File Offset: 0x00617927
		public override void SetText(string text, float textScale, bool large)
		{
			text = Utils.TrimUserString(text ?? "", this._maxLength);
			base.SetText(text, textScale, large);
			this._cursor = Math.Min(base.Text.Length, this._cursor);
		}

		// Token: 0x06003B60 RID: 15200 RVA: 0x00619765 File Offset: 0x00617965
		public void SetTextMaxLength(int maxLength)
		{
			this._maxLength = maxLength;
		}

		// Token: 0x06003B61 RID: 15201 RVA: 0x0061976E File Offset: 0x0061796E
		public void Backspace()
		{
			if (this._cursor == 0)
			{
				return;
			}
			base.SetText(Utils.TrimLastCharacter(base.Text));
		}

		// Token: 0x06003B62 RID: 15202 RVA: 0x0061978A File Offset: 0x0061798A
		public void CursorLeft()
		{
			if (this._cursor == 0)
			{
				return;
			}
			this._cursor--;
		}

		// Token: 0x06003B63 RID: 15203 RVA: 0x006197A3 File Offset: 0x006179A3
		public void CursorRight()
		{
			if (this._cursor < base.Text.Length)
			{
				this._cursor++;
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06003B64 RID: 15204 RVA: 0x006197C8 File Offset: 0x006179C8
		protected override Vector2 TextDrawPosition
		{
			get
			{
				Vector2 textDrawPosition = base.TextDrawPosition;
				if (this.ShowInputTicker)
				{
					string compositionString = Platform.Get<IImeService>().CompositionString;
					if (!string.IsNullOrEmpty(compositionString))
					{
						textDrawPosition.X -= base.Font.MeasureString(compositionString).X * base.TextScale * this.TextHAlign;
					}
				}
				return textDrawPosition;
			}
		}

		// Token: 0x06003B65 RID: 15205 RVA: 0x00619824 File Offset: 0x00617A24
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			if (this.HideSelf)
			{
				return;
			}
			this._cursor = base.Text.Length;
			base.DrawSelf(spriteBatch);
			if (!this.ShowInputTicker)
			{
				return;
			}
			Vector2 textDrawPosition = this.TextDrawPosition;
			string compositionString = Platform.Get<IImeService>().CompositionString;
			if (!string.IsNullOrEmpty(compositionString))
			{
				textDrawPosition.X += base.Font.MeasureString(compositionString).X * base.TextScale;
				base.DrawText(spriteBatch, compositionString, this.TextDrawPosition + new Vector2(base.TextSize.X, 0f), Main.imeCompositionStringColor);
			}
			this._frameCount++;
			if ((this._frameCount %= 40) > 20)
			{
				return;
			}
			string text = base.Text;
			if (this.HideContents)
			{
				text = new string('*', text.Length);
			}
			textDrawPosition.X += base.Font.MeasureString(text.Substring(0, this._cursor)).X * base.TextScale;
			textDrawPosition.X += 6f - (base.IsLarge ? 8f : 4f) * base.TextScale;
			if (base.IsLarge)
			{
				textDrawPosition.Y += 2f * base.TextScale;
			}
			base.DrawText(spriteBatch, "|", textDrawPosition, base.TextColor);
		}

		// Token: 0x04006A2D RID: 27181
		private int _cursor;

		// Token: 0x04006A2E RID: 27182
		private int _frameCount;

		// Token: 0x04006A2F RID: 27183
		private int _maxLength = 20;

		// Token: 0x04006A30 RID: 27184
		public bool ShowInputTicker = true;

		// Token: 0x04006A31 RID: 27185
		public bool HideSelf;
	}
}
