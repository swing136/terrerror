using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x020008BD RID: 2237
	public class CorruptionBiome : AShoppingBiome
	{
		// Token: 0x06004570 RID: 17776 RVA: 0x00654371 File Offset: 0x00652571
		public CorruptionBiome()
		{
			base.NameKey = "Corruption";
		}

		// Token: 0x06004571 RID: 17777 RVA: 0x005FEA36 File Offset: 0x005FCC36
		public override bool IsInBiome(Player player)
		{
			return player.ZoneCorrupt;
		}
	}
}
