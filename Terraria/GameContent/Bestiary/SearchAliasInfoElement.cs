using System;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000764 RID: 1892
	public class SearchAliasInfoElement : IBestiaryInfoElement, IProvideSearchFilterString
	{
		// Token: 0x06003AC1 RID: 15041 RVA: 0x005FE141 File Offset: 0x005FC341
		public SearchAliasInfoElement(string alias)
		{
			this._alias = alias;
		}

		// Token: 0x06003AC2 RID: 15042 RVA: 0x005FE150 File Offset: 0x005FC350
		public string GetSearchString(ref BestiaryUICollectionInfo info)
		{
			if (info.UnlockState == BestiaryEntryUnlockState.NotKnownAtAll_0)
			{
				return null;
			}
			return this._alias;
		}

		// Token: 0x06003AC3 RID: 15043 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			return null;
		}

		// Token: 0x04006741 RID: 26433
		private readonly string _alias;
	}
}
