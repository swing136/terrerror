using System;
using Microsoft.Xna.Framework;

namespace Terraria.UI.Chat
{
	// Token: 0x020002A4 RID: 676
	public class ChatLine
	{
		// Token: 0x060022B7 RID: 8887 RVA: 0x00549BED File Offset: 0x00547DED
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

		// Token: 0x060022B8 RID: 8888 RVA: 0x00549C18 File Offset: 0x00547E18
		public void Copy(ChatLine other)
		{
			this.needsParsing = other.needsParsing;
			this.parsingPixelLimit = other.parsingPixelLimit;
			this.originalText = other.originalText;
			this.parsedText = other.parsedText;
			this.showTime = other.showTime;
			this.color = other.color;
		}

		// Token: 0x060022B9 RID: 8889 RVA: 0x00549C6D File Offset: 0x00547E6D
		public void FlagAsNeedsReprocessing()
		{
			this.needsParsing = true;
		}

		// Token: 0x04001CCB RID: 7371
		public Color color = Color.White;

		// Token: 0x04001CCC RID: 7372
		public int showTime;

		// Token: 0x04001CCD RID: 7373
		public string originalText = "";

		// Token: 0x04001CCE RID: 7374
		public TextSnippet[] parsedText = new TextSnippet[0];

		// Token: 0x04001CCF RID: 7375
		private int? parsingPixelLimit;

		// Token: 0x04001CD0 RID: 7376
		private bool needsParsing;
	}
}
