using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.GameContent;

namespace Terraria.UI.Chat
{
	// Token: 0x020002A5 RID: 677
	public class ChatMessageContainer
	{
		// Token: 0x060022BB RID: 8891 RVA: 0x00549CA0 File Offset: 0x00547EA0
		public void SetContents(string text, Color color, int widthLimitInPixels)
		{
			this.OriginalText = text;
			this._color = color;
			this._widthLimitInPixels = widthLimitInPixels;
			this._parsedText = new List<TextSnippet[]>();
			this._timeLeft = 600;
			this.Refresh();
		}

		// Token: 0x060022BC RID: 8892 RVA: 0x00549CD3 File Offset: 0x00547ED3
		public void OnWidthLimitChanged()
		{
			if (this._widthLimitInPixels == -1)
			{
				this._prepared = false;
			}
		}

		// Token: 0x060022BD RID: 8893 RVA: 0x00549CE5 File Offset: 0x00547EE5
		public void Update()
		{
			if (this._timeLeft > 0)
			{
				this._timeLeft--;
			}
			this.Refresh();
		}

		// Token: 0x060022BE RID: 8894 RVA: 0x00549D04 File Offset: 0x00547F04
		public TextSnippet[] GetSnippetWithInversedIndex(int snippetIndex)
		{
			int index = this._parsedText.Count - 1 - snippetIndex;
			return this._parsedText[index];
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060022BF RID: 8895 RVA: 0x00549D2D File Offset: 0x00547F2D
		public int LineCount
		{
			get
			{
				return this._parsedText.Count;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060022C0 RID: 8896 RVA: 0x00549D3A File Offset: 0x00547F3A
		public bool CanBeShownWhenChatIsClosed
		{
			get
			{
				return this._timeLeft > 0;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060022C1 RID: 8897 RVA: 0x00549D45 File Offset: 0x00547F45
		public bool Prepared
		{
			get
			{
				return this._prepared;
			}
		}

		// Token: 0x060022C2 RID: 8898 RVA: 0x00549D50 File Offset: 0x00547F50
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

		// Token: 0x04001CD1 RID: 7377
		public string OriginalText;

		// Token: 0x04001CD2 RID: 7378
		private bool _prepared;

		// Token: 0x04001CD3 RID: 7379
		private List<TextSnippet[]> _parsedText;

		// Token: 0x04001CD4 RID: 7380
		private Color _color;

		// Token: 0x04001CD5 RID: 7381
		private int _widthLimitInPixels;

		// Token: 0x04001CD6 RID: 7382
		private int _timeLeft;
	}
}
