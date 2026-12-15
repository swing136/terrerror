using System;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009C9 RID: 2505
	public class RareSpawnBestiaryInfoElement : IBestiaryInfoElement, IProvideSearchFilterString
	{
		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06004BCD RID: 19405 RVA: 0x006BC56A File Offset: 0x006BA76A
		// (set) Token: 0x06004BCE RID: 19406 RVA: 0x006BC572 File Offset: 0x006BA772
		public int RarityLevel { get; private set; }

		// Token: 0x06004BCF RID: 19407 RVA: 0x006BC57B File Offset: 0x006BA77B
		public RareSpawnBestiaryInfoElement(int rarityLevel)
		{
			this.RarityLevel = rarityLevel;
		}

		// Token: 0x06004BD0 RID: 19408 RVA: 0x00323B1B File Offset: 0x00321D1B
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			return null;
		}

		// Token: 0x06004BD1 RID: 19409 RVA: 0x006BC58A File Offset: 0x006BA78A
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
