using System;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009E5 RID: 2533
	public class SearchAliasInfoElement : IBestiaryInfoElement, IProvideSearchFilterString
	{
		// Token: 0x06004C3B RID: 19515 RVA: 0x006BE1D1 File Offset: 0x006BC3D1
		public SearchAliasInfoElement(string alias)
		{
			this._alias = alias;
		}

		// Token: 0x06004C3C RID: 19516 RVA: 0x006BE1E0 File Offset: 0x006BC3E0
		public string GetSearchString(ref BestiaryUICollectionInfo info)
		{
			if (info.UnlockState == BestiaryEntryUnlockState.NotKnownAtAll_0)
			{
				return null;
			}
			return this._alias;
		}

		// Token: 0x06004C3D RID: 19517 RVA: 0x00323B1B File Offset: 0x00321D1B
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			return null;
		}

		// Token: 0x04007443 RID: 29763
		private readonly string _alias;
	}
}
