using System;
using Terraria.GameInput;

namespace Terraria.GameContent.UI
{
	// Token: 0x020005C1 RID: 1473
	public class TextDisplayCache
	{
		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x060033AB RID: 13227 RVA: 0x005D7081 File Offset: 0x005D5281
		// (set) Token: 0x060033AC RID: 13228 RVA: 0x005D7089 File Offset: 0x005D5289
		public string[] TextLines { get; private set; }

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x060033AD RID: 13229 RVA: 0x005D7092 File Offset: 0x005D5292
		// (set) Token: 0x060033AE RID: 13230 RVA: 0x005D709A File Offset: 0x005D529A
		public int AmountOfLines { get; private set; }

		// Token: 0x060033AF RID: 13231 RVA: 0x005D70A4 File Offset: 0x005D52A4
		public void PrepareCache(string text)
		{
			if (!(false | Main.screenWidth != this._lastScreenWidth | Main.screenHeight != this._lastScreenHeight | this._originalText != text | PlayerInput.CurrentInputMode != this._lastInputMode))
			{
				return;
			}
			this._lastScreenWidth = Main.screenWidth;
			this._lastScreenHeight = Main.screenHeight;
			this._originalText = text;
			this._lastInputMode = PlayerInput.CurrentInputMode;
			int amountOfLines;
			this.TextLines = Utils.WordwrapString(text, FontAssets.MouseText.Value, 460, 10, out amountOfLines);
			this.AmountOfLines = amountOfLines;
		}

		// Token: 0x0400637E RID: 25470
		private string _originalText;

		// Token: 0x0400637F RID: 25471
		private int _lastScreenWidth;

		// Token: 0x04006380 RID: 25472
		private int _lastScreenHeight;

		// Token: 0x04006381 RID: 25473
		private InputMode _lastInputMode;
	}
}
