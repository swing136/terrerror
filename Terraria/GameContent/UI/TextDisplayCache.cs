using System;
using Terraria.GameInput;

namespace Terraria.GameContent.UI
{
	// Token: 0x02000777 RID: 1911
	public class TextDisplayCache
	{
		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06003B49 RID: 15177 RVA: 0x006013B5 File Offset: 0x005FF5B5
		// (set) Token: 0x06003B4A RID: 15178 RVA: 0x006013BD File Offset: 0x005FF5BD
		public string[] TextLines { get; private set; }

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06003B4B RID: 15179 RVA: 0x006013C6 File Offset: 0x005FF5C6
		// (set) Token: 0x06003B4C RID: 15180 RVA: 0x006013CE File Offset: 0x005FF5CE
		public int AmountOfLines { get; private set; }

		// Token: 0x06003B4D RID: 15181 RVA: 0x006013D8 File Offset: 0x005FF5D8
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

		// Token: 0x040067B4 RID: 26548
		private string _originalText;

		// Token: 0x040067B5 RID: 26549
		private int _lastScreenWidth;

		// Token: 0x040067B6 RID: 26550
		private int _lastScreenHeight;

		// Token: 0x040067B7 RID: 26551
		private InputMode _lastInputMode;
	}
}
