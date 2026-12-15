using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace ReLogic.Text
{
	// Token: 0x02000010 RID: 16
	public class WrappedTextBuilder
	{
		// Token: 0x0600005C RID: 92 RVA: 0x00002AA8 File Offset: 0x00000CA8
		public WrappedTextBuilder(IFontMetrics font, float maxWidth, CultureInfo culture)
		{
			this._font = font;
			this._maxWidth = maxWidth;
			this._culture = culture;
			this._workingLineWidth = 0f;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002AE8 File Offset: 0x00000CE8
		public void CommitWorkingLine()
		{
			if (!this._completedText.IsEmpty())
			{
				this._completedText.Append('\n');
			}
			this._workingLineWidth = 0f;
			this._completedText.Append(this._workingLine.ToString());
			this._workingLine.Clear();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002B40 File Offset: 0x00000D40
		private void Append(WrappedTextBuilder.NonBreakingText textToken)
		{
			float num;
			if (this._workingLine.IsEmpty())
			{
				num = textToken.WidthOnNewLine;
			}
			else
			{
				num = this._workingLineWidth + this._font.CharacterSpacing + textToken.Width;
			}
			if (textToken.WidthOnNewLine > this._maxWidth)
			{
				if (!this._workingLine.IsEmpty())
				{
					this.CommitWorkingLine();
				}
				this.Append(textToken.GetAsWrappedText(this._maxWidth));
				return;
			}
			if (num <= this._maxWidth)
			{
				this._workingLineWidth = num;
				this._workingLine.Append(textToken.Text);
				return;
			}
			if (this._workingLine.IsEmpty())
			{
				this._completedText.Append(textToken.Text);
				this._workingLine.Clear();
				this._workingLineWidth = 0f;
				return;
			}
			this.CommitWorkingLine();
			if (!textToken.IsWhitespace)
			{
				this._workingLine.Append(textToken.Text);
				this._workingLineWidth = textToken.WidthOnNewLine;
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002C40 File Offset: 0x00000E40
		public void Append(string text)
		{
			StringReader stringReader = new StringReader(text);
			this._completedText.EnsureCapacity(this._completedText.Capacity + text.Length);
			while (stringReader.Peek() > 0)
			{
				char c = (char)stringReader.Peek();
				if (c == '\n')
				{
					stringReader.Read();
					this.CommitWorkingLine();
				}
				else
				{
					string text2 = stringReader.ReadUntilBreakable(this._culture);
					this.Append(new WrappedTextBuilder.NonBreakingText(this._font, text2));
				}
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002CB8 File Offset: 0x00000EB8
		public override string ToString()
		{
			if (this._completedText.IsEmpty())
			{
				return this._workingLine.ToString();
			}
			return this._completedText.ToString() + '\n' + this._workingLine.ToString();
		}

		// Token: 0x04000027 RID: 39
		private IFontMetrics _font;

		// Token: 0x04000028 RID: 40
		private CultureInfo _culture;

		// Token: 0x04000029 RID: 41
		private float _maxWidth;

		// Token: 0x0400002A RID: 42
		private StringBuilder _completedText = new StringBuilder();

		// Token: 0x0400002B RID: 43
		private StringBuilder _workingLine = new StringBuilder();

		// Token: 0x0400002C RID: 44
		private float _workingLineWidth;

		// Token: 0x02000011 RID: 17
		private struct NonBreakingText
		{
			// Token: 0x06000061 RID: 97 RVA: 0x00002CF8 File Offset: 0x00000EF8
			public NonBreakingText(IFontMetrics font, string text)
			{
				this.Text = text;
				this.IsWhitespace = true;
				float num = 0f;
				float num2 = 0f;
				this._font = font;
				for (int i = 0; i < text.Length; i++)
				{
					GlyphMetrics characterMetrics = font.GetCharacterMetrics(text[i]);
					if (i == 0)
					{
						num2 = characterMetrics.KernedWidthOnNewLine - characterMetrics.KernedWidth;
					}
					else
					{
						num += font.CharacterSpacing;
					}
					num += characterMetrics.KernedWidth;
					if (text[i] != ' ')
					{
						this.IsWhitespace = false;
					}
				}
				this.Width = num;
				this.WidthOnNewLine = num + num2;
			}

			// Token: 0x06000062 RID: 98 RVA: 0x00002D90 File Offset: 0x00000F90
			public string GetAsWrappedText(float maxWidth)
			{
				float num = 0f;
				StringBuilder stringBuilder = new StringBuilder(this.Text.Length);
				for (int i = 0; i < this.Text.Length; i++)
				{
					GlyphMetrics characterMetrics = this._font.GetCharacterMetrics(this.Text[i]);
					if (i == 0)
					{
						num += characterMetrics.KernedWidthOnNewLine;
					}
					else
					{
						num += this._font.CharacterSpacing + characterMetrics.KernedWidth;
					}
					if (num > maxWidth)
					{
						num = characterMetrics.KernedWidthOnNewLine;
						stringBuilder.Append('\n');
					}
					stringBuilder.Append(this.Text[i]);
				}
				return stringBuilder.ToString();
			}

			// Token: 0x0400002D RID: 45
			public readonly string Text;

			// Token: 0x0400002E RID: 46
			public readonly float Width;

			// Token: 0x0400002F RID: 47
			public readonly float WidthOnNewLine;

			// Token: 0x04000030 RID: 48
			public readonly bool IsWhitespace;

			// Token: 0x04000031 RID: 49
			private IFontMetrics _font;
		}
	}
}
