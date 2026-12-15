using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x02000762 RID: 1890
	public class CorruptionBiome : AShoppingBiome
	{
		// Token: 0x06003F10 RID: 16144 RVA: 0x006328CD File Offset: 0x00630ACD
		public CorruptionBiome()
		{
			base.NameKey = "Corruption";
		}

		// Token: 0x06003F11 RID: 16145 RVA: 0x006328E0 File Offset: 0x00630AE0
		public override bool IsInBiome(Player player)
		{
			return player.ZoneCorrupt;
		}
	}
}
