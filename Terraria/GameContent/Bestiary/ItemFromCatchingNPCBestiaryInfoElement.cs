using System;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000755 RID: 1877
	public class ItemFromCatchingNPCBestiaryInfoElement : IItemBestiaryInfoElement, IBestiaryInfoElement, IProvideSearchFilterString
	{
		// Token: 0x06003A8E RID: 14990 RVA: 0x005FCA1B File Offset: 0x005FAC1B
		public ItemFromCatchingNPCBestiaryInfoElement(int itemId)
		{
			this._itemType = itemId;
		}

		// Token: 0x06003A8F RID: 14991 RVA: 0x005FCA2A File Offset: 0x005FAC2A
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			if (info.UnlockState < BestiaryEntryUnlockState.CanShowDropsWithoutDropRates_3)
			{
				return null;
			}
			return new UIBestiaryInfoLine<string>(("catch item #" + this._itemType) ?? "", 1f);
		}

		// Token: 0x06003A90 RID: 14992 RVA: 0x005FCA5F File Offset: 0x005FAC5F
		public string GetSearchString(ref BestiaryUICollectionInfo info)
		{
			if (info.UnlockState < BestiaryEntryUnlockState.CanShowDropsWithoutDropRates_3)
			{
				return null;
			}
			return ContentSamples.ItemsByType[this._itemType].Name;
		}

		// Token: 0x04006726 RID: 26406
		private int _itemType;
	}
}
