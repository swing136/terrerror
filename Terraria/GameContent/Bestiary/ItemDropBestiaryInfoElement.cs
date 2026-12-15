using System;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000754 RID: 1876
	public class ItemDropBestiaryInfoElement : IItemBestiaryInfoElement, IBestiaryInfoElement, IProvideSearchFilterString
	{
		// Token: 0x06003A8A RID: 14986 RVA: 0x005FC936 File Offset: 0x005FAB36
		public ItemDropBestiaryInfoElement(DropRateInfo info)
		{
			this._droprateInfo = info;
		}

		// Token: 0x06003A8B RID: 14987 RVA: 0x005FC948 File Offset: 0x005FAB48
		public virtual UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			bool flag = ItemDropBestiaryInfoElement.ShouldShowItem(ref this._droprateInfo);
			if (info.UnlockState < BestiaryEntryUnlockState.CanShowStats_2)
			{
				flag = false;
			}
			if (!flag)
			{
				return null;
			}
			return new UIBestiaryInfoItemLine(this._droprateInfo, info, 1f);
		}

		// Token: 0x06003A8C RID: 14988 RVA: 0x005FC984 File Offset: 0x005FAB84
		private static bool ShouldShowItem(ref DropRateInfo dropRateInfo)
		{
			bool result = true;
			if (dropRateInfo.conditions != null && dropRateInfo.conditions.Count > 0)
			{
				for (int i = 0; i < dropRateInfo.conditions.Count; i++)
				{
					if (!dropRateInfo.conditions[i].CanShowItemDropInUI())
					{
						result = false;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x06003A8D RID: 14989 RVA: 0x005FC9D8 File Offset: 0x005FABD8
		public string GetSearchString(ref BestiaryUICollectionInfo info)
		{
			bool flag = ItemDropBestiaryInfoElement.ShouldShowItem(ref this._droprateInfo);
			if (info.UnlockState < BestiaryEntryUnlockState.CanShowStats_2)
			{
				flag = false;
			}
			if (!flag)
			{
				return null;
			}
			return ContentSamples.ItemsByType[this._droprateInfo.itemId].Name;
		}

		// Token: 0x04006725 RID: 26405
		protected DropRateInfo _droprateInfo;
	}
}
