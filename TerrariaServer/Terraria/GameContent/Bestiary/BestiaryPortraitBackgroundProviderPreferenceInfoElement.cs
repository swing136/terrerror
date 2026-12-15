using System;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009CE RID: 2510
	public class BestiaryPortraitBackgroundProviderPreferenceInfoElement : IPreferenceProviderElement, IBestiaryInfoElement
	{
		// Token: 0x06004BE4 RID: 19428 RVA: 0x006BC835 File Offset: 0x006BAA35
		public BestiaryPortraitBackgroundProviderPreferenceInfoElement(IBestiaryBackgroundImagePathAndColorProvider preferredProvider)
		{
			this._preferredProvider = preferredProvider;
		}

		// Token: 0x06004BE5 RID: 19429 RVA: 0x00323B1B File Offset: 0x00321D1B
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			return null;
		}

		// Token: 0x06004BE6 RID: 19430 RVA: 0x006BC844 File Offset: 0x006BAA44
		public bool Matches(IBestiaryBackgroundImagePathAndColorProvider provider)
		{
			return provider == this._preferredProvider;
		}

		// Token: 0x06004BE7 RID: 19431 RVA: 0x006BC84F File Offset: 0x006BAA4F
		public IBestiaryBackgroundImagePathAndColorProvider GetPreferredProvider()
		{
			return this._preferredProvider;
		}

		// Token: 0x0400741A RID: 29722
		private IBestiaryBackgroundImagePathAndColorProvider _preferredProvider;
	}
}
