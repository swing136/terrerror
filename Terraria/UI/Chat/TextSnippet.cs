using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.UI.Chat
{
	// Token: 0x020002AB RID: 683
	public class TextSnippet
	{
		// Token: 0x060022E7 RID: 8935 RVA: 0x0054ADE2 File Offset: 0x00548FE2
		public TextSnippet(string text = "")
		{
			this.Text = text;
			this.TextOriginal = text;
		}

		// Token: 0x060022E8 RID: 8936 RVA: 0x0054AE03 File Offset: 0x00549003
		public TextSnippet(string text, Color color)
		{
			this.Text = text;
			this.TextOriginal = text;
			this.Color = color;
		}

		// Token: 0x060022E9 RID: 8937 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void OnHover()
		{
		}

		// Token: 0x060022EA RID: 8938 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void OnClick()
		{
		}

		// Token: 0x060022EB RID: 8939 RVA: 0x0054AE2B File Offset: 0x0054902B
		public virtual Color GetVisibleColor()
		{
			if (this.UseRawColor)
			{
				return this.Color;
			}
			return ChatManager.WaveColor(this.Color);
		}

		// Token: 0x060022EC RID: 8940 RVA: 0x0054AE47 File Offset: 0x00549047
		public virtual bool UniqueDraw(bool justCheckingSize, out Vector2 size, SpriteBatch spriteBatch, Vector2 position = default(Vector2), Color color = default(Color), float scale = 1f)
		{
			size = Vector2.Zero;
			return false;
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x0054AE55 File Offset: 0x00549055
		public virtual TextSnippet CopyMorph(string newText)
		{
			TextSnippet textSnippet = (TextSnippet)base.MemberwiseClone();
			textSnippet.Text = newText;
			return textSnippet;
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x0054AE69 File Offset: 0x00549069
		public override string ToString()
		{
			return "Text: " + this.Text + " | OriginalText: " + this.TextOriginal;
		}

		// Token: 0x04001CF6 RID: 7414
		public string Text;

		// Token: 0x04001CF7 RID: 7415
		public string TextOriginal;

		// Token: 0x04001CF8 RID: 7416
		public Color Color = Color.White;

		// Token: 0x04001CF9 RID: 7417
		public bool CheckForHover;

		// Token: 0x04001CFA RID: 7418
		public bool DeleteWhole;

		// Token: 0x04001CFB RID: 7419
		public bool UseRawColor;
	}
}
