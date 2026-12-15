using System;
using ReLogic.Content;
using Terraria.Localization;

namespace Terraria.GameContent
{
	// Token: 0x02000585 RID: 1413
	public class ContentRejectionFromSize : IRejectionReason
	{
		// Token: 0x060031F1 RID: 12785 RVA: 0x005CB44F File Offset: 0x005C964F
		public ContentRejectionFromSize(int neededWidth, int neededHeight, int actualWidth, int actualHeight)
		{
			this._neededWidth = neededWidth;
			this._neededHeight = neededHeight;
			this._actualWidth = actualWidth;
			this._actualHeight = actualHeight;
		}

		// Token: 0x060031F2 RID: 12786 RVA: 0x005CB474 File Offset: 0x005C9674
		public string GetReason()
		{
			return Language.GetTextValueWith("AssetRejections.BadSize", new
			{
				NeededWidth = this._neededWidth,
				NeededHeight = this._neededHeight,
				ActualWidth = this._actualWidth,
				ActualHeight = this._actualHeight
			});
		}

		// Token: 0x0400617D RID: 24957
		private int _neededWidth;

		// Token: 0x0400617E RID: 24958
		private int _neededHeight;

		// Token: 0x0400617F RID: 24959
		private int _actualWidth;

		// Token: 0x04006180 RID: 24960
		private int _actualHeight;
	}
}
