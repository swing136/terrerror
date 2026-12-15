using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x02000761 RID: 1889
	public class DungeonBiome : AShoppingBiome
	{
		// Token: 0x06003F0E RID: 16142 RVA: 0x006328B2 File Offset: 0x00630AB2
		public DungeonBiome()
		{
			base.NameKey = "Dungeon";
		}

		// Token: 0x06003F0F RID: 16143 RVA: 0x006328C5 File Offset: 0x00630AC5
		public override bool IsInBiome(Player player)
		{
			return player.ZoneDungeon;
		}
	}
}
