using System;
using Terraria.Localization;

namespace Terraria.GameContent.UI
{
	// Token: 0x020005CE RID: 1486
	public class CharacterCreationTipsProvider : ITipProvider
	{
		// Token: 0x060033EE RID: 13294 RVA: 0x005D9CB5 File Offset: 0x005D7EB5
		public LocalizedText RollAvailableTip()
		{
			return Language.SelectRandom(Lang.CreateDialogFilter("LoadingTips_CharacterCreation.", true), null);
		}
	}
}
