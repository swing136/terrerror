using System;
using ReLogic.Content;
using Terraria.Localization;

namespace Terraria.GameContent
{
	// Token: 0x0200056F RID: 1391
	public class ContentRejectionFromSize : IRejectionReason
	{
		// Token: 0x060031A4 RID: 12708 RVA: 0x005C6E17 File Offset: 0x005C5017
		public ContentRejectionFromSize(int neededWidth, int neededHeight, int actualWidth, int actualHeight)
		{
			this._neededWidth = neededWidth;
			this._neededHeight = neededHeight;
			this._actualWidth = actualWidth;
			this._actualHeight = actualHeight;
		}

		// Token: 0x060031A5 RID: 12709 RVA: 0x005C6E3C File Offset: 0x005C503C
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

		// Token: 0x040060FF RID: 24831
		private int _neededWidth;

		// Token: 0x04006100 RID: 24832
		private int _neededHeight;

		// Token: 0x04006101 RID: 24833
		private int _actualWidth;

		// Token: 0x04006102 RID: 24834
		private int _actualHeight;
	}
}
