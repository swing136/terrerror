using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.UI.Chat
{
	// Token: 0x02000257 RID: 599
	public class TextSnippet
	{
		// Token: 0x06001F31 RID: 7985 RVA: 0x0052364E File Offset: 0x0052184E
		public TextSnippet(string text = "")
		{
			this.Text = text;
			this.TextOriginal = text;
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x0052366F File Offset: 0x0052186F
		public TextSnippet(string text, Color color)
		{
			this.Text = text;
			this.TextOriginal = text;
			this.Color = color;
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void OnHover()
		{
		}

		// Token: 0x06001F34 RID: 7988 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void OnClick()
		{
		}

		// Token: 0x06001F35 RID: 7989 RVA: 0x00523697 File Offset: 0x00521897
		public virtual Color GetVisibleColor()
		{
			if (this.UseRawColor)
			{
				return this.Color;
			}
			return ChatManager.WaveColor(this.Color);
		}

		// Token: 0x06001F36 RID: 7990 RVA: 0x005236B3 File Offset: 0x005218B3
		public virtual bool UniqueDraw(bool justCheckingSize, out Vector2 size, SpriteBatch spriteBatch, Vector2 position = default(Vector2), Color color = default(Color), float scale = 1f)
		{
			size = Vector2.Zero;
			return false;
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x005236C1 File Offset: 0x005218C1
		public virtual TextSnippet CopyMorph(string newText)
		{
			TextSnippet textSnippet = (TextSnippet)base.MemberwiseClone();
			textSnippet.Text = newText;
			return textSnippet;
		}

		// Token: 0x06001F38 RID: 7992 RVA: 0x005236D5 File Offset: 0x005218D5
		public override string ToString()
		{
			return "Text: " + this.Text + " | OriginalText: " + this.TextOriginal;
		}

		// Token: 0x04001A7E RID: 6782
		public string Text;

		// Token: 0x04001A7F RID: 6783
		public string TextOriginal;

		// Token: 0x04001A80 RID: 6784
		public Color Color = Color.White;

		// Token: 0x04001A81 RID: 6785
		public bool CheckForHover;

		// Token: 0x04001A82 RID: 6786
		public bool DeleteWhole;

		// Token: 0x04001A83 RID: 6787
		public bool UseRawColor;
	}
}
