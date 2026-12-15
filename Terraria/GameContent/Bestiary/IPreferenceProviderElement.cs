using System;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x0200074C RID: 1868
	public interface IPreferenceProviderElement : IBestiaryInfoElement
	{
		// Token: 0x06003A68 RID: 14952
		IBestiaryBackgroundImagePathAndColorProvider GetPreferredProvider();

		// Token: 0x06003A69 RID: 14953
		bool Matches(IBestiaryBackgroundImagePathAndColorProvider provider);
	}
}
