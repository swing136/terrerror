using System;
using Terraria.GameContent.Generation.Dungeon;

namespace Terraria.GameContent.Events
{
	// Token: 0x020008DF RID: 2271
	public class DangerousDungeonCurse
	{
		// Token: 0x060045C8 RID: 17864 RVA: 0x0066D1D0 File Offset: 0x0066B3D0
		public static int GetProgressPlayerNeedsToMatch(Player player)
		{
			if (player.ZoneLihzhardTemple)
			{
				return DualDungeonUnbreakableWallTiers.Temple;
			}
			if (player.ZoneHallow)
			{
				return DualDungeonUnbreakableWallTiers.Hallow;
			}
			if (player.ZoneDungeon)
			{
				return DualDungeonUnbreakableWallTiers.Dungeon;
			}
			if (player.ZoneJungle)
			{
				return DualDungeonUnbreakableWallTiers.JungleBoss;
			}
			if (player.ZoneCrimson || player.ZoneCorrupt)
			{
				return DualDungeonUnbreakableWallTiers.EvilBoss;
			}
			return DualDungeonUnbreakableWallTiers.EarlyGame;
		}

		// Token: 0x060045C9 RID: 17865 RVA: 0x0066D230 File Offset: 0x0066B430
		public static int GetProgressPlayerCanSafelyMatch()
		{
			if (NPC.downedMechBossAny || NPC.downedQueenSlime)
			{
				return DualDungeonUnbreakableWallTiers.Temple;
			}
			if (NPC.downedBoss3 || Main.hardMode)
			{
				return DualDungeonUnbreakableWallTiers.Hallow;
			}
			if (NPC.downedQueenBee)
			{
				return DualDungeonUnbreakableWallTiers.Dungeon;
			}
			if (NPC.downedBoss2)
			{
				return DualDungeonUnbreakableWallTiers.JungleBoss;
			}
			if (NPC.downedSlimeKing || NPC.downedBoss1)
			{
				return DualDungeonUnbreakableWallTiers.EvilBoss;
			}
			return DualDungeonUnbreakableWallTiers.EarlyGame;
		}
	}
}
