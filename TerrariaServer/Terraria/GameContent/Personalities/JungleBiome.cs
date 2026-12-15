using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x0200075D RID: 1885
	public class JungleBiome : AShoppingBiome
	{
		// Token: 0x06003F06 RID: 16134 RVA: 0x00632846 File Offset: 0x00630A46
		public JungleBiome()
		{
			base.NameKey = "Jungle";
		}

		// Token: 0x06003F07 RID: 16135 RVA: 0x00632859 File Offset: 0x00630A59
		public override bool IsInBiome(Player player)
		{
			return player.ZoneJungle;
		}
	}
}
