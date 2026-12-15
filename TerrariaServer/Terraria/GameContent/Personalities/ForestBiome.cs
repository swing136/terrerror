using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x0200075A RID: 1882
	public class ForestBiome : AShoppingBiome
	{
		// Token: 0x06003F00 RID: 16128 RVA: 0x006327F5 File Offset: 0x006309F5
		public ForestBiome()
		{
			base.NameKey = "Forest";
		}

		// Token: 0x06003F01 RID: 16129 RVA: 0x00632808 File Offset: 0x00630A08
		public override bool IsInBiome(Player player)
		{
			return player.ShoppingZone_Forest;
		}
	}
}
