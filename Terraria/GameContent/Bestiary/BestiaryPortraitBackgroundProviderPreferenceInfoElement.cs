using System;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x0200074D RID: 1869
	public class BestiaryPortraitBackgroundProviderPreferenceInfoElement : IPreferenceProviderElement, IBestiaryInfoElement
	{
		// Token: 0x06003A6A RID: 14954 RVA: 0x005FC7A5 File Offset: 0x005FA9A5
		public BestiaryPortraitBackgroundProviderPreferenceInfoElement(IBestiaryBackgroundImagePathAndColorProvider preferredProvider)
		{
			this._preferredProvider = preferredProvider;
		}

		// Token: 0x06003A6B RID: 14955 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			return null;
		}

		// Token: 0x06003A6C RID: 14956 RVA: 0x005FC7B4 File Offset: 0x005FA9B4
		public bool Matches(IBestiaryBackgroundImagePathAndColorProvider provider)
		{
			return provider == this._preferredProvider;
		}

		// Token: 0x06003A6D RID: 14957 RVA: 0x005FC7BF File Offset: 0x005FA9BF
		public IBestiaryBackgroundImagePathAndColorProvider GetPreferredProvider()
		{
			return this._preferredProvider;
		}

		// Token: 0x04006718 RID: 26392
		private IBestiaryBackgroundImagePathAndColorProvider _preferredProvider;
	}
}
