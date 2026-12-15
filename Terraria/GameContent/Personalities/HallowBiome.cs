using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x020008BA RID: 2234
	public class HallowBiome : AShoppingBiome
	{
		// Token: 0x0600456A RID: 17770 RVA: 0x00654328 File Offset: 0x00652528
		public HallowBiome()
		{
			base.NameKey = "Hallow";
		}

		// Token: 0x0600456B RID: 17771 RVA: 0x005FEA26 File Offset: 0x005FCC26
		public override bool IsInBiome(Player player)
		{
			return player.ZoneHallow;
		}
	}
}
