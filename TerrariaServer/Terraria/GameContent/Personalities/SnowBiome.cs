using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x0200075B RID: 1883
	public class SnowBiome : AShoppingBiome
	{
		// Token: 0x06003F02 RID: 16130 RVA: 0x00632810 File Offset: 0x00630A10
		public SnowBiome()
		{
			base.NameKey = "Snow";
		}

		// Token: 0x06003F03 RID: 16131 RVA: 0x00632823 File Offset: 0x00630A23
		public override bool IsInBiome(Player player)
		{
			return player.ZoneSnow;
		}
	}
}
