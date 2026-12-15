using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Terraria.GameInput;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI.Chat
{
	// Token: 0x020006BB RID: 1723
	public class RemadeChatMonitor : IChatMonitor
	{
		// Token: 0x06003C4A RID: 15434 RVA: 0x0062014B File Offset: 0x0061E34B
		public RemadeChatMonitor()
		{
			this._showCount = 10;
			this._startChatLine = 0;
			this._messages = new List<ChatMessageContainer>();
		}

		// Token: 0x06003C4B RID: 15435 RVA: 0x0062016D File Offset: 0x0061E36D
		public void NewText(string newText, byte R = 255, byte G = 255, byte B = 255)
		{
			this.AddNewMessage(newText, new Color((int)R, (int)G, (int)B), -1);
		}

		// Token: 0x06003C4C RID: 15436 RVA: 0x00620180 File Offset: 0x0061E380
		public void NewTextMultiline(string text, bool force = false, Color c = default(Color), int WidthLimit = -1)
		{
			this.AddNewMessage(text, c, WidthLimit);
		}

		// Token: 0x06003C4D RID: 15437 RVA: 0x0062018C File Offset: 0x0061E38C
		public void AddNewMessage(string text, Color color, int widthLimitInPixels = -1)
		{
			Trace.WriteLine("[chat] " + text);
			if (Main.dedServ)
			{
				return;
			}
			ChatMessageContainer chatMessageContainer = new ChatMessageContainer();
			chatMessageContainer.SetContents(text, color, widthLimitInPixels);
			this._messages.Insert(0, chatMessageContainer);
			while (this._messages.Count > 500)
			{
				this._messages.RemoveAt(this._messages.Count - 1);
			}
		}

		// Token: 0x06003C4E RID: 15438 RVA: 0x006201FC File Offset: 0x0061E3FC
		public void DrawChat(bool drawingPlayerChat)
		{
			int num = this._startChatLine;
			int num2 = 0;
			int num3 = 0;
			while (num > 0 && num2 < this._messages.Count)
			{
				int num4 = Math.Min(num, this._messages[num2].LineCount);
				num -= num4;
				num3 += num4;
				if (num3 == this._messages[num2].LineCount)
				{
					num3 = 0;
					num2++;
				}
			}
			int num5 = 0;
			int? num6 = null;
			int snippetIndex = -1;
			int? num7 = null;
			int num8 = -1;
			while (num5 < this._showCount && num2 < this._messages.Count)
			{
				ChatMessageContainer chatMessageContainer = this._messages[num2];
				if (!chatMessageContainer.Prepared || !(drawingPlayerChat | chatMessageContainer.CanBeShownWhenChatIsClosed))
				{
					break;
				}
				TextSnippet[] snippetWithInversedIndex = chatMessageContainer.GetSnippetWithInversedIndex(num3);
				ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, snippetWithInversedIndex, new Vector2(88f, (float)(Main.screenHeight - 30 - 28 - num5 * 22)), 0f, Vector2.Zero, Vector2.One, out num8, -1f, 2f);
				if (num8 >= 0)
				{
					num7 = new int?(num8);
					num6 = new int?(num2);
					snippetIndex = num3;
				}
				num5++;
				num3++;
				if (num3 >= chatMessageContainer.LineCount)
				{
					num3 = 0;
					num2++;
				}
			}
			if (num6 != null && num7 != null && !PlayerInput.IgnoreMouseInterface)
			{
				TextSnippet[] snippetWithInversedIndex2 = this._messages[num6.Value].GetSnippetWithInversedIndex(snippetIndex);
				snippetWithInversedIndex2[num7.Value].OnHover();
				Main.LocalPlayer.mouseInterface = true;
				if (Main.mouseLeft && Main.mouseLeftRelease)
				{
					snippetWithInversedIndex2[num7.Value].OnClick();
				}
			}
		}

		// Token: 0x06003C4F RID: 15439 RVA: 0x006203B6 File Offset: 0x0061E5B6
		public void Clear()
		{
			this._messages.Clear();
		}

		// Token: 0x06003C50 RID: 15440 RVA: 0x006203C4 File Offset: 0x0061E5C4
		public void Update()
		{
			if (this._lastChatWidthLimit != Main.ChatLineWidthLimit)
			{
				this._lastChatWidthLimit = Main.ChatLineWidthLimit;
				foreach (ChatMessageContainer chatMessageContainer in this._messages)
				{
					chatMessageContainer.OnWidthLimitChanged();
				}
			}
			foreach (ChatMessageContainer chatMessageContainer2 in this._messages)
			{
				chatMessageContainer2.Update();
			}
		}

		// Token: 0x06003C51 RID: 15441 RVA: 0x0062046C File Offset: 0x0061E66C
		public void Offset(int linesOffset)
		{
			this._startChatLine += linesOffset;
			this.ClampMessageIndex();
		}

		// Token: 0x06003C52 RID: 15442 RVA: 0x00620484 File Offset: 0x0061E684
		private void ClampMessageIndex()
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = this._startChatLine + this._showCount;
			while (num < num4 && num2 < this._messages.Count)
			{
				int num5 = Math.Min(num4 - num, this._messages[num2].LineCount);
				num += num5;
				if (num < num4)
				{
					num2++;
					num3 = 0;
				}
				else
				{
					num3 = num5;
				}
			}
			int num6 = this._showCount;
			while (num6 > 0 && num > 0)
			{
				num3--;
				num6--;
				num--;
				if (num3 < 0)
				{
					num2--;
					if (num2 == -1)
					{
						break;
					}
					num3 = this._messages[num2].LineCount - 1;
				}
			}
			this._startChatLine = num;
		}

		// Token: 0x06003C53 RID: 15443 RVA: 0x00620530 File Offset: 0x0061E730
		public void ResetOffset()
		{
			this._startChatLine = 0;
		}

		// Token: 0x04006AD2 RID: 27346
		private const int MaxMessages = 500;

		// Token: 0x04006AD3 RID: 27347
		private int _showCount;

		// Token: 0x04006AD4 RID: 27348
		private int _startChatLine;

		// Token: 0x04006AD5 RID: 27349
		private List<ChatMessageContainer> _messages;

		// Token: 0x04006AD6 RID: 27350
		private int _lastChatWidthLimit;
	}
}
