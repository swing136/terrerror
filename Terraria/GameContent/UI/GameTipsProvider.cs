using System;
using System.Collections.Generic;
using Terraria.GameInput;
using Terraria.Localization;

namespace Terraria.GameContent.UI
{
	// Token: 0x02000789 RID: 1929
	public class GameTipsProvider : ITipProvider
	{
		// Token: 0x06003B9F RID: 15263 RVA: 0x0060541C File Offset: 0x0060361C
		public GameTipsProvider()
		{
			this._tipsDefault = Language.FindAll(Lang.CreateDialogFilter("LoadingTips_Default.", false));
			this._tipsGamepad = Language.FindAll(Lang.CreateDialogFilter("LoadingTips_GamePad.", false));
			this._tipsKeyboard = Language.FindAll(Lang.CreateDialogFilter("LoadingTips_Keyboard.", false));
			this._lastTip = null;
		}

		// Token: 0x06003BA0 RID: 15264 RVA: 0x00605478 File Offset: 0x00603678
		public LocalizedText RollAvailableTip()
		{
			List<LocalizedText> list = new List<LocalizedText>();
			list.AddRange(this._tipsDefault);
			if (PlayerInput.UsingGamepad)
			{
				list.AddRange(this._tipsGamepad);
			}
			else
			{
				list.AddRange(this._tipsKeyboard);
			}
			do
			{
				list.Remove(this._lastTip);
				if (list.Count == 0)
				{
					this._lastTip = LocalizedText.Empty;
				}
				else
				{
					this._lastTip = list[Main.rand.Next(list.Count)];
				}
			}
			while (!this._lastTip.ConditionsMet);
			return this._lastTip;
		}

		// Token: 0x040067FD RID: 26621
		private LocalizedText[] _tipsDefault;

		// Token: 0x040067FE RID: 26622
		private LocalizedText[] _tipsGamepad;

		// Token: 0x040067FF RID: 26623
		private LocalizedText[] _tipsKeyboard;

		// Token: 0x04006800 RID: 26624
		private LocalizedText _lastTip;
	}
}
