using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.WorldBuilding;

namespace Terraria
{
	// Token: 0x0200003F RID: 63
	public class SceneMetrics
	{
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000225 RID: 549 RVA: 0x00027184 File Offset: 0x00025384
		// (set) Token: 0x06000226 RID: 550 RVA: 0x0002718C File Offset: 0x0002538C
		public uint LastScanTime { get; private set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000227 RID: 551 RVA: 0x00027195 File Offset: 0x00025395
		// (set) Token: 0x06000228 RID: 552 RVA: 0x0002719D File Offset: 0x0002539D
		public Vector2 Center { get; private set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000229 RID: 553 RVA: 0x000271A6 File Offset: 0x000253A6
		// (set) Token: 0x0600022A RID: 554 RVA: 0x000271AE File Offset: 0x000253AE
		public Point TileCenter { get; private set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600022B RID: 555 RVA: 0x000271B7 File Offset: 0x000253B7
		// (set) Token: 0x0600022C RID: 556 RVA: 0x000271BF File Offset: 0x000253BF
		public Point BestOrePosition { get; private set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600022D RID: 557 RVA: 0x000271C8 File Offset: 0x000253C8
		public static int SnowTileThreshold
		{
			get
			{
				if (WorldGen.Skyblock.lowTiles)
				{
					return SceneMetrics.SnowTileSkyblockThreshold;
				}
				return SceneMetrics.SnowTileNormalThreshold;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600022E RID: 558 RVA: 0x000271DC File Offset: 0x000253DC
		public static int DesertTileThreshold
		{
			get
			{
				if (WorldGen.Skyblock.lowTiles)
				{
					return SceneMetrics.DesertTileSkyblockThreshold;
				}
				return SceneMetrics.DesertTileNormalThreshold;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600022F RID: 559 RVA: 0x000271F0 File Offset: 0x000253F0
		// (set) Token: 0x06000230 RID: 560 RVA: 0x000271F8 File Offset: 0x000253F8
		public int ShimmerTileCount { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000231 RID: 561 RVA: 0x00027201 File Offset: 0x00025401
		// (set) Token: 0x06000232 RID: 562 RVA: 0x00027209 File Offset: 0x00025409
		public int EvilTileCount { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000233 RID: 563 RVA: 0x00027212 File Offset: 0x00025412
		// (set) Token: 0x06000234 RID: 564 RVA: 0x0002721A File Offset: 0x0002541A
		public int HolyTileCount { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000235 RID: 565 RVA: 0x00027223 File Offset: 0x00025423
		// (set) Token: 0x06000236 RID: 566 RVA: 0x0002722B File Offset: 0x0002542B
		public int HoneyBlockCount { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000237 RID: 567 RVA: 0x00027234 File Offset: 0x00025434
		// (set) Token: 0x06000238 RID: 568 RVA: 0x0002723C File Offset: 0x0002543C
		public int ActiveMusicBox { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000239 RID: 569 RVA: 0x00027245 File Offset: 0x00025445
		// (set) Token: 0x0600023A RID: 570 RVA: 0x0002724D File Offset: 0x0002544D
		public bool MusicBoxSilence { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600023B RID: 571 RVA: 0x00027256 File Offset: 0x00025456
		// (set) Token: 0x0600023C RID: 572 RVA: 0x0002725E File Offset: 0x0002545E
		public int SandTileCount { get; private set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600023D RID: 573 RVA: 0x00027267 File Offset: 0x00025467
		// (set) Token: 0x0600023E RID: 574 RVA: 0x0002726F File Offset: 0x0002546F
		public int MushroomTileCount { get; private set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600023F RID: 575 RVA: 0x00027278 File Offset: 0x00025478
		// (set) Token: 0x06000240 RID: 576 RVA: 0x00027280 File Offset: 0x00025480
		public int SnowTileCount { get; private set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000241 RID: 577 RVA: 0x00027289 File Offset: 0x00025489
		// (set) Token: 0x06000242 RID: 578 RVA: 0x00027291 File Offset: 0x00025491
		public int WaterCandleCount { get; private set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000243 RID: 579 RVA: 0x0002729A File Offset: 0x0002549A
		// (set) Token: 0x06000244 RID: 580 RVA: 0x000272A2 File Offset: 0x000254A2
		public int PeaceCandleCount { get; private set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000245 RID: 581 RVA: 0x000272AB File Offset: 0x000254AB
		// (set) Token: 0x06000246 RID: 582 RVA: 0x000272B3 File Offset: 0x000254B3
		public int ShadowCandleCount { get; private set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000247 RID: 583 RVA: 0x000272BC File Offset: 0x000254BC
		// (set) Token: 0x06000248 RID: 584 RVA: 0x000272C4 File Offset: 0x000254C4
		public int PartyMonolithCount { get; private set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000249 RID: 585 RVA: 0x000272CD File Offset: 0x000254CD
		// (set) Token: 0x0600024A RID: 586 RVA: 0x000272D5 File Offset: 0x000254D5
		public int MeteorTileCount { get; private set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600024B RID: 587 RVA: 0x000272DE File Offset: 0x000254DE
		// (set) Token: 0x0600024C RID: 588 RVA: 0x000272E6 File Offset: 0x000254E6
		public int BloodTileCount { get; private set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600024D RID: 589 RVA: 0x000272EF File Offset: 0x000254EF
		// (set) Token: 0x0600024E RID: 590 RVA: 0x000272F7 File Offset: 0x000254F7
		public int JungleTileCount { get; private set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600024F RID: 591 RVA: 0x00027300 File Offset: 0x00025500
		// (set) Token: 0x06000250 RID: 592 RVA: 0x00027308 File Offset: 0x00025508
		public int DungeonTileCount { get; private set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000251 RID: 593 RVA: 0x00027311 File Offset: 0x00025511
		// (set) Token: 0x06000252 RID: 594 RVA: 0x00027319 File Offset: 0x00025519
		public bool HasSunflower { get; private set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000253 RID: 595 RVA: 0x00027322 File Offset: 0x00025522
		// (set) Token: 0x06000254 RID: 596 RVA: 0x0002732A File Offset: 0x0002552A
		public bool HasGardenGnome { get; private set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000255 RID: 597 RVA: 0x00027333 File Offset: 0x00025533
		// (set) Token: 0x06000256 RID: 598 RVA: 0x0002733B File Offset: 0x0002553B
		public bool HasClock { get; private set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000257 RID: 599 RVA: 0x00027344 File Offset: 0x00025544
		// (set) Token: 0x06000258 RID: 600 RVA: 0x0002734C File Offset: 0x0002554C
		public bool HasCampfire { get; private set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000259 RID: 601 RVA: 0x00027355 File Offset: 0x00025555
		// (set) Token: 0x0600025A RID: 602 RVA: 0x0002735D File Offset: 0x0002555D
		public bool HasStarInBottle { get; private set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600025B RID: 603 RVA: 0x00027366 File Offset: 0x00025566
		// (set) Token: 0x0600025C RID: 604 RVA: 0x0002736E File Offset: 0x0002556E
		public bool HasHeartLantern { get; private set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600025D RID: 605 RVA: 0x00027377 File Offset: 0x00025577
		// (set) Token: 0x0600025E RID: 606 RVA: 0x0002737F File Offset: 0x0002557F
		public int ActiveFountainColor { get; private set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600025F RID: 607 RVA: 0x00027388 File Offset: 0x00025588
		// (set) Token: 0x06000260 RID: 608 RVA: 0x00027390 File Offset: 0x00025590
		public int ActiveMonolithType { get; private set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000261 RID: 609 RVA: 0x00027399 File Offset: 0x00025599
		// (set) Token: 0x06000262 RID: 610 RVA: 0x000273A1 File Offset: 0x000255A1
		public bool BloodMoonMonolith { get; private set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000263 RID: 611 RVA: 0x000273AA File Offset: 0x000255AA
		// (set) Token: 0x06000264 RID: 612 RVA: 0x000273B2 File Offset: 0x000255B2
		public bool MoonLordMonolith { get; private set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000265 RID: 613 RVA: 0x000273BB File Offset: 0x000255BB
		// (set) Token: 0x06000266 RID: 614 RVA: 0x000273C3 File Offset: 0x000255C3
		public bool EchoMonolith { get; private set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000267 RID: 615 RVA: 0x000273CC File Offset: 0x000255CC
		// (set) Token: 0x06000268 RID: 616 RVA: 0x000273D4 File Offset: 0x000255D4
		public int ShimmerMonolithState { get; private set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000269 RID: 617 RVA: 0x000273DD File Offset: 0x000255DD
		// (set) Token: 0x0600026A RID: 618 RVA: 0x000273E5 File Offset: 0x000255E5
		public bool CRTMonolith { get; private set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600026B RID: 619 RVA: 0x000273EE File Offset: 0x000255EE
		// (set) Token: 0x0600026C RID: 620 RVA: 0x000273F6 File Offset: 0x000255F6
		public bool RetroMonolith { get; private set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600026D RID: 621 RVA: 0x000273FF File Offset: 0x000255FF
		// (set) Token: 0x0600026E RID: 622 RVA: 0x00027407 File Offset: 0x00025607
		public bool NoirMonolith { get; private set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600026F RID: 623 RVA: 0x00027410 File Offset: 0x00025610
		// (set) Token: 0x06000270 RID: 624 RVA: 0x00027418 File Offset: 0x00025618
		public bool RadioThingMonolith { get; private set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00027421 File Offset: 0x00025621
		// (set) Token: 0x06000272 RID: 626 RVA: 0x00027429 File Offset: 0x00025629
		public bool HasCatBast { get; private set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000273 RID: 627 RVA: 0x00027432 File Offset: 0x00025632
		// (set) Token: 0x06000274 RID: 628 RVA: 0x0002743A File Offset: 0x0002563A
		public int GraveyardTileCount { get; private set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00027443 File Offset: 0x00025643
		// (set) Token: 0x06000276 RID: 630 RVA: 0x0002744B File Offset: 0x0002564B
		public int DesertSandTileCount { get; private set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000277 RID: 631 RVA: 0x00027454 File Offset: 0x00025654
		// (set) Token: 0x06000278 RID: 632 RVA: 0x0002745C File Offset: 0x0002565C
		public int OceanSandTileCount { get; private set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000279 RID: 633 RVA: 0x00027465 File Offset: 0x00025665
		public bool EnoughTilesForShimmer
		{
			get
			{
				return this.ShimmerTileCount >= SceneMetrics.ShimmerTileThreshold;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600027A RID: 634 RVA: 0x00027477 File Offset: 0x00025677
		public bool EnoughTilesForJungle
		{
			get
			{
				return this.JungleTileCount >= SceneMetrics.JungleTileThreshold;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600027B RID: 635 RVA: 0x00027489 File Offset: 0x00025689
		public bool EnoughTilesForHallow
		{
			get
			{
				return this.HolyTileCount >= SceneMetrics.HallowTileThreshold;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0002749B File Offset: 0x0002569B
		public bool EnoughTilesForSnow
		{
			get
			{
				return this.SnowTileCount >= SceneMetrics.SnowTileThreshold;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600027D RID: 637 RVA: 0x000274AD File Offset: 0x000256AD
		public bool EnoughTilesForGlowingMushroom
		{
			get
			{
				return this.MushroomTileCount >= SceneMetrics.MushroomTileThreshold;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600027E RID: 638 RVA: 0x000274BF File Offset: 0x000256BF
		public bool EnoughTilesForDesert
		{
			get
			{
				return this.DesertSandTileCount >= SceneMetrics.DesertTileThreshold;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600027F RID: 639 RVA: 0x000274D1 File Offset: 0x000256D1
		public bool EnoughTilesForCorruption
		{
			get
			{
				return this.EvilTileCount >= SceneMetrics.CorruptionTileThreshold;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000280 RID: 640 RVA: 0x000274E3 File Offset: 0x000256E3
		public bool EnoughTilesForCrimson
		{
			get
			{
				return this.BloodTileCount >= SceneMetrics.CrimsonTileThreshold;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000281 RID: 641 RVA: 0x000274F5 File Offset: 0x000256F5
		public bool EnoughTilesForMeteor
		{
			get
			{
				return this.MeteorTileCount >= SceneMetrics.MeteorTileThreshold;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000282 RID: 642 RVA: 0x00027507 File Offset: 0x00025707
		public bool EnoughTilesForDungeon
		{
			get
			{
				return this.DungeonTileCount >= SceneMetrics.DungeonTileThreshold;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00027519 File Offset: 0x00025719
		public bool EnoughTilesForGraveyard
		{
			get
			{
				return this.GraveyardTileCount >= SceneMetrics.GraveyardTileThreshold;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0002752B File Offset: 0x0002572B
		// (set) Token: 0x06000285 RID: 645 RVA: 0x00027533 File Offset: 0x00025733
		public bool BehindBackwall { get; private set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0002753C File Offset: 0x0002573C
		public bool CloseEnoughToSolarTower
		{
			get
			{
				return this.WithinRangeOfNPC(517, (double)SceneMetrics.NPCEventZoneRadius);
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0002754F File Offset: 0x0002574F
		public bool CloseEnoughToVortexTower
		{
			get
			{
				return this.WithinRangeOfNPC(422, (double)SceneMetrics.NPCEventZoneRadius);
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000288 RID: 648 RVA: 0x00027562 File Offset: 0x00025762
		public bool CloseEnoughToNebulaTower
		{
			get
			{
				return this.WithinRangeOfNPC(507, (double)SceneMetrics.NPCEventZoneRadius);
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000289 RID: 649 RVA: 0x00027575 File Offset: 0x00025775
		public bool CloseEnoughToStardustTower
		{
			get
			{
				return this.WithinRangeOfNPC(493, (double)SceneMetrics.NPCEventZoneRadius);
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600028A RID: 650 RVA: 0x00027588 File Offset: 0x00025788
		public bool CloseEnoughToDD2LanePortal
		{
			get
			{
				return this.WithinRangeOfNPC(549, (double)SceneMetrics.NPCEventZoneRadius);
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0002759C File Offset: 0x0002579C
		public float? DistanceToMoonLord
		{
			get
			{
				Vector2 vector = this.ClosestNPCPosition[398];
				if (vector == Vector2.Zero)
				{
					return null;
				}
				return new float?(Vector2.Distance(this.Center, vector));
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600028C RID: 652 RVA: 0x000275E4 File Offset: 0x000257E4
		public float? MoonLordSkyIntensity
		{
			get
			{
				float? distanceToMoonLord = Main.SceneMetrics.DistanceToMoonLord;
				if (distanceToMoonLord != null)
				{
					float value = distanceToMoonLord.Value;
					return new float?(1f - Utils.SmoothStep(3000f, 6000f, value));
				}
				return null;
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00027632 File Offset: 0x00025832
		public bool AnyNPCs(int type)
		{
			return this.ClosestNPCPosition[type] != Vector2.Zero;
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600028E RID: 654 RVA: 0x0002764A File Offset: 0x0002584A
		// (set) Token: 0x0600028F RID: 655 RVA: 0x00027652 File Offset: 0x00025852
		public int TownNPCCount { get; private set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0002765B File Offset: 0x0002585B
		// (set) Token: 0x06000291 RID: 657 RVA: 0x00027663 File Offset: 0x00025863
		public Player PerspectivePlayer { get; private set; }

		// Token: 0x06000292 RID: 658 RVA: 0x0002766C File Offset: 0x0002586C
		public SceneMetrics()
		{
			this.Reset();
		}

		// Token: 0x06000293 RID: 659 RVA: 0x000276C8 File Offset: 0x000258C8
		public void Scan(SceneMetricsScanSettings settings)
		{
			if (this.LastScanTime == Main.GameUpdateCount && this.Center == settings.BiomeScanCenterPositionInWorld)
			{
				return;
			}
			this.Reset();
			this.LastScanTime = Main.GameUpdateCount;
			this.Center = settings.BiomeScanCenterPositionInWorld;
			this.TileCenter = this.Center.ToTileCoordinates().ClampedInWorld(0);
			this.ScanTiles();
			if (settings.VisualScanArea != null)
			{
				this.ScanOnScreenTiles(settings.VisualScanArea.Value);
			}
			if (settings.ScanNPCPositions)
			{
				this.ScanNPCPositions();
			}
			this.AggregateTileCounts();
			this.CalculateZones();
			if (settings.PerspectivePlayer != null)
			{
				this.AddPlayerEffects(settings.PerspectivePlayer);
			}
			this.CanPlayCreditsRoll = (this.ActiveMusicBox == 85);
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00027790 File Offset: 0x00025990
		private void ScanTiles()
		{
			Rectangle tileRectangle = Utils.CenteredRectangle(this.TileCenter, SceneMetrics.ZoneScanSize);
			tileRectangle = WorldUtils.ClampToWorld(tileRectangle, 0);
			for (int i = tileRectangle.Left; i < tileRectangle.Right; i++)
			{
				for (int j = tileRectangle.Top; j < tileRectangle.Bottom; j++)
				{
					Tile tile = Main.tile[i, j];
					if (tile != null)
					{
						if (!tile.active())
						{
							if (tile.liquid > 0)
							{
								this._liquidCounts[(int)tile.liquidType()]++;
							}
						}
						else
						{
							this._tileCounts[(int)tile.type]++;
							if (TileID.Sets.isDesertBiomeSand[(int)tile.type] && WorldGen.oceanDepths(i, j))
							{
								int num = this.OceanSandTileCount;
								this.OceanSandTileCount = num + 1;
							}
							if (TileID.Sets.Campfires[(int)tile.type] && tile.frameY < 36)
							{
								this.HasCampfire = true;
							}
							if (tile.type == 49 && tile.frameX < 18)
							{
								int num = this.WaterCandleCount;
								this.WaterCandleCount = num + 1;
							}
							if (tile.type == 372 && tile.frameX < 18)
							{
								int num = this.PeaceCandleCount;
								this.PeaceCandleCount = num + 1;
							}
							if (tile.type == 646 && tile.frameX < 18)
							{
								int num = this.ShadowCandleCount;
								this.ShadowCandleCount = num + 1;
							}
							if (tile.type == 405 && tile.frameX < 54)
							{
								this.HasCampfire = true;
							}
							if (tile.type == 506 && tile.frameX < 72)
							{
								this.HasCatBast = true;
							}
							if (tile.type == 42 && tile.frameY >= 324 && tile.frameY <= 358)
							{
								this.HasHeartLantern = true;
							}
							if (tile.type == 42 && tile.frameY >= 252 && tile.frameY <= 286)
							{
								this.HasStarInBottle = true;
							}
							if (tile.type == 91)
							{
								int num2 = (int)(tile.frameX / 18);
								for (short num3 = tile.frameY; num3 >= 54; num3 -= 54)
								{
									num2 += 111;
								}
								bool flag = false;
								if ((tile.frameX < 396 && tile.frameY < 54) || num2 == 311 || num2 == 312)
								{
									flag = true;
								}
								if (!flag)
								{
									int num4 = (int)(tile.frameX / 18 - 21);
									for (int k = (int)tile.frameY; k >= 54; k -= 54)
									{
										num4 += 90;
										num4 += 21;
									}
									if (num2 >= 311)
									{
										num4--;
									}
									if (num2 >= 312)
									{
										num4--;
									}
									int num5 = BannerSystem.BannerToItem(num4);
									if (ItemID.Sets.BannerStrength.IndexInRange(num5) && ItemID.Sets.BannerStrength[num5].Enabled)
									{
										this.NPCBannerBuff[num4] = true;
										this.hasBanner = true;
									}
								}
							}
							this.UpdateOreFinder(new Point(i, j), tile);
						}
					}
				}
			}
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00027AA4 File Offset: 0x00025CA4
		private void ScanOnScreenTiles(Rectangle visualScanArea)
		{
			visualScanArea = WorldUtils.ClampToWorld(visualScanArea, 0);
			for (int i = visualScanArea.Left; i < visualScanArea.Right; i++)
			{
				for (int j = visualScanArea.Top; j < visualScanArea.Bottom; j++)
				{
					Tile tile = Main.tile[i, j];
					if (tile != null && tile.active())
					{
						if (tile.type == 104)
						{
							this.HasClock = true;
						}
						ushort type = tile.type;
						if (type <= 509)
						{
							if (type <= 207)
							{
								if (type != 139)
								{
									if (type == 207)
									{
										if (tile.frameY >= 72)
										{
											switch (tile.frameX / 36)
											{
											case 0:
												this.ActiveFountainColor = 0;
												break;
											case 1:
												this.ActiveFountainColor = 12;
												break;
											case 2:
												this.ActiveFountainColor = 3;
												break;
											case 3:
												this.ActiveFountainColor = 5;
												break;
											case 4:
												this.ActiveFountainColor = 2;
												break;
											case 5:
												this.ActiveFountainColor = 10;
												break;
											case 6:
												this.ActiveFountainColor = 4;
												break;
											case 7:
												this.ActiveFountainColor = 9;
												break;
											case 8:
												this.ActiveFountainColor = 8;
												break;
											case 9:
												this.ActiveFountainColor = 6;
												break;
											default:
												this.ActiveFountainColor = -1;
												break;
											}
										}
									}
								}
								else if (tile.frameX >= 36)
								{
									int num = (int)(tile.frameY / 36);
									if (num == 100)
									{
										this.MusicBoxSilence = true;
									}
									else
									{
										this.ActiveMusicBox = num;
									}
								}
							}
							else if (type != 410)
							{
								if (type != 480)
								{
									if (type == 509)
									{
										if (tile.frameY >= 56)
										{
											this.ActiveMonolithType = 4;
										}
									}
								}
								else if (tile.frameY >= 54)
								{
									this.BloodMoonMonolith = true;
								}
							}
							else if (tile.frameY >= 56)
							{
								int activeMonolithType = (int)(tile.frameX / 36);
								this.ActiveMonolithType = activeMonolithType;
							}
						}
						else if (type <= 720)
						{
							if (type != 657)
							{
								if (type != 658)
								{
									if (type == 720)
									{
										if (tile.frameY >= 54)
										{
											this.CRTMonolith = true;
										}
									}
								}
								else
								{
									int shimmerMonolithState = (int)(tile.frameY / 54);
									this.ShimmerMonolithState = shimmerMonolithState;
								}
							}
							else if (tile.frameY >= 54)
							{
								this.EchoMonolith = true;
							}
						}
						else if (type != 721)
						{
							if (type != 725)
							{
								if (type == 733)
								{
									if (tile.frameY >= 54)
									{
										this.RadioThingMonolith = true;
									}
								}
							}
							else if (tile.frameY >= 54)
							{
								this.NoirMonolith = true;
							}
						}
						else if (tile.frameY >= 54)
						{
							this.RetroMonolith = true;
						}
					}
				}
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00027D9C File Offset: 0x00025F9C
		private void AggregateTileCounts()
		{
			int num = -10;
			if (Main.infectedSeed)
			{
				num *= 3;
			}
			if (this._tileCounts[27] > 0)
			{
				this.HasSunflower = true;
			}
			if (this._tileCounts[567] > 0)
			{
				this.HasGardenGnome = true;
			}
			this.ShimmerTileCount = this._liquidCounts[3];
			this.HoneyBlockCount = this._tileCounts[229];
			this.HolyTileCount = this._tileCounts[109] + this._tileCounts[492] + this._tileCounts[110] + this._tileCounts[113] + this._tileCounts[117] + this._tileCounts[116] + this._tileCounts[164] + this._tileCounts[403] + this._tileCounts[402];
			this.SnowTileCount = this._tileCounts[147] + this._tileCounts[148] + this._tileCounts[161] + this._tileCounts[162] + this._tileCounts[164] + this._tileCounts[163] + this._tileCounts[200];
			if (Main.remixWorld)
			{
				this.JungleTileCount = this._tileCounts[60] + this._tileCounts[61] + this._tileCounts[62] + this._tileCounts[74] + this._tileCounts[225];
				this.EvilTileCount = this._tileCounts[23] + this._tileCounts[661] + this._tileCounts[24] + this._tileCounts[25] + this._tileCounts[32] + this._tileCounts[112] + this._tileCounts[163] + this._tileCounts[400] + this._tileCounts[398] + this._tileCounts[27] * num + this._tileCounts[474];
				this.BloodTileCount = this._tileCounts[199] + this._tileCounts[662] + this._tileCounts[201] + this._tileCounts[203] + this._tileCounts[200] + this._tileCounts[401] + this._tileCounts[399] + this._tileCounts[234] + this._tileCounts[352] + this._tileCounts[27] * num + this._tileCounts[195];
			}
			else
			{
				this.JungleTileCount = this._tileCounts[60] + this._tileCounts[61] + this._tileCounts[62] + this._tileCounts[74] + this._tileCounts[226] + this._tileCounts[225];
				this.EvilTileCount = this._tileCounts[23] + this._tileCounts[661] + this._tileCounts[24] + this._tileCounts[25] + this._tileCounts[32] + this._tileCounts[112] + this._tileCounts[163] + this._tileCounts[400] + this._tileCounts[398] + this._tileCounts[27] * num;
				this.BloodTileCount = this._tileCounts[199] + this._tileCounts[662] + this._tileCounts[201] + this._tileCounts[203] + this._tileCounts[200] + this._tileCounts[401] + this._tileCounts[399] + this._tileCounts[234] + this._tileCounts[352] + this._tileCounts[27] * num;
			}
			this.MushroomTileCount = this._tileCounts[70] + this._tileCounts[71] + this._tileCounts[72] + this._tileCounts[528];
			this.MeteorTileCount = this._tileCounts[37];
			this.DungeonTileCount = this._tileCounts[41] + this._tileCounts[43] + this._tileCounts[44] + this._tileCounts[481] + this._tileCounts[482] + this._tileCounts[483];
			this.SandTileCount = this._tileCounts[53] + this._tileCounts[112] + this._tileCounts[116] + this._tileCounts[234] + this._tileCounts[397] + this._tileCounts[398] + this._tileCounts[402] + this._tileCounts[399] + this._tileCounts[396] + this._tileCounts[400] + this._tileCounts[403] + this._tileCounts[401];
			this.PartyMonolithCount = this._tileCounts[455];
			this.GraveyardTileCount = this._tileCounts[85];
			this.GraveyardTileCount -= this._tileCounts[27] / 2;
			if (this._tileCounts[27] > 0)
			{
				this.HasSunflower = true;
			}
			if (this.GraveyardTileCount > SceneMetrics.GraveyardTileMin)
			{
				this.HasSunflower = false;
			}
			if (this.GraveyardTileCount < 0)
			{
				this.GraveyardTileCount = 0;
			}
			if (this.HolyTileCount < 0)
			{
				this.HolyTileCount = 0;
			}
			if (this.EvilTileCount < 0)
			{
				this.EvilTileCount = 0;
			}
			if (this.BloodTileCount < 0)
			{
				this.BloodTileCount = 0;
			}
			int holyTileCount = this.HolyTileCount;
			this.HolyTileCount -= this.EvilTileCount;
			this.HolyTileCount -= this.BloodTileCount;
			this.EvilTileCount -= holyTileCount;
			this.BloodTileCount -= holyTileCount;
			if (this.HolyTileCount < 0)
			{
				this.HolyTileCount = 0;
			}
			if (this.EvilTileCount < 0)
			{
				this.EvilTileCount = 0;
			}
			if (this.BloodTileCount < 0)
			{
				this.BloodTileCount = 0;
			}
			this.DesertSandTileCount = Math.Max(0, this.SandTileCount - this.OceanSandTileCount);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x000283C4 File Offset: 0x000265C4
		private void CalculateZones()
		{
			Tile tileSafely = Framing.GetTileSafely(this.TileCenter);
			this.BehindBackwall = (tileSafely.wall > 0);
			this.ZoneSkyHeight = ((double)this.TileCenter.Y <= Main.worldSurface * 0.3499999940395355);
			this.ZoneOverworldHeight = ((double)this.TileCenter.Y <= Main.worldSurface && (double)this.TileCenter.Y > Main.worldSurface * 0.3499999940395355);
			this.BelowSurface = ((double)this.TileCenter.Y > Main.worldSurface);
			this.ZoneDirtLayerHeight = ((double)this.TileCenter.Y <= Main.rockLayer && (double)this.TileCenter.Y > Main.worldSurface);
			this.ZoneRockLayerHeight = (this.TileCenter.Y <= Main.UnderworldLayer && (double)this.TileCenter.Y > Main.rockLayer);
			this.ZoneUnderworldHeight = (this.TileCenter.Y > Main.UnderworldLayer);
			this.ZoneCorrupt = this.EnoughTilesForCorruption;
			this.ZoneCrimson = this.EnoughTilesForCrimson;
			this.ZoneHallow = this.EnoughTilesForHallow;
			this.ZoneJungle = (this.EnoughTilesForJungle && !this.ZoneUnderworldHeight);
			this.ZoneSnow = this.EnoughTilesForSnow;
			this.ZoneDesert = this.EnoughTilesForDesert;
			this.ZoneGlowshroom = this.EnoughTilesForGlowingMushroom;
			this.ZoneMeteor = this.EnoughTilesForMeteor;
			this.ZoneGraveyard = this.EnoughTilesForGraveyard;
			double num = Main.worldSurface;
			if (Main.drunkWorld || !Main.isThereAWorldSurface)
			{
				num = Math.Max(num, (double)(Main.dungeonY + 40));
			}
			this.ZoneDungeon = (this.EnoughTilesForDungeon && (double)this.TileCenter.Y > num && Main.wallDungeon[(int)tileSafely.wall]);
			this.ZoneLihzhardTemple = (tileSafely.wall == 87);
			this.ZoneGranite = (tileSafely.wall == 184 || tileSafely.wall == 180);
			this.ZoneMarble = (tileSafely.wall == 183 || tileSafely.wall == 178);
			this.ZoneHive = (tileSafely.wall == 108 || tileSafely.wall == 86);
			this.ZoneGemCave = (tileSafely.wall >= 48 && tileSafely.wall <= 53);
			this.ZoneBeach = WorldGen.oceanDepths(this.TileCenter.X, this.TileCenter.Y);
			this.ZoneUndergroundDesert = (this.ZoneDesert && this.BelowSurface && (WallID.Sets.Conversion.Sandstone[(int)tileSafely.wall] || WallID.Sets.Conversion.HardenedSand[(int)tileSafely.wall] || tileSafely.wall == 223) && !Main.wallHouse[(int)tileSafely.wall]);
			this.SurfaceAtmospherics = WorldGen.IsSurfaceForAtmospherics(this.TileCenter);
			if (Main.remixWorld && this.ZoneDungeon)
			{
				this.SurfaceAtmospherics = false;
			}
			this.ZoneRain = (Main.raining && this.SurfaceAtmospherics);
			this.ZoneSandstorm = (this.ZoneDesert && this.SurfaceAtmospherics && Sandstorm.Happening);
			if (this.ZoneSandstorm)
			{
				this.ZoneRain = false;
			}
			this.UndergroundForShimmering = ((double)this.TileCenter.Y > Main.worldSurface + 84.0 && this.TileCenter.Y < Main.maxTilesY - 396);
			this.ZoneShimmer = (this.EnoughTilesForShimmer && this.UndergroundForShimmering && !this.ZoneDungeon);
			this.ZoneWaterCandle = (this.WaterCandleCount > 0);
			this.ZonePeaceCandle = (this.PeaceCandleCount > 0);
			this.ZoneShadowCandle = (this.ShadowCandleCount > 0);
			if (Main.dualDungeonsSeed && this.BelowSurface && !this.ZoneUnderworldHeight)
			{
				NPCSpawningFlagsForDualDungeons npcspawningFlagsForDualDungeons = default(NPCSpawningFlagsForDualDungeons);
				int num2 = 0;
				while (num2 < 300 && (!npcspawningFlagsForDualDungeons.CanScan(this.TileCenter.X, this.TileCenter.Y + num2) || !npcspawningFlagsForDualDungeons.ScanZonesFor(this.TileCenter.X, this.TileCenter.Y + num2)))
				{
					num2++;
				}
				this.ZoneDungeon = (npcspawningFlagsForDualDungeons.ZoneDungeon && Main.wallDungeon[(int)tileSafely.wall]);
				this.ZoneSnow = npcspawningFlagsForDualDungeons.ZoneSnow;
				this.ZoneGlowshroom = npcspawningFlagsForDualDungeons.ZoneGlowshroom;
				this.ZoneCorrupt = npcspawningFlagsForDualDungeons.ZoneCorrupt;
				this.ZoneCrimson = npcspawningFlagsForDualDungeons.ZoneCrimson;
				this.ZoneJungle = npcspawningFlagsForDualDungeons.ZoneJungle;
				this.ZoneHallow = npcspawningFlagsForDualDungeons.ZoneHallow;
				this.ZoneLihzhardTemple = npcspawningFlagsForDualDungeons.ZoneLihzhardTemple;
				this.ZoneUndergroundDesert = (npcspawningFlagsForDualDungeons.ZoneUndergroundDesert && (WallID.Sets.Conversion.Sandstone[(int)tileSafely.wall] || WallID.Sets.Conversion.HardenedSand[(int)tileSafely.wall] || tileSafely.wall == 223) && !Main.wallHouse[(int)tileSafely.wall]);
			}
		}

		// Token: 0x06000298 RID: 664 RVA: 0x000288DC File Offset: 0x00026ADC
		private void ScanNPCPositions()
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc.active)
				{
					Vector2 vector = this.ClosestNPCPosition[npc.type];
					if (vector == Vector2.Zero || Vector2.DistanceSquared(this.Center, npc.Center) < Vector2.DistanceSquared(this.Center, vector))
					{
						this.ClosestNPCPosition[npc.type] = npc.Center;
					}
					if (npc.townNPC && Utils.CenteredRectangle(this.Center, SceneMetrics.TownNPCRectSize).Contains(npc.Center.ToPoint()))
					{
						int townNPCCount = this.TownNPCCount;
						this.TownNPCCount = townNPCCount + 1;
					}
				}
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x000289A8 File Offset: 0x00026BA8
		private void AddPlayerEffects(Player player)
		{
			this.PerspectivePlayer = player;
			if (player.inventory[player.selectedItem].type == 148)
			{
				this.ZoneWaterCandle = true;
			}
			if (player.inventory[player.selectedItem].type == 3117)
			{
				this.ZonePeaceCandle = true;
			}
			if (player.inventory[player.selectedItem].type == 5322)
			{
				this.ZoneShadowCandle = true;
			}
			if (player.musicBox >= 0)
			{
				this.ActiveMusicBox = player.musicBox;
			}
			if (player.musicBoxSilence)
			{
				this.MusicBoxSilence = true;
			}
			if (player.happyFunTorchTime)
			{
				this.InTorchGodMinigame = true;
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00028A4F File Offset: 0x00026C4F
		public int GetTileCount(ushort tileId)
		{
			return this._tileCounts[(int)tileId];
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00028A5C File Offset: 0x00026C5C
		public void Reset()
		{
			this.LastScanTime = uint.MaxValue;
			Array.Clear(this._tileCounts, 0, this._tileCounts.Length);
			Array.Clear(this._liquidCounts, 0, this._liquidCounts.Length);
			Array.Clear(this.ClosestNPCPosition, 0, this.ClosestNPCPosition.Length);
			this.SandTileCount = 0;
			this.EvilTileCount = 0;
			this.BloodTileCount = 0;
			this.GraveyardTileCount = 0;
			this.DesertSandTileCount = 0;
			this.MushroomTileCount = 0;
			this.SnowTileCount = 0;
			this.HolyTileCount = 0;
			this.HoneyBlockCount = 0;
			this.ShimmerTileCount = 0;
			this.MeteorTileCount = 0;
			this.JungleTileCount = 0;
			this.DungeonTileCount = 0;
			this.OceanSandTileCount = 0;
			this.HasCampfire = false;
			this.HasSunflower = false;
			this.HasGardenGnome = false;
			this.HasStarInBottle = false;
			this.HasHeartLantern = false;
			this.HasClock = false;
			this.HasCatBast = false;
			this.ActiveMusicBox = -1;
			this.MusicBoxSilence = false;
			this.WaterCandleCount = 0;
			this.PeaceCandleCount = 0;
			this.ShadowCandleCount = 0;
			this.ActiveFountainColor = -1;
			this.ActiveMonolithType = -1;
			this.PartyMonolithCount = 0;
			this.BloodMoonMonolith = false;
			this.MoonLordMonolith = false;
			this.EchoMonolith = false;
			this.ShimmerMonolithState = 0;
			this.CRTMonolith = false;
			this.RetroMonolith = false;
			this.NoirMonolith = false;
			this.RadioThingMonolith = false;
			this.BehindBackwall = false;
			this.BelowSurface = false;
			this.ZoneSkyHeight = false;
			this.ZoneOverworldHeight = false;
			this.ZoneDirtLayerHeight = false;
			this.ZoneRockLayerHeight = false;
			this.ZoneUnderworldHeight = false;
			this.ZoneCorrupt = false;
			this.ZoneCrimson = false;
			this.ZoneHallow = false;
			this.ZoneJungle = false;
			this.ZoneSnow = false;
			this.ZoneDesert = false;
			this.ZoneGlowshroom = false;
			this.ZoneMeteor = false;
			this.ZoneGraveyard = false;
			this.ZoneDungeon = false;
			this.ZoneLihzhardTemple = false;
			this.ZoneGranite = false;
			this.ZoneMarble = false;
			this.ZoneHive = false;
			this.ZoneGemCave = false;
			this.ZoneBeach = false;
			this.ZoneUndergroundDesert = false;
			this.SurfaceAtmospherics = false;
			this.ZoneRain = false;
			this.ZoneSandstorm = false;
			this.UndergroundForShimmering = false;
			this.ZoneShimmer = false;
			this.ZoneWaterCandle = false;
			this.ZonePeaceCandle = false;
			this.ZoneShadowCandle = false;
			this.InTorchGodMinigame = false;
			Array.Clear(this.NPCBannerBuff, 0, this.NPCBannerBuff.Length);
			this.hasBanner = false;
			this.CanPlayCreditsRoll = false;
			this.BestOreType = -1;
			this.BestOrePosition = default(Point);
			this._bestOreDistSq = int.MaxValue;
			this.TownNPCCount = 0;
			this.PerspectivePlayer = SceneMetrics._dummyPlayer;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00028CEC File Offset: 0x00026EEC
		private void UpdateOreFinder(Point pos, Tile tile)
		{
			int num = (int)Main.tileOreFinderPriority[(int)tile.type];
			if (num <= 0)
			{
				return;
			}
			int num2 = (int)((this.BestOreType < 0) ? -1 : Main.tileOreFinderPriority[this.BestOreType]);
			if (num < num2)
			{
				return;
			}
			if (!SceneMetrics.IsValidForOreFinder(tile))
			{
				return;
			}
			Point point = new Point(pos.X - this.TileCenter.X, pos.Y - this.TileCenter.Y);
			int num3 = point.X * point.X + point.Y * point.Y;
			if (num == num2 && num3 >= this._bestOreDistSq)
			{
				return;
			}
			this.BestOreType = (int)tile.type;
			this.BestOrePosition = pos;
			this._bestOreDistSq = num3;
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00028DA4 File Offset: 0x00026FA4
		public static bool IsValidForOreFinder(Tile t)
		{
			if (t.type == 227)
			{
				return t.frameX >= 272 && t.frameX <= 374;
			}
			return t.type != 129 || t.frameX >= 324;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00028E00 File Offset: 0x00027000
		public bool WithinRangeOfNPC(int type, double range)
		{
			Vector2 vector = this.ClosestNPCPosition[type];
			return vector != Vector2.Zero && (double)Vector2.DistanceSquared(this.Center, vector) <= range * range;
		}

		// Token: 0x04000199 RID: 409
		private static readonly Point AssumedConstantScreenSize = new Point(1920, 1200);

		// Token: 0x0400019A RID: 410
		private static readonly int ZoneScanPadding = 25;

		// Token: 0x0400019B RID: 411
		public static readonly Point ZoneScanSize = new Point(SceneMetrics.AssumedConstantScreenSize.X / 16 + SceneMetrics.ZoneScanPadding * 2 - 1, SceneMetrics.AssumedConstantScreenSize.Y / 16 + SceneMetrics.ZoneScanPadding * 2 - 1);

		// Token: 0x0400019C RID: 412
		public static readonly Vector2 TownNPCRectSize = SceneMetrics.AssumedConstantScreenSize.ToVector2() * 2f;

		// Token: 0x040001A0 RID: 416
		private int _bestOreDistSq;

		// Token: 0x040001A2 RID: 418
		public int BestOreType;

		// Token: 0x040001A3 RID: 419
		public static int ShimmerTileThreshold = 300;

		// Token: 0x040001A4 RID: 420
		public static int CorruptionTileThreshold = 300;

		// Token: 0x040001A5 RID: 421
		public static int CorruptionTileMax = 1000;

		// Token: 0x040001A6 RID: 422
		public static int CrimsonTileThreshold = 300;

		// Token: 0x040001A7 RID: 423
		public static int CrimsonTileMax = 1000;

		// Token: 0x040001A8 RID: 424
		public static int HallowTileThreshold = 125;

		// Token: 0x040001A9 RID: 425
		public static int HallowTileMax = 600;

		// Token: 0x040001AA RID: 426
		public static int JungleTileThreshold = 140;

		// Token: 0x040001AB RID: 427
		public static int JungleTileMax = 700;

		// Token: 0x040001AC RID: 428
		public static int SnowTileNormalThreshold = 1500;

		// Token: 0x040001AD RID: 429
		public static int SnowTileSkyblockThreshold = 300;

		// Token: 0x040001AE RID: 430
		public static int SnowTileMax = 6000;

		// Token: 0x040001AF RID: 431
		public static int DesertTileNormalThreshold = 1500;

		// Token: 0x040001B0 RID: 432
		public static int DesertTileSkyblockThreshold = 300;

		// Token: 0x040001B1 RID: 433
		public static int MushroomTileThreshold = 100;

		// Token: 0x040001B2 RID: 434
		public static int MushroomTileMax = 160;

		// Token: 0x040001B3 RID: 435
		public static int MeteorTileThreshold = 75;

		// Token: 0x040001B4 RID: 436
		public static int DungeonTileThreshold = 250;

		// Token: 0x040001B5 RID: 437
		public static int GraveyardTileMax = 36;

		// Token: 0x040001B6 RID: 438
		public static int GraveyardTileMin = 16;

		// Token: 0x040001B7 RID: 439
		public static int GraveyardTileThreshold = 28;

		// Token: 0x040001DE RID: 478
		public bool BelowSurface;

		// Token: 0x040001DF RID: 479
		public bool ZoneSkyHeight;

		// Token: 0x040001E0 RID: 480
		public bool ZoneOverworldHeight;

		// Token: 0x040001E1 RID: 481
		public bool ZoneDirtLayerHeight;

		// Token: 0x040001E2 RID: 482
		public bool ZoneRockLayerHeight;

		// Token: 0x040001E3 RID: 483
		public bool ZoneUnderworldHeight;

		// Token: 0x040001E4 RID: 484
		public bool ZoneCorrupt;

		// Token: 0x040001E5 RID: 485
		public bool ZoneCrimson;

		// Token: 0x040001E6 RID: 486
		public bool ZoneHallow;

		// Token: 0x040001E7 RID: 487
		public bool ZoneJungle;

		// Token: 0x040001E8 RID: 488
		public bool ZoneSnow;

		// Token: 0x040001E9 RID: 489
		public bool ZoneDesert;

		// Token: 0x040001EA RID: 490
		public bool ZoneGlowshroom;

		// Token: 0x040001EB RID: 491
		public bool ZoneMeteor;

		// Token: 0x040001EC RID: 492
		public bool ZoneGraveyard;

		// Token: 0x040001ED RID: 493
		public bool ZoneDungeon;

		// Token: 0x040001EE RID: 494
		public bool ZoneLihzhardTemple;

		// Token: 0x040001EF RID: 495
		public bool ZoneGranite;

		// Token: 0x040001F0 RID: 496
		public bool ZoneMarble;

		// Token: 0x040001F1 RID: 497
		public bool ZoneHive;

		// Token: 0x040001F2 RID: 498
		public bool ZoneGemCave;

		// Token: 0x040001F3 RID: 499
		public bool ZoneBeach;

		// Token: 0x040001F4 RID: 500
		public bool ZoneUndergroundDesert;

		// Token: 0x040001F5 RID: 501
		public bool ZoneRain;

		// Token: 0x040001F6 RID: 502
		public bool ZoneSandstorm;

		// Token: 0x040001F7 RID: 503
		public bool SurfaceAtmospherics;

		// Token: 0x040001F8 RID: 504
		public bool UndergroundForShimmering;

		// Token: 0x040001F9 RID: 505
		public bool ZoneShimmer;

		// Token: 0x040001FA RID: 506
		public bool ZoneWaterCandle;

		// Token: 0x040001FB RID: 507
		public bool ZonePeaceCandle;

		// Token: 0x040001FC RID: 508
		public bool ZoneShadowCandle;

		// Token: 0x040001FD RID: 509
		public bool InTorchGodMinigame;

		// Token: 0x040001FE RID: 510
		public static int NPCEventZoneRadius = 4000;

		// Token: 0x040001FF RID: 511
		public bool CanPlayCreditsRoll;

		// Token: 0x04000200 RID: 512
		public bool[] NPCBannerBuff = new bool[BannerSystem.MaxBannerTypes];

		// Token: 0x04000201 RID: 513
		public bool hasBanner;

		// Token: 0x04000202 RID: 514
		public Vector2[] ClosestNPCPosition = new Vector2[(int)NPCID.Count];

		// Token: 0x04000205 RID: 517
		private static Player _dummyPlayer = new Player();

		// Token: 0x04000206 RID: 518
		private readonly int[] _tileCounts = new int[(int)TileID.Count];

		// Token: 0x04000207 RID: 519
		private readonly int[] _liquidCounts = new int[(int)LiquidID.Count];
	}
}
