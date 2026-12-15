using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x020008B7 RID: 2231
	public class DesertBiome : AShoppingBiome
	{
		// Token: 0x06004564 RID: 17764 RVA: 0x006542E7 File Offset: 0x006524E7
		public DesertBiome()
		{
			base.NameKey = "Desert";
		}

		// Token: 0x06004565 RID: 17765 RVA: 0x005FEA1E File Offset: 0x005FCC1E
		public override bool IsInBiome(Player player)
		{
			return player.ZoneDesert;
		}
	}
}
