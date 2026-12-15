using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x020008B6 RID: 2230
	public class SnowBiome : AShoppingBiome
	{
		// Token: 0x06004562 RID: 17762 RVA: 0x006542CC File Offset: 0x006524CC
		public SnowBiome()
		{
			base.NameKey = "Snow";
		}

		// Token: 0x06004563 RID: 17763 RVA: 0x006542DF File Offset: 0x006524DF
		public override bool IsInBiome(Player player)
		{
			return player.ZoneSnow;
		}
	}
}
