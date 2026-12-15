using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x020008BE RID: 2238
	public class CrimsonBiome : AShoppingBiome
	{
		// Token: 0x06004572 RID: 17778 RVA: 0x00654384 File Offset: 0x00652584
		public CrimsonBiome()
		{
			base.NameKey = "Crimson";
		}

		// Token: 0x06004573 RID: 17779 RVA: 0x005FEA3E File Offset: 0x005FCC3E
		public override bool IsInBiome(Player player)
		{
			return player.ZoneCrimson;
		}
	}
}
