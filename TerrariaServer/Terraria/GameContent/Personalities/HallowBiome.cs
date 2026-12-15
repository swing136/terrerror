using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x0200075F RID: 1887
	public class HallowBiome : AShoppingBiome
	{
		// Token: 0x06003F0A RID: 16138 RVA: 0x0063287C File Offset: 0x00630A7C
		public HallowBiome()
		{
			base.NameKey = "Hallow";
		}

		// Token: 0x06003F0B RID: 16139 RVA: 0x0063288F File Offset: 0x00630A8F
		public override bool IsInBiome(Player player)
		{
			return player.ZoneHallow;
		}
	}
}
