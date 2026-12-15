using System;
using Microsoft.Xna.Framework;

namespace Terraria.UI.Chat
{
	// Token: 0x02000250 RID: 592
	public class ChatLine
	{
		// Token: 0x06001F01 RID: 7937 RVA: 0x0052245C File Offset: 0x0052065C
		public void UpdateTimeLeft()
		{
			if (this.showTime > 0)
			{
				this.showTime--;
			}
			if (this.needsParsing)
			{
				this.needsParsing = false;
			}
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x00522484 File Offset: 0x00520684
		public void Copy(ChatLine other)
		{
			this.needsParsing = other.needsParsing;
			this.parsingPixelLimit = other.parsingPixelLimit;
			this.originalText = other.originalText;
			this.parsedText = other.parsedText;
			this.showTime = other.showTime;
			this.color = other.color;
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x005224D9 File Offset: 0x005206D9
		public void FlagAsNeedsReprocessing()
		{
			this.needsParsing = true;
		}

		// Token: 0x04001A53 RID: 6739
		public Color color = Color.White;

		// Token: 0x04001A54 RID: 6740
		public int showTime;

		// Token: 0x04001A55 RID: 6741
		public string originalText = "";

		// Token: 0x04001A56 RID: 6742
		public TextSnippet[] parsedText = new TextSnippet[0];

		// Token: 0x04001A57 RID: 6743
		private int? parsingPixelLimit;

		// Token: 0x04001A58 RID: 6744
		private bool needsParsing;
	}
}
