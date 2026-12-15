using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x0200075E RID: 1886
	public class UndergroundBiome : AShoppingBiome
	{
		// Token: 0x06003F08 RID: 16136 RVA: 0x00632861 File Offset: 0x00630A61
		public UndergroundBiome()
		{
			base.NameKey = "NormalUnderground";
		}

		// Token: 0x06003F09 RID: 16137 RVA: 0x00632874 File Offset: 0x00630A74
		public override bool IsInBiome(Player player)
		{
			return player.ShoppingZone_BelowSurface;
		}
	}
}
