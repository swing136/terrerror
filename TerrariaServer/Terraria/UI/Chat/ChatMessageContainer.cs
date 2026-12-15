using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.GameContent;

namespace Terraria.UI.Chat
{
	// Token: 0x02000251 RID: 593
	public class ChatMessageContainer
	{
		// Token: 0x06001F05 RID: 7941 RVA: 0x0052250C File Offset: 0x0052070C
		public void SetContents(string text, Color color, int widthLimitInPixels)
		{
			this.OriginalText = text;
			this._color = color;
			this._widthLimitInPixels = widthLimitInPixels;
			this._parsedText = new List<TextSnippet[]>();
			this._timeLeft = 600;
			this.Refresh();
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x0052253F File Offset: 0x0052073F
		public void OnWidthLimitChanged()
		{
			if (this._widthLimitInPixels == -1)
			{
				this._prepared = false;
			}
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x00522551 File Offset: 0x00520751
		public void Update()
		{
			if (this._timeLeft > 0)
			{
				this._timeLeft--;
			}
			this.Refresh();
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x00522570 File Offset: 0x00520770
		public TextSnippet[] GetSnippetWithInversedIndex(int snippetIndex)
		{
			int index = this._parsedText.Count - 1 - snippetIndex;
			return this._parsedText[index];
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06001F09 RID: 7945 RVA: 0x00522599 File Offset: 0x00520799
		public int LineCount
		{
			get
			{
				return this._parsedText.Count;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06001F0A RID: 7946 RVA: 0x005225A6 File Offset: 0x005207A6
		public bool CanBeShownWhenChatIsClosed
		{
			get
			{
				return this._timeLeft > 0;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06001F0B RID: 7947 RVA: 0x005225B1 File Offset: 0x005207B1
		public bool Prepared
		{
			get
			{
				return this._prepared;
			}
		}

		// Token: 0x06001F0C RID: 7948 RVA: 0x005225BC File Offset: 0x005207BC
		private void Refresh()
		{
			if (this._prepared)
			{
				return;
			}
			this._prepared = true;
			int num = this._widthLimitInPixels;
			if (num == -1)
			{
				num = Main.ChatLineWidthLimit;
			}
			List<List<TextSnippet>> list = Utils.WordwrapStringSmart(this.OriginalText, this._color, FontAssets.MouseText.Value, (float)num, 10);
			this._parsedText.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				this._parsedText.Add(list[i].ToArray());
			}
		}

		// Token: 0x04001A59 RID: 6745
		public string OriginalText;

		// Token: 0x04001A5A RID: 6746
		private bool _prepared;

		// Token: 0x04001A5B RID: 6747
		private List<TextSnippet[]> _parsedText;

		// Token: 0x04001A5C RID: 6748
		private Color _color;

		// Token: 0x04001A5D RID: 6749
		private int _widthLimitInPixels;

		// Token: 0x04001A5E RID: 6750
		private int _timeLeft;
	}
}
