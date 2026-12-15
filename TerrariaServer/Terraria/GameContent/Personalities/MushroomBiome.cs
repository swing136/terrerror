using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x02000760 RID: 1888
	public class MushroomBiome : AShoppingBiome
	{
		// Token: 0x06003F0C RID: 16140 RVA: 0x00632897 File Offset: 0x00630A97
		public MushroomBiome()
		{
			base.NameKey = "Mushroom";
		}

		// Token: 0x06003F0D RID: 16141 RVA: 0x006328AA File Offset: 0x00630AAA
		public override bool IsInBiome(Player player)
		{
			return player.ZoneGlowshroom;
		}
	}
}
