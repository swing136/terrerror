using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x020008B8 RID: 2232
	public class JungleBiome : AShoppingBiome
	{
		// Token: 0x06004566 RID: 17766 RVA: 0x006542FA File Offset: 0x006524FA
		public JungleBiome()
		{
			base.NameKey = "Jungle";
		}

		// Token: 0x06004567 RID: 17767 RVA: 0x005FEA46 File Offset: 0x005FCC46
		public override bool IsInBiome(Player player)
		{
			return player.ZoneJungle;
		}
	}
}
