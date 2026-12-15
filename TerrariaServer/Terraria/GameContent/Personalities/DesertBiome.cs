using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x0200075C RID: 1884
	public class DesertBiome : AShoppingBiome
	{
		// Token: 0x06003F04 RID: 16132 RVA: 0x0063282B File Offset: 0x00630A2B
		public DesertBiome()
		{
			base.NameKey = "Desert";
		}

		// Token: 0x06003F05 RID: 16133 RVA: 0x0063283E File Offset: 0x00630A3E
		public override bool IsInBiome(Player player)
		{
			return player.ZoneDesert;
		}
	}
}
