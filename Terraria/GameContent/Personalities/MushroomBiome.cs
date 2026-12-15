using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x020008BB RID: 2235
	public class MushroomBiome : AShoppingBiome
	{
		// Token: 0x0600456C RID: 17772 RVA: 0x0065433B File Offset: 0x0065253B
		public MushroomBiome()
		{
			base.NameKey = "Mushroom";
		}

		// Token: 0x0600456D RID: 17773 RVA: 0x0065434E File Offset: 0x0065254E
		public override bool IsInBiome(Player player)
		{
			return player.ZoneGlowshroom;
		}
	}
}
