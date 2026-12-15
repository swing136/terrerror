using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x020008BC RID: 2236
	public class DungeonBiome : AShoppingBiome
	{
		// Token: 0x0600456E RID: 17774 RVA: 0x00654356 File Offset: 0x00652556
		public DungeonBiome()
		{
			base.NameKey = "Dungeon";
		}

		// Token: 0x0600456F RID: 17775 RVA: 0x00654369 File Offset: 0x00652569
		public override bool IsInBiome(Player player)
		{
			return player.ZoneDungeon;
		}
	}
}
