using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x020008B4 RID: 2228
	public class OceanBiome : AShoppingBiome
	{
		// Token: 0x0600455E RID: 17758 RVA: 0x0065429E File Offset: 0x0065249E
		public OceanBiome()
		{
			base.NameKey = "Ocean";
		}

		// Token: 0x0600455F RID: 17759 RVA: 0x005FEA2E File Offset: 0x005FCC2E
		public override bool IsInBiome(Player player)
		{
			return player.ZoneBeach;
		}
	}
}
