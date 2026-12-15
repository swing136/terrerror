using System;
using Terraria.Localization;

namespace Terraria.GameContent.UI
{
	// Token: 0x0200078A RID: 1930
	public class CharacterCreationTipsProvider : ITipProvider
	{
		// Token: 0x06003BA1 RID: 15265 RVA: 0x00605509 File Offset: 0x00603709
		public LocalizedText RollAvailableTip()
		{
			return Language.SelectRandom(Lang.CreateDialogFilter("LoadingTips_CharacterCreation.", true), null);
		}
	}
}
