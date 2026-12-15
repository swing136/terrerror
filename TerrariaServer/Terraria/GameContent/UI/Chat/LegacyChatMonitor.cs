using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI.Chat
{
	// Token: 0x020006BA RID: 1722
	public class LegacyChatMonitor : IChatMonitor
	{
		// Token: 0x06003C3F RID: 15423 RVA: 0x0061FBA4 File Offset: 0x0061DDA4
		public LegacyChatMonitor()
		{
			this.showCount = 10;
			this.numChatLines = 500;
			this.chatLength = 600;
			this.chatLine = new ChatLine[this.numChatLines];
			for (int i = 0; i < this.numChatLines; i++)
			{
				this.chatLine[i] = new ChatLine();
			}
		}

		// Token: 0x06003C40 RID: 15424 RVA: 0x0061FC04 File Offset: 0x0061DE04
		public void Clear()
		{
			for (int i = 0; i < this.numChatLines; i++)
			{
				this.chatLine[i] = new ChatLine();
			}
		}

		// Token: 0x06003C41 RID: 15425 RVA: 0x0061FC2F File Offset: 0x0061DE2F
		public void ResetOffset()
		{
			this.startChatLine = 0;
		}

		// Token: 0x06003C42 RID: 15426 RVA: 0x0061FC38 File Offset: 0x0061DE38
		public void Update()
		{
			for (int i = 0; i < this.numChatLines; i++)
			{
				this.chatLine[i].UpdateTimeLeft();
			}
		}

		// Token: 0x06003C43 RID: 15427 RVA: 0x0061FC64 File Offset: 0x0061DE64
		public void Offset(int linesOffset)
		{
			this.showCount = (int)((float)(Main.screenHeight / 3) / FontAssets.MouseText.Value.MeasureString("1").Y) - 1;
			if (linesOffset == 1)
			{
				this.startChatLine++;
				if (this.startChatLine + this.showCount >= this.numChatLines - 1)
				{
					this.startChatLine = this.numChatLines - this.showCount - 1;
				}
				if (this.chatLine[this.startChatLine + this.showCount].originalText == "")
				{
					this.startChatLine--;
					return;
				}
			}
			else if (linesOffset == -1)
			{
				this.startChatLine--;
				if (this.startChatLine < 0)
				{
					this.startChatLine = 0;
				}
			}
		}

		// Token: 0x06003C44 RID: 15428 RVA: 0x0061FD30 File Offset: 0x0061DF30
		public void NewText(string newText, byte R = 255, byte G = 255, byte B = 255)
		{
			this.NewTextMultiline(newText, false, new Color((int)R, (int)G, (int)B), -1);
		}

		// Token: 0x06003C45 RID: 15429 RVA: 0x0061FD44 File Offset: 0x0061DF44
		public void NewTextInternal(string newText, byte R = 255, byte G = 255, byte B = 255, bool force = false)
		{
			int num = 80;
			if (!force && newText.Length > num)
			{
				string text = this.TrimIntoMultipleLines(R, G, B, num, newText);
				if (text.Length > 0)
				{
					this.NewTextInternal(text, R, G, B, true);
				}
				return;
			}
			for (int i = this.numChatLines - 1; i > 0; i--)
			{
				this.chatLine[i].Copy(this.chatLine[i - 1]);
			}
			this.chatLine[0].color = new Color((int)R, (int)G, (int)B);
			this.chatLine[0].originalText = newText;
			this.chatLine[0].parsedText = ChatManager.ParseMessage(this.chatLine[0].originalText, this.chatLine[0].color).ToArray();
			this.chatLine[0].showTime = this.chatLength;
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x06003C46 RID: 15430 RVA: 0x0061FE30 File Offset: 0x0061E030
		private string TrimIntoMultipleLines(byte R, byte G, byte B, int maxTextSize, string oldText)
		{
			while (oldText.Length > maxTextSize)
			{
				int num = maxTextSize;
				int num2 = num;
				while (oldText.Substring(num2, 1) != " ")
				{
					num2--;
					if (num2 < 1)
					{
						break;
					}
				}
				if (num2 == 0)
				{
					while (oldText.Substring(num, 1) != " ")
					{
						num++;
						if (num >= oldText.Length - 1)
						{
							break;
						}
					}
				}
				else
				{
					num = num2;
				}
				if (num >= oldText.Length - 1)
				{
					num = oldText.Length;
				}
				string text = Utils.TrimUserString(oldText, num);
				this.NewTextInternal(text, R, G, B, true);
				oldText = oldText.Substring(text.Length);
				if (oldText.Length > 0)
				{
					while (oldText.Substring(0, 1) == " ")
					{
						oldText = oldText.Substring(1);
					}
				}
			}
			return oldText;
		}

		// Token: 0x06003C47 RID: 15431 RVA: 0x0061FF08 File Offset: 0x0061E108
		public void NewTextMultiline(string text, bool force = false, Color c = default(Color), int WidthLimit = -1)
		{
			if (c == default(Color))
			{
				c = Color.White;
			}
			List<List<TextSnippet>> list;
			if (WidthLimit != -1)
			{
				list = Utils.WordwrapStringSmart(text, c, FontAssets.MouseText.Value, (float)WidthLimit, 10);
			}
			else
			{
				list = Utils.WordwrapStringSmart(text, c, FontAssets.MouseText.Value, (float)Main.ChatLineWidthLimit, 10);
			}
			for (int i = 0; i < list.Count; i++)
			{
				this.NewText(list[i]);
			}
		}

		// Token: 0x06003C48 RID: 15432 RVA: 0x0061FF84 File Offset: 0x0061E184
		public void NewText(List<TextSnippet> snippets)
		{
			for (int i = this.numChatLines - 1; i > 0; i--)
			{
				this.chatLine[i].Copy(this.chatLine[i - 1]);
			}
			this.chatLine[0].originalText = "this is a hack because draw checks length is higher than 0";
			this.chatLine[0].parsedText = snippets.ToArray();
			this.chatLine[0].showTime = this.chatLength;
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x06003C49 RID: 15433 RVA: 0x00620008 File Offset: 0x0061E208
		public void DrawChat(bool drawingPlayerChat)
		{
			int num = this.startChatLine;
			int num2 = this.startChatLine + this.showCount;
			if (num2 >= this.numChatLines)
			{
				num2 = --this.numChatLines;
				num = num2 - this.showCount;
			}
			int num3 = 0;
			int num4 = -1;
			int num5 = -1;
			for (int i = num; i < num2; i++)
			{
				if (drawingPlayerChat || (this.chatLine[i].showTime > 0 && this.chatLine[i].parsedText.Length != 0))
				{
					int num6 = -1;
					ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, this.chatLine[i].parsedText, new Vector2(88f, (float)(Main.screenHeight - 30 - 28 - num3 * 21)), 0f, Vector2.Zero, Vector2.One, out num6, -1f, 2f);
					if (num6 >= 0)
					{
						num4 = i;
						num5 = num6;
					}
				}
				num3++;
			}
			if (num4 > -1 && !PlayerInput.IgnoreMouseInterface)
			{
				this.chatLine[num4].parsedText[num5].OnHover();
				Main.LocalPlayer.mouseInterface = true;
				if (Main.mouseLeft && Main.mouseLeftRelease)
				{
					this.chatLine[num4].parsedText[num5].OnClick();
				}
			}
		}

		// Token: 0x04006ACD RID: 27341
		private int numChatLines;

		// Token: 0x04006ACE RID: 27342
		private ChatLine[] chatLine;

		// Token: 0x04006ACF RID: 27343
		private int chatLength;

		// Token: 0x04006AD0 RID: 27344
		private int showCount;

		// Token: 0x04006AD1 RID: 27345
		private int startChatLine;
	}
}
