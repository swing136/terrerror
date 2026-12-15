using System;
using System.Collections.Generic;
using Terraria.GameInput;
using Terraria.Localization;

namespace Terraria.GameContent.UI
{
	// Token: 0x020005CD RID: 1485
	public class GameTipsProvider : ITipProvider
	{
		// Token: 0x060033EC RID: 13292 RVA: 0x005D9BC8 File Offset: 0x005D7DC8
		public GameTipsProvider()
		{
			this._tipsDefault = Language.FindAll(Lang.CreateDialogFilter("LoadingTips_Default.", false));
			this._tipsGamepad = Language.FindAll(Lang.CreateDialogFilter("LoadingTips_GamePad.", false));
			this._tipsKeyboard = Language.FindAll(Lang.CreateDialogFilter("LoadingTips_Keyboard.", false));
			this._lastTip = null;
		}

		// Token: 0x060033ED RID: 13293 RVA: 0x005D9C24 File Offset: 0x005D7E24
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

		// Token: 0x040063B6 RID: 25526
		private LocalizedText[] _tipsDefault;

		// Token: 0x040063B7 RID: 25527
		private LocalizedText[] _tipsGamepad;

		// Token: 0x040063B8 RID: 25528
		private LocalizedText[] _tipsKeyboard;

		// Token: 0x040063B9 RID: 25529
		private LocalizedText _lastTip;
	}
}
