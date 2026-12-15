using System;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009CF RID: 2511
	public class BestiaryPortraitBackgroundBasedOnWorldEvilProviderPreferenceInfoElement : IPreferenceProviderElement, IBestiaryInfoElement
	{
		// Token: 0x06004BE8 RID: 19432 RVA: 0x006BC857 File Offset: 0x006BAA57
		public BestiaryPortraitBackgroundBasedOnWorldEvilProviderPreferenceInfoElement(IBestiaryBackgroundImagePathAndColorProvider preferredProviderCorrupt, IBestiaryBackgroundImagePathAndColorProvider preferredProviderCrimson)
		{
			this._preferredProviderCorrupt = preferredProviderCorrupt;
			this._preferredProviderCrimson = preferredProviderCrimson;
		}

		// Token: 0x06004BE9 RID: 19433 RVA: 0x00323B1B File Offset: 0x00321D1B
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			return null;
		}

		// Token: 0x06004BEA RID: 19434 RVA: 0x006BC86D File Offset: 0x006BAA6D
		public bool Matches(IBestiaryBackgroundImagePathAndColorProvider provider)
		{
			if (Main.ActiveWorldFileData == null || !WorldGen.crimson)
			{
				return provider == this._preferredProviderCorrupt;
			}
			return provider == this._preferredProviderCrimson;
		}

		// Token: 0x06004BEB RID: 19435 RVA: 0x006BC890 File Offset: 0x006BAA90
		public IBestiaryBackgroundImagePathAndColorProvider GetPreferredProvider()
		{
			if (Main.ActiveWorldFileData == null || !WorldGen.crimson)
			{
				return this._preferredProviderCorrupt;
			}
			return this._preferredProviderCrimson;
		}

		// Token: 0x0400741B RID: 29723
		private IBestiaryBackgroundImagePathAndColorProvider _preferredProviderCorrupt;

		// Token: 0x0400741C RID: 29724
		private IBestiaryBackgroundImagePathAndColorProvider _preferredProviderCrimson;
	}
}
