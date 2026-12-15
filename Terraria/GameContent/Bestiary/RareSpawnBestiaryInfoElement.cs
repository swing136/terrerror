using System;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000748 RID: 1864
	public class RareSpawnBestiaryInfoElement : IBestiaryInfoElement, IProvideSearchFilterString
	{
		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06003A53 RID: 14931 RVA: 0x005FC4DA File Offset: 0x005FA6DA
		// (set) Token: 0x06003A54 RID: 14932 RVA: 0x005FC4E2 File Offset: 0x005FA6E2
		public int RarityLevel { get; private set; }

		// Token: 0x06003A55 RID: 14933 RVA: 0x005FC4EB File Offset: 0x005FA6EB
		public RareSpawnBestiaryInfoElement(int rarityLevel)
		{
			this.RarityLevel = rarityLevel;
		}

		// Token: 0x06003A56 RID: 14934 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			return null;
		}

		// Token: 0x06003A57 RID: 14935 RVA: 0x005FC4FA File Offset: 0x005FA6FA
		public string GetSearchString(ref BestiaryUICollectionInfo info)
		{
			if (info.UnlockState == BestiaryEntryUnlockState.NotKnownAtAll_0)
			{
				return null;
			}
			return Language.GetText("BestiaryInfo.IsRare").Value;
		}
	}
}
