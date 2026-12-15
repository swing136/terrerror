using System;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009CD RID: 2509
	public interface IPreferenceProviderElement : IBestiaryInfoElement
	{
		// Token: 0x06004BE2 RID: 19426
		IBestiaryBackgroundImagePathAndColorProvider GetPreferredProvider();

		// Token: 0x06004BE3 RID: 19427
		bool Matches(IBestiaryBackgroundImagePathAndColorProvider provider);
	}
}
