using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Localization.IME;
using ReLogic.OS;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000881 RID: 2177
	internal class UITextBox : UITextPanel<string>
	{
		// Token: 0x0600439B RID: 17307 RVA: 0x00647E81 File Offset: 0x00646081
		public UITextBox(string text, float textScale = 1f, bool large = false) : base(text, textScale, large)
		{
		}

		// Token: 0x0600439C RID: 17308 RVA: 0x00647E9B File Offset: 0x0064609B
		public void Write(string text)
		{
			base.SetText(base.Text.Insert(this._cursor, text));
			this._cursor += text.Length;
		}

		// Token: 0x0600439D RID: 17309 RVA: 0x00647EC8 File Offset: 0x006460C8
		public override void SetText(string text, float textScale, bool large)
		{
			text = Utils.TrimUserString(text ?? "", this._maxLength);
			base.SetText(text, textScale, large);
			this._cursor = Math.Min(base.Text.Length, this._cursor);
		}

		// Token: 0x0600439E RID: 17310 RVA: 0x00647F06 File Offset: 0x00646106
		public void SetTextMaxLength(int maxLength)
		{
			this._maxLength = maxLength;
		}

		// Token: 0x0600439F RID: 17311 RVA: 0x00647F0F File Offset: 0x0064610F
		public void Backspace()
		{
			if (this._cursor == 0)
			{
				return;
			}
			base.SetText(Utils.TrimLastCharacter(base.Text));
		}

		// Token: 0x060043A0 RID: 17312 RVA: 0x00647F2B File Offset: 0x0064612B
		public void CursorLeft()
		{
			if (this._cursor == 0)
			{
				return;
			}
			this._cursor--;
		}

		// Token: 0x060043A1 RID: 17313 RVA: 0x00647F44 File Offset: 0x00646144
		public void CursorRight()
		{
			if (this._cursor < base.Text.Length)
			{
				this._cursor++;
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x060043A2 RID: 17314 RVA: 0x00647F68 File Offset: 0x00646168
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

		// Token: 0x060043A3 RID: 17315 RVA: 0x00647FC4 File Offset: 0x006461C4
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

		// Token: 0x04006EBA RID: 28346
		private int _cursor;

		// Token: 0x04006EBB RID: 28347
		private int _frameCount;

		// Token: 0x04006EBC RID: 28348
		private int _maxLength = 20;

		// Token: 0x04006EBD RID: 28349
		public bool ShowInputTicker = true;

		// Token: 0x04006EBE RID: 28350
		public bool HideSelf;
	}
}
