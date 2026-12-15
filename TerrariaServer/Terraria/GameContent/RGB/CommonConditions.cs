using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x02000718 RID: 1816
	public static class CommonConditions
	{
		// Token: 0x04006BEC RID: 27628
		public static readonly ChromaCondition InMenu = new CommonConditions.SimpleCondition(() => Main.gameMenu && !Main.drunkWorld);

		// Token: 0x04006BED RID: 27629
		public static readonly ChromaCondition DrunkMenu = new CommonConditions.SimpleCondition(() => Main.gameMenu && Main.drunkWorld);

		// Token: 0x02000719 RID: 1817
		private class SimpleCondition : ChromaCondition
		{
			// Token: 0x06003E10 RID: 15888 RVA: 0x0062D268 File Offset: 0x0062B468
			public SimpleCondition(Func<bool> condition)
			{
				this._condition = condition;
			}

			// Token: 0x06003E11 RID: 15889 RVA: 0x0062D277 File Offset: 0x0062B477
			public override bool IsActive()
			{
				return this._condition();
			}

			// Token: 0x04006BEE RID: 27630
			private Func<bool> _condition;
		}

		// Token: 0x0200071A RID: 1818
		private class SceneCondition : CommonConditions.SimpleCondition
		{
			// Token: 0x06003E12 RID: 15890 RVA: 0x0062D284 File Offset: 0x0062B484
			public SceneCondition(Func<SceneMetrics, bool> condition) : base(() => condition(Main.SceneMetrics))
			{
			}
		}

		// Token: 0x0200071C RID: 1820
		private class PlayerCondition : CommonConditions.SimpleCondition
		{
			// Token: 0x06003E15 RID: 15893 RVA: 0x0062D2C4 File Offset: 0x0062B4C4
			public PlayerCondition(Func<Player, bool> condition) : base(() => condition(Main.LocalPlayer))
			{
			}
		}

		// Token: 0x0200071E RID: 1822
		public static class SurfaceBiome
		{
			// Token: 0x04006BF1 RID: 27633
			public static readonly ChromaCondition Ocean = new CommonConditions.SurfaceBiome.SurfaceCondition((SceneMetrics scene) => scene.ZoneBeach);

			// Token: 0x04006BF2 RID: 27634
			public static readonly ChromaCondition Desert = new CommonConditions.SurfaceBiome.SurfaceCondition((SceneMetrics scene) => scene.ZoneDesert);

			// Token: 0x04006BF3 RID: 27635
			public static readonly ChromaCondition Jungle = new CommonConditions.SurfaceBiome.SurfaceCondition((SceneMetrics scene) => scene.ZoneJungle);

			// Token: 0x04006BF4 RID: 27636
			public static readonly ChromaCondition Snow = new CommonConditions.SurfaceBiome.SurfaceCondition((SceneMetrics scene) => scene.ZoneSnow);

			// Token: 0x04006BF5 RID: 27637
			public static readonly ChromaCondition Mushroom = new CommonConditions.SurfaceBiome.SurfaceCondition((SceneMetrics scene) => scene.ZoneGlowshroom);

			// Token: 0x04006BF6 RID: 27638
			public static readonly ChromaCondition Corruption = new CommonConditions.SurfaceBiome.SurfaceCondition((SceneMetrics scene) => scene.ZoneCorrupt);

			// Token: 0x04006BF7 RID: 27639
			public static readonly ChromaCondition Hallow = new CommonConditions.SurfaceBiome.SurfaceCondition((SceneMetrics scene) => scene.ZoneHallow);

			// Token: 0x04006BF8 RID: 27640
			public static readonly ChromaCondition Crimson = new CommonConditions.SurfaceBiome.SurfaceCondition((SceneMetrics scene) => scene.ZoneCrimson);

			// Token: 0x0200071F RID: 1823
			private class SurfaceCondition : CommonConditions.SceneCondition
			{
				// Token: 0x06003E19 RID: 15897 RVA: 0x0062D3E4 File Offset: 0x0062B5E4
				public SurfaceCondition(Func<SceneMetrics, bool> condition) : base((SceneMetrics scene) => scene.ZoneOverworldHeight && condition(scene))
				{
				}
			}
		}

		// Token: 0x02000722 RID: 1826
		public static class MiscBiome
		{
			// Token: 0x04006BFB RID: 27643
			public static readonly ChromaCondition Meteorite = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneMeteor);
		}

		// Token: 0x02000724 RID: 1828
		public static class UndergroundBiome
		{
			// Token: 0x04006BFD RID: 27645
			public static readonly ChromaCondition Hive = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneHive);

			// Token: 0x04006BFE RID: 27646
			public static readonly ChromaCondition Jungle = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneJungle);

			// Token: 0x04006BFF RID: 27647
			public static readonly ChromaCondition Mushroom = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneGlowshroom);

			// Token: 0x04006C00 RID: 27648
			public static readonly ChromaCondition Ice = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneSnow);

			// Token: 0x04006C01 RID: 27649
			public static readonly ChromaCondition HallowIce = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneSnow && scene.ZoneHallow);

			// Token: 0x04006C02 RID: 27650
			public static readonly ChromaCondition CrimsonIce = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneSnow && scene.ZoneCrimson);

			// Token: 0x04006C03 RID: 27651
			public static readonly ChromaCondition CorruptIce = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneSnow && scene.ZoneCorrupt);

			// Token: 0x04006C04 RID: 27652
			public static readonly ChromaCondition Hallow = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneHallow);

			// Token: 0x04006C05 RID: 27653
			public static readonly ChromaCondition Crimson = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneCrimson);

			// Token: 0x04006C06 RID: 27654
			public static readonly ChromaCondition Corrupt = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneCorrupt);

			// Token: 0x04006C07 RID: 27655
			public static readonly ChromaCondition Desert = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneDesert);

			// Token: 0x04006C08 RID: 27656
			public static readonly ChromaCondition HallowDesert = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneDesert && scene.ZoneHallow);

			// Token: 0x04006C09 RID: 27657
			public static readonly ChromaCondition CrimsonDesert = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneDesert && scene.ZoneCrimson);

			// Token: 0x04006C0A RID: 27658
			public static readonly ChromaCondition CorruptDesert = new CommonConditions.UndergroundBiome.UndergroundCondition((SceneMetrics scene) => scene.ZoneDesert && scene.ZoneCorrupt);

			// Token: 0x04006C0B RID: 27659
			public static readonly ChromaCondition Temple = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneLihzhardTemple);

			// Token: 0x04006C0C RID: 27660
			public static readonly ChromaCondition Dungeon = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneDungeon);

			// Token: 0x04006C0D RID: 27661
			public static readonly ChromaCondition Marble = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneMarble);

			// Token: 0x04006C0E RID: 27662
			public static readonly ChromaCondition Granite = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneGranite);

			// Token: 0x04006C0F RID: 27663
			public static readonly ChromaCondition GemCave = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneGemCave);

			// Token: 0x04006C10 RID: 27664
			public static readonly ChromaCondition Shimmer = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneShimmer);

			// Token: 0x02000725 RID: 1829
			private class UndergroundCondition : CommonConditions.SceneCondition
			{
				// Token: 0x06003E2B RID: 15915 RVA: 0x0062D6BC File Offset: 0x0062B8BC
				public UndergroundCondition(Func<SceneMetrics, bool> condition) : base((SceneMetrics scene) => !scene.ZoneOverworldHeight && condition(scene))
				{
				}
			}
		}

		// Token: 0x02000728 RID: 1832
		public static class Boss
		{
			// Token: 0x04006C13 RID: 27667
			public static int HighestTierBossOrEvent;

			// Token: 0x04006C14 RID: 27668
			public static readonly ChromaCondition EaterOfWorlds = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 13);

			// Token: 0x04006C15 RID: 27669
			public static readonly ChromaCondition Destroyer = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 134);

			// Token: 0x04006C16 RID: 27670
			public static readonly ChromaCondition KingSlime = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 50);

			// Token: 0x04006C17 RID: 27671
			public static readonly ChromaCondition QueenSlime = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 657);

			// Token: 0x04006C18 RID: 27672
			public static readonly ChromaCondition BrainOfCthulhu = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 266);

			// Token: 0x04006C19 RID: 27673
			public static readonly ChromaCondition DukeFishron = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 370);

			// Token: 0x04006C1A RID: 27674
			public static readonly ChromaCondition QueenBee = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 222);

			// Token: 0x04006C1B RID: 27675
			public static readonly ChromaCondition Plantera = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 262);

			// Token: 0x04006C1C RID: 27676
			public static readonly ChromaCondition Empress = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 636);

			// Token: 0x04006C1D RID: 27677
			public static readonly ChromaCondition EyeOfCthulhu = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 4);

			// Token: 0x04006C1E RID: 27678
			public static readonly ChromaCondition TheTwins = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 126);

			// Token: 0x04006C1F RID: 27679
			public static readonly ChromaCondition MoonLord = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 398);

			// Token: 0x04006C20 RID: 27680
			public static readonly ChromaCondition WallOfFlesh = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 113);

			// Token: 0x04006C21 RID: 27681
			public static readonly ChromaCondition Golem = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 245);

			// Token: 0x04006C22 RID: 27682
			public static readonly ChromaCondition Cultist = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 439);

			// Token: 0x04006C23 RID: 27683
			public static readonly ChromaCondition Skeletron = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 35);

			// Token: 0x04006C24 RID: 27684
			public static readonly ChromaCondition SkeletronPrime = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 127);

			// Token: 0x04006C25 RID: 27685
			public static readonly ChromaCondition Deerclops = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == 668);
		}

		// Token: 0x0200072A RID: 1834
		public static class Weather
		{
			// Token: 0x04006C27 RID: 27687
			public static readonly ChromaCondition Rain = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneRain && !scene.ZoneSnow);

			// Token: 0x04006C28 RID: 27688
			public static readonly ChromaCondition Sandstorm = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneSandstorm);

			// Token: 0x04006C29 RID: 27689
			public static readonly ChromaCondition Blizzard = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneSnow && scene.ZoneRain);

			// Token: 0x04006C2A RID: 27690
			public static readonly ChromaCondition SlimeRain = new CommonConditions.SceneCondition((SceneMetrics scene) => Main.slimeRain && scene.ZoneOverworldHeight);
		}

		// Token: 0x0200072C RID: 1836
		public static class Depth
		{
			// Token: 0x06003E60 RID: 15968 RVA: 0x0062DB48 File Offset: 0x0062BD48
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

			// Token: 0x04006C2C RID: 27692
			public static readonly ChromaCondition Sky = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneSkyHeight);

			// Token: 0x04006C2D RID: 27693
			public static readonly ChromaCondition Surface = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneOverworldHeight && !CommonConditions.Depth.IsInFrontOfDirtWall(scene.TileCenter));

			// Token: 0x04006C2E RID: 27694
			public static readonly ChromaCondition Vines = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneOverworldHeight && CommonConditions.Depth.IsInFrontOfDirtWall(scene.TileCenter));

			// Token: 0x04006C2F RID: 27695
			public static readonly ChromaCondition Underground = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneDirtLayerHeight);

			// Token: 0x04006C30 RID: 27696
			public static readonly ChromaCondition Caverns = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneRockLayerHeight && scene.TileCenter.Y <= Main.maxTilesY - 400);

			// Token: 0x04006C31 RID: 27697
			public static readonly ChromaCondition Magma = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneRockLayerHeight && scene.TileCenter.Y > Main.maxTilesY - 400);

			// Token: 0x04006C32 RID: 27698
			public static readonly ChromaCondition Underworld = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.ZoneUnderworldHeight);
		}

		// Token: 0x0200072E RID: 1838
		public static class Events
		{
			// Token: 0x04006C34 RID: 27700
			public static readonly ChromaCondition BloodMoon = new CommonConditions.SceneCondition((SceneMetrics _) => Main.bloodMoon && !Main.snowMoon && !Main.pumpkinMoon);

			// Token: 0x04006C35 RID: 27701
			public static readonly ChromaCondition FrostMoon = new CommonConditions.SceneCondition((SceneMetrics _) => Main.snowMoon);

			// Token: 0x04006C36 RID: 27702
			public static readonly ChromaCondition PumpkinMoon = new CommonConditions.SceneCondition((SceneMetrics _) => Main.pumpkinMoon);

			// Token: 0x04006C37 RID: 27703
			public static readonly ChromaCondition SolarEclipse = new CommonConditions.SceneCondition((SceneMetrics _) => Main.eclipse);

			// Token: 0x04006C38 RID: 27704
			public static readonly ChromaCondition SolarPillar = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.CloseEnoughToSolarTower);

			// Token: 0x04006C39 RID: 27705
			public static readonly ChromaCondition NebulaPillar = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.CloseEnoughToNebulaTower);

			// Token: 0x04006C3A RID: 27706
			public static readonly ChromaCondition VortexPillar = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.CloseEnoughToVortexTower);

			// Token: 0x04006C3B RID: 27707
			public static readonly ChromaCondition StardustPillar = new CommonConditions.SceneCondition((SceneMetrics scene) => scene.CloseEnoughToStardustTower);

			// Token: 0x04006C3C RID: 27708
			public static readonly ChromaCondition PirateInvasion = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == -3);

			// Token: 0x04006C3D RID: 27709
			public static readonly ChromaCondition DD2Event = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == -6);

			// Token: 0x04006C3E RID: 27710
			public static readonly ChromaCondition FrostLegion = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == -2);

			// Token: 0x04006C3F RID: 27711
			public static readonly ChromaCondition MartianMadness = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == -4);

			// Token: 0x04006C40 RID: 27712
			public static readonly ChromaCondition GoblinArmy = new CommonConditions.SceneCondition((SceneMetrics _) => CommonConditions.Boss.HighestTierBossOrEvent == -1);
		}

		// Token: 0x02000730 RID: 1840
		public static class Alert
		{
			// Token: 0x04006C42 RID: 27714
			public static readonly ChromaCondition MoonlordComing = new CommonConditions.SceneCondition((SceneMetrics _) => NPC.MoonLordCountdown > 0);

			// Token: 0x04006C43 RID: 27715
			public static readonly ChromaCondition Keybinds = new CommonConditions.SimpleCondition(() => Main.InGameUI.CurrentState == Main.ManageControlsMenu || Main.MenuUI.CurrentState == Main.ManageControlsMenu);

			// Token: 0x04006C44 RID: 27716
			public static readonly ChromaCondition Drowning = new CommonConditions.PlayerCondition((Player player) => player.breath != player.breathMax);

			// Token: 0x04006C45 RID: 27717
			public static readonly ChromaCondition LavaIndicator = new CommonConditions.PlayerCondition((Player player) => player.lavaWet);
		}

		// Token: 0x02000732 RID: 1842
		public static class CriticalAlert
		{
			// Token: 0x04006C47 RID: 27719
			public static readonly ChromaCondition LowLife = new CommonConditions.PlayerCondition((Player player) => Main.ChromaPainter.PotionAlert);

			// Token: 0x04006C48 RID: 27720
			public static readonly ChromaCondition Death = new CommonConditions.PlayerCondition((Player player) => player.dead);
		}
	}
}
