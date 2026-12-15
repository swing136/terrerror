using System;

namespace Terraria
{
	// Token: 0x02000021 RID: 33
	public struct ShoppingSettings
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x0000B77C File Offset: 0x0000997C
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

		// Token: 0x040000A7 RID: 167
		public float PriceAdjustment;

		// Token: 0x040000A8 RID: 168
		public string HappinessReport;
	}
}
