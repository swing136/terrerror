using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x02000763 RID: 1891
	public class CrimsonBiome : AShoppingBiome
	{
		// Token: 0x06003F12 RID: 16146 RVA: 0x006328E8 File Offset: 0x00630AE8
		public CrimsonBiome()
		{
			base.NameKey = "Crimson";
		}

		// Token: 0x06003F13 RID: 16147 RVA: 0x006328FB File Offset: 0x00630AFB
		public override bool IsInBiome(Player player)
		{
			return player.ZoneCrimson;
		}
	}
}
