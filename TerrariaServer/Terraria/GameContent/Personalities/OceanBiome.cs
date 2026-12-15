using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x02000759 RID: 1881
	public class OceanBiome : AShoppingBiome
	{
		// Token: 0x06003EFE RID: 16126 RVA: 0x006327DA File Offset: 0x006309DA
		public OceanBiome()
		{
			base.NameKey = "Ocean";
		}

		// Token: 0x06003EFF RID: 16127 RVA: 0x006327ED File Offset: 0x006309ED
		public override bool IsInBiome(Player player)
		{
			return player.ZoneBeach;
		}
	}
}
