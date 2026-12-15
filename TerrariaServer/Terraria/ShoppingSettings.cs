using System;

namespace Terraria
{
	// Token: 0x02000024 RID: 36
	public struct ShoppingSettings
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x0000BFD0 File Offset: 0x0000A1D0
		public static ShoppingSettings NotInShop
		{
			get
			{
				return new ShoppingSettings
				{
					PriceAdjustment = 1f,
					HappinessReport = ""
				};
			}
		}

		// Token: 0x040000B7 RID: 183
		public float PriceAdjustment;

		// Token: 0x040000B8 RID: 184
		public string HappinessReport;
	}
}
