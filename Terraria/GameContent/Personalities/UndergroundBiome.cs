using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x020008B9 RID: 2233
	public class UndergroundBiome : AShoppingBiome
	{
		// Token: 0x06004568 RID: 17768 RVA: 0x0065430D File Offset: 0x0065250D
		public UndergroundBiome()
		{
			base.NameKey = "NormalUnderground";
		}

		// Token: 0x06004569 RID: 17769 RVA: 0x00654320 File Offset: 0x00652520
		public override bool IsInBiome(Player player)
		{
			return player.ShoppingZone_BelowSurface;
		}
	}
}
