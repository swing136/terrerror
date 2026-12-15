using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x020005F8 RID: 1528
	public static class CommonConditions
	{
		// Token: 0x0400645D RID: 25693
		public static readonly ChromaCondition InMenu = new CommonConditions.SimpleCondition(() => Main.gameMenu && !Main.drunkWorld);

		// Token: 0x0400645E RID: 25694
		public static readonly ChromaCondition DrunkMenu = new CommonConditions.SimpleCondition(() => Main.gameMenu && Main.drunkWorld);

		// Token: 0x020005F9 RID: 1529
		private class SimpleCondition : ChromaCondition
		{
			// Token: 0x06003403 RID: 13315 RVA: 0x005DB8A2 File Offset: 0x005D9AA2
			public SimpleCondition(Func<bool> condition)
			{
				this._condition = condition;
			}

			// Token: 0x06003404 RID: 13316 RVA: 0x005DB8B1 File Offset: 0x005D9AB1
			public override bool IsActive()
			{
				return this._condition();
			}

			// Token: 0x0400645F RID: 25695
			private Func<bool> _condition;
		}

		// Token: 0x020005FA RID: 1530
		private class SceneCondition : CommonConditions.SimpleCondition
		{
			// Token: 0x06003405 RID: 13317 RVA: 0x005DB8C0 File Offset: 0x005D9AC0
			public SceneCondition(Func<SceneMetrics, bool> condition) : base(() => condition(Main.SceneMetrics))
			{
			}
		}

		// Token: 0x020005FC RID: 1532
		private class PlayerCondition : CommonConditions.SimpleCondition
		{
			// Token: 0x06003408 RID: 13320 RVA: 0x005DB900 File Offset: 0x005D9B00
			public PlayerCondition(Func<Player, bool> condition) : base(() => condition(Main.LocalPlayer))
			{
			}
		}

		// Token: 0x020005FE RID: 1534
		public static class SurfaceBiome
		{
			// Token: 0x04006462 RID: 25698
			public static readonly ChromaCondition Ocean = new CommonConditions.SurfaceBiome.SurfaceCondition((SceneMetrics scene) => scene.ZoneBeach);

			// Token: 0x04006463 RID: 25699
			public static readonly ChromaCondition Desert = new CommonConditions.SurfaceBiome.SurfaceCondition((SceneMetrics scene) => scene.ZoneDesert);

			// Token: 0x04006464 RID: 25700
			public static readonly ChromaCondition Jungle = new CommonConditions.SurfaceBiome.SurfaceCondition((SceneMetrics scene) => scene.ZoneJungle);

			// Token: 0x04006465 RID: 25701
			public static readonly ChromaCondition Snow = new CommonConditions.SurfaceBiome.SurfaceCondition((SceneMetrics scene) => scene.ZoneSnow);

			// Token: 0x04006466 RID: 25702
			public static readonly ChromaCondition Mushroom = new CommonConditions.SurfaceBiome.SurfaceCondition((SceneMetrics scene) => scene.ZoneGlowshroom);

			// Token: 0x04006467 RID: 25703
			public static readonly ChromaCondition Corruption = new CommonConditions.SurfaceBiome.SurfaceCondition((SceneMetrics scene) => scene.ZoneCorrupt);

			// Token: 0x04006468 RID: 25704
			public static readonly ChromaCondition Hallow = new CommonConditions.SurfaceBiome.SurfaceCondition((SceneMetrics scene) => scene.ZoneHallow);

			// Token: 0x04006469 RID: 25705
			public static readonly ChromaCondition Crimson = new CommonConditions.SurfaceBiome.SurfaceCondition((SceneMetrics scene) => scene.ZoneCrimson);

			// Token: 0x020005FF RID: 1535
			private class SurfaceCondition : CommonConditions.SceneCondition
			{
				// Token: 0x0600340C RID: 13324 RVA: 0x005DBA20 File Offset: 0x005D9C20
				public SurfaceCondition(Func<SceneMetrics, bool> condition) : base((SceneMetrics scene) => scene.ZoneOverworldHeight && condition(scene))
				{
				}
			}
		}

		// Token: 0x02000602 RID: 1538
		public static class MiscBiome
		{
			// Token: 0x0400646C RID: 25708
			public static readonly ChromaCondition Meteorite = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneMeteor);
		}

		// Token: 0x02000604 RID: 1540
		public static class UndergroundBiome
		{
			// Token: 0x0400646E RID: 25710
			public static readonly ChromaCondition Hive = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneHive);

			// Token: 0x0400646F RID: 25711
			public static readonly ChromaCondition Jungle = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneJungle);

			// Token: 0x04006470 RID: 25712
			public static readonly ChromaCondition Mushroom = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneGlowshroom);

			// Token: 0x04006471 RID: 25713
			public static readonly ChromaCondition Ice = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneSnow);

			// Token: 0x04006472 RID: 25714
			public static readonly ChromaCondition HallowIce = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneSnow && scene.ZoneHallow);

			// Token: 0x04006473 RID: 25715
			public static readonly ChromaCondition CrimsonIce = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneSnow && scene.ZoneCrimson);

			// Token: 0x04006474 RID: 25716
			public static readonly ChromaCondition CorruptIce = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneSnow && scene.ZoneCorrupt);

			// Token: 0x04006475 RID: 25717
			public static readonly ChromaCondition Hallow = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneHallow);

			// Token: 0x04006476 RID: 25718
			public static readonly ChromaCondition Crimson = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneCrimson);

			// Token: 0x04006477 RID: 25719
			public static readonly ChromaCondition Corrupt = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneCorrupt);

			// Token: 0x04006478 RID: 25720
			public static readonly ChromaCondition Desert = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneDesert);

			// Token: 0x04006479 RID: 25721
			public static readonly ChromaCondition HallowDesert = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneDesert && scene.ZoneHallow);

			// Token: 0x0400647A RID: 25722
			public static readonly ChromaCondition CrimsonDesert = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneDesert && scene.ZoneCrimson);

			// Token: 0x0400647B RID: 25723
			public static readonly ChromaCondition CorruptDesert = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneDesert && scene.ZoneCorrupt);

			// Token: 0x0400647C RID: 25724
			public static readonly ChromaCondition Temple = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneLihzhardTemple);

			// Token: 0x0400647D RID: 25725
			public static readonly ChromaCondition Dungeon = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneDungeon);

			// Token: 0x0400647E RID: 25726
			public static readonly ChromaCondition Marble = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneMarble);

			// Token: 0x0400647F RID: 25727
			public static readonly ChromaCondition Granite = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneGranite);

			// Token: 0x04006480 RID: 25728
			public static readonly ChromaCondition GemCave = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneGemCave);

			// Token: 0x04006481 RID: 25729
			public static readonly ChromaCondition Shimmer = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneShimmer);

			// Token: 0x02000605 RID: 1541
			private class UndergroundCondition : CommonConditions.SceneCondition
			{
				// Token: 0x0600341E RID: 13342 RVA: 0x005DBCF8 File Offset: 0x005D9EF8
				public UndergroundCondition(Func<SceneMetrics, bool> condition) : base((SceneMetrics scene) => !scene.ZoneOverworldHeight && condition(scene))
				{
				}
			}
		}

		// Token: 0x02000608 RID: 1544
		public static class Boss
		{
			// Token: 0x04006484 RID: 25732
			public static int HighestTierBossOrEvent;

			// Token: 0x04006485 RID: 25733
			public static readonly ChromaCondition EaterOfWorlds = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 13);

			// Token: 0x04006486 RID: 25734
			public static readonly ChromaCondition Destroyer = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 134);

			// Token: 0x04006487 RID: 25735
			public static readonly ChromaCondition KingSlime = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 50);

			// Token: 0x04006488 RID: 25736
			public static readonly ChromaCondition QueenSlime = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 657);

			// Token: 0x04006489 RID: 25737
			public static readonly ChromaCondition BrainOfCthulhu = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 266);

			// Token: 0x0400648A RID: 25738
			public static readonly ChromaCondition DukeFishron = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 370);

			// Token: 0x0400648B RID: 25739
			public static readonly ChromaCondition QueenBee = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 222);

			// Token: 0x0400648C RID: 25740
			public static readonly ChromaCondition Plantera = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 262);

			// Token: 0x0400648D RID: 25741
			public static readonly ChromaCondition Empress = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 636);

			// Token: 0x0400648E RID: 25742
			public static readonly ChromaCondition EyeOfCthulhu = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 4);

			// Token: 0x0400648F RID: 25743
			public static readonly ChromaCondition TheTwins = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 126);

			// Token: 0x04006490 RID: 25744
			public static readonly ChromaCondition MoonLord = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 398);

			// Token: 0x04006491 RID: 25745
			public static readonly ChromaCondition WallOfFlesh = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 113);

			// Token: 0x04006492 RID: 25746
			public static readonly ChromaCondition Golem = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 245);

			// Token: 0x04006493 RID: 25747
			public static readonly ChromaCondition Cultist = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 439);

			// Token: 0x04006494 RID: 25748
			public static readonly ChromaCondition Skeletron = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 35);

			// Token: 0x04006495 RID: 25749
			public static readonly ChromaCondition SkeletronPrime = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 127);

			// Token: 0x04006496 RID: 25750
			public static readonly ChromaCondition Deerclops = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 668);
		}

		// Token: 0x0200060A RID: 1546
		public static class Weather
		{
			// Token: 0x04006498 RID: 25752
			public static readonly ChromaCondition Rain = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneRain && !scene.ZoneSnow);

			// Token: 0x04006499 RID: 25753
			public static readonly ChromaCondition Sandstorm = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneSandstorm);

			// Token: 0x0400649A RID: 25754
			public static readonly ChromaCondition Blizzard = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneSnow && scene.ZoneRain);

			// Token: 0x0400649B RID: 25755
			public static readonly ChromaCondition SlimeRain = new CommonConditions.SceneCondition((SceneMetrics scene) => Main.slimeRain && scene.ZoneOverworldHeight);
		}

		// Token: 0x0200060C RID: 1548
		public static class Depth
		{
			// Token: 0x06003453 RID: 13395 RVA: 0x005DC184 File Offset: 0x005DA384
			private static bool IsInFrontOfDirtWall(Point tilePosition)
			{
				if (!WorldGen.InWorld(tilePosition.X, tilePosition.Y, 0))
				{
					return false;
				}
				if (Main.tile[tilePosition.X, tilePosition.Y] == null)
				{
					return false;
				}
				ushort wall = Main.tile[tilePosition.X, tilePosition.Y].wall;
				if (wall <= 61)
				{
					if (wall <= 16)
					{
						if (wall != 2 && wall != 16)
						{
							return false;
						}
					}
					else if (wall - 54 > 5 && wall != 61)
					{
						return false;
					}
				}
				else if (wall <= 185)
				{
					if (wall - 170 > 1 && wall != 185)
					{
						return false;
					}
				}
				else if (wall - 196 > 3 && wall - 212 > 3)
				{
					return false;
				}
				return true;
			}

			// Token: 0x0400649D RID: 25757
			public static readonly ChromaCondition Sky = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneSkyHeight);

			// Token: 0x0400649E RID: 25758
			public static readonly ChromaCondition Surface = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneOverworldHeight && !CommonConditions.Depth.IsInFrontOfDirtWall(scene.TileCenter));

			// Token: 0x0400649F RID: 25759
			public static readonly ChromaCondition Vines = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneOverworldHeight && CommonConditions.Depth.IsInFrontOfDirtWall(scene.TileCenter));

			// Token: 0x040064A0 RID: 25760
			public static readonly ChromaCondition Underground = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneDirtLayerHeight);

			// Token: 0x040064A1 RID: 25761
			public static readonly ChromaCondition Caverns = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneRockLayerHeight && scene.TileCenter.Y <= Main.maxTilesY - 400);

			// Token: 0x040064A2 RID: 25762
			public static readonly ChromaCondition Magma = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneRockLayerHeight && scene.TileCenter.Y > Main.maxTilesY - 400);

			// Token: 0x040064A3 RID: 25763
			public static readonly ChromaCondition Underworld = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneUnderworldHeight);
		}

		// Token: 0x0200060E RID: 1550
		public static class Events
		{
			// Token: 0x040064A5 RID: 25765
			public static readonly ChromaCondition BloodMoon = new CommonConditions.SceneCondition((SceneMetrics _) => Main.bloodMoon && !Main.snowMoon && !Main.pumpkinMoon);

			// Token: 0x040064A6 RID: 25766
			public static readonly ChromaCondition FrostMoon = new CommonConditions.SceneCondition((SceneMetrics _) => Main.snowMoon);

			// Token: 0x040064A7 RID: 25767
			public static readonly ChromaCondition PumpkinMoon = new CommonConditions.SceneCondition((SceneMetrics _) => Main.pumpkinMoon);

			// Token: 0x040064A8 RID: 25768
			public static readonly ChromaCondition SolarEclipse = new CommonConditions.SceneCondition((SceneMetrics _) => Main.eclipse);

			// Token: 0x040064A9 RID: 25769
			public static readonly ChromaCondition SolarPillar = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.CloseEnoughToSolarTower);

			// Token: 0x040064AA RID: 25770
			public static readonly ChromaCondition NebulaPillar = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.CloseEnoughToNebulaTower);

			// Token: 0x040064AB RID: 25771
			public static readonly ChromaCondition VortexPillar = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.CloseEnoughToVortexTower);

			// Token: 0x040064AC RID: 25772
			public static readonly ChromaCondition StardustPillar = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.CloseEnoughToStardustTower);

			// Token: 0x040064AD RID: 25773
			public static readonly ChromaCondition PirateInvasion = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == -3);

			// Token: 0x040064AE RID: 25774
			public static readonly ChromaCondition DD2Event = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == -6);

			// Token: 0x040064AF RID: 25775
			public static readonly ChromaCondition FrostLegion = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == -2);

			// Token: 0x040064B0 RID: 25776
			public static readonly ChromaCondition MartianMadness = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == -4);

			// Token: 0x040064B1 RID: 25777
			public static readonly ChromaCondition GoblinArmy = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == -1);
		}

		// Token: 0x02000610 RID: 1552
		public static class Alert
		{
			// Token: 0x040064B3 RID: 25779
			public static readonly ChromaCondition MoonlordComing = new CommonConditions.SceneCondition((SceneMetrics _) => NPC.MoonLordCountdown > 0);

			// Token: 0x040064B4 RID: 25780
			public static readonly ChromaCondition Keybinds = new CommonConditions.SimpleCondition(() => Main.InGameUI.CurrentState == Main.ManageControlsMenu || Main.MenuUI.CurrentState == Main.ManageControlsMenu);

			// Token: 0x040064B5 RID: 25781
			public static readonly ChromaCondition Drowning = new CommonConditions.PlayerCondition((Player player) => player.breath != player.breathMax);

			// Token: 0x040064B6 RID: 25782
			public static readonly ChromaCondition LavaIndicator = new CommonConditions.PlayerCondition((Player player) => player.lavaWet);
		}

		// Token: 0x02000612 RID: 1554
		public static class CriticalAlert
		{
			// Token: 0x040064B8 RID: 25784
			public static readonly ChromaCondition LowLife = new CommonConditions.PlayerCondition((Player player) => Main.ChromaPainter.PotionAlert);

			// Token: 0x040064B9 RID: 25785
			public static readonly ChromaCondition Death = new CommonConditions.PlayerCondition((Player player) => player.dead);
		}
	}
}
