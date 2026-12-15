using System;
using Terraria.GameContent.Generation.Dungeon;

namespace Terraria.GameContent.Events
{
	// Token: 0x020009E5 RID: 2533
	public class DangerousDungeonCurse
	{
		// Token: 0x06004BCB RID: 19403 RVA: 0x006BBAD4 File Offset: 0x006B9CD4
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

		// Token: 0x06004BCC RID: 19404 RVA: 0x006BBB34 File Offset: 0x006B9D34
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
