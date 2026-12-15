using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x020008B5 RID: 2229
	public class ForestBiome : AShoppingBiome
	{
		// Token: 0x06004560 RID: 17760 RVA: 0x006542B1 File Offset: 0x006524B1
		public ForestBiome()
		{
			base.NameKey = "Forest";
		}

		// Token: 0x06004561 RID: 17761 RVA: 0x006542C4 File Offset: 0x006524C4
		public override bool IsInBiome(Player player)
		{
			return player.ShoppingZone_Forest;
		}
	}
}
