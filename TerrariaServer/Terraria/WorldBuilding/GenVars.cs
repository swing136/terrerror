using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;
using ReLogic.Utilities;
using Terraria.DataStructures;
using Terraria.GameContent.Biomes;
using Terraria.GameContent.Generation.Dungeon;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200017B RID: 379
	public static class GenVars
	{
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600195C RID: 6492 RVA: 0x004F48A3 File Offset: 0x004F2AA3
		// (set) Token: 0x0600195B RID: 6491 RVA: 0x004F488F File Offset: 0x004F2A8F
		public static int CurrentDungeon
		{
			get
			{
				return GenVars._currentDungeon;
			}
			set
			{
				GenVars._currentDungeon = (int)MathHelper.Max(0f, (float)value);
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600195D RID: 6493 RVA: 0x004F48AA File Offset: 0x004F2AAA
		public static DungeonGenVars CurrentDungeonGenVars
		{
			get
			{
				return GenVars.dungeonGenVars[GenVars.CurrentDungeon];
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600195E RID: 6494 RVA: 0x004F48BB File Offset: 0x004F2ABB
		// (set) Token: 0x0600195F RID: 6495 RVA: 0x004F48C2 File Offset: 0x004F2AC2
		public static double DualDungeon_NormalizedDistanceSafeFromDither
		{
			get
			{
				return DungeonControlLine.NormalizedDistanceSafeFromDither;
			}
			set
			{
				DungeonControlLine.NormalizedDistanceSafeFromDither = value;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06001960 RID: 6496 RVA: 0x004F48CA File Offset: 0x004F2ACA
		// (set) Token: 0x06001961 RID: 6497 RVA: 0x004F48D1 File Offset: 0x004F2AD1
		public static bool hardMode
		{
			get
			{
				return Main.hardMode;
			}
			set
			{
				Main.hardMode = value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06001962 RID: 6498 RVA: 0x004F48D9 File Offset: 0x004F2AD9
		// (set) Token: 0x06001963 RID: 6499 RVA: 0x004F48E0 File Offset: 0x004F2AE0
		public static int spawnTileX
		{
			get
			{
				return Main.spawnTileX;
			}
			set
			{
				Main.spawnTileX = value;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06001964 RID: 6500 RVA: 0x004F48E8 File Offset: 0x004F2AE8
		// (set) Token: 0x06001965 RID: 6501 RVA: 0x004F48EF File Offset: 0x004F2AEF
		public static int spawnTileY
		{
			get
			{
				return Main.spawnTileY;
			}
			set
			{
				Main.spawnTileY = value;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06001966 RID: 6502 RVA: 0x004F48F7 File Offset: 0x004F2AF7
		// (set) Token: 0x06001967 RID: 6503 RVA: 0x004F48FE File Offset: 0x004F2AFE
		public static bool[] townNPCCanSpawn
		{
			get
			{
				return Main.townNPCCanSpawn;
			}
			set
			{
				Main.townNPCCanSpawn = value;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06001968 RID: 6504 RVA: 0x004F4906 File Offset: 0x004F2B06
		// (set) Token: 0x06001969 RID: 6505 RVA: 0x004F490D File Offset: 0x004F2B0D
		public static bool[] tileSolid
		{
			get
			{
				return Main.tileSolid;
			}
			set
			{
				Main.tileSolid = value;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600196A RID: 6506 RVA: 0x004F4915 File Offset: 0x004F2B15
		// (set) Token: 0x0600196B RID: 6507 RVA: 0x004F491C File Offset: 0x004F2B1C
		public static double mainWorldSurface
		{
			get
			{
				return Main.worldSurface;
			}
			set
			{
				Main.worldSurface = value;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600196C RID: 6508 RVA: 0x004F4924 File Offset: 0x004F2B24
		// (set) Token: 0x0600196D RID: 6509 RVA: 0x004F492B File Offset: 0x004F2B2B
		public static double mainRockLayer
		{
			get
			{
				return Main.rockLayer;
			}
			set
			{
				Main.rockLayer = value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600196E RID: 6510 RVA: 0x004F4933 File Offset: 0x004F2B33
		// (set) Token: 0x0600196F RID: 6511 RVA: 0x004F493A File Offset: 0x004F2B3A
		public static int mainDungeonX
		{
			get
			{
				return Main.dungeonX;
			}
			set
			{
				Main.dungeonX = value;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06001970 RID: 6512 RVA: 0x004F4942 File Offset: 0x004F2B42
		// (set) Token: 0x06001971 RID: 6513 RVA: 0x004F4949 File Offset: 0x004F2B49
		public static int mainDungeonY
		{
			get
			{
				return Main.dungeonY;
			}
			set
			{
				Main.dungeonY = value;
			}
		}

		// Token: 0x04001538 RID: 5432
		[JsonIgnore]
		public static WorldGenConfiguration configuration;

		// Token: 0x04001539 RID: 5433
		public static StructureMap structures;

		// Token: 0x0400153A RID: 5434
		public static int copper;

		// Token: 0x0400153B RID: 5435
		public static int iron;

		// Token: 0x0400153C RID: 5436
		public static int silver;

		// Token: 0x0400153D RID: 5437
		public static int gold;

		// Token: 0x0400153E RID: 5438
		public static int copperBar = 20;

		// Token: 0x0400153F RID: 5439
		public static int ironBar = 22;

		// Token: 0x04001540 RID: 5440
		public static int silverBar = 21;

		// Token: 0x04001541 RID: 5441
		public static int goldBar = 19;

		// Token: 0x04001542 RID: 5442
		public static bool worldSpawnHasBeenRandomized = false;

		// Token: 0x04001543 RID: 5443
		public static List<LandmassData> landmassData = new List<LandmassData>();

		// Token: 0x04001544 RID: 5444
		public static int remixSurfaceLayerLow;

		// Token: 0x04001545 RID: 5445
		public static int remixSurfaceLayerHigh;

		// Token: 0x04001546 RID: 5446
		public static int remixMushroomLayerLow;

		// Token: 0x04001547 RID: 5447
		public static int remixMushroomLayerHigh;

		// Token: 0x04001548 RID: 5448
		public static int lowestCloud = -1;

		// Token: 0x04001549 RID: 5449
		public static int boulderPetsPlaced = 0;

		// Token: 0x0400154A RID: 5450
		public static ushort crimStoneWall = 83;

		// Token: 0x0400154B RID: 5451
		public static ushort crimStone = 203;

		// Token: 0x0400154C RID: 5452
		public static ushort ebonStoneWall = 3;

		// Token: 0x0400154D RID: 5453
		public static ushort ebonStone = 25;

		// Token: 0x0400154E RID: 5454
		public static ushort mossTile = 179;

		// Token: 0x0400154F RID: 5455
		public static ushort mossWall = 54;

		// Token: 0x04001550 RID: 5456
		public static int lavaLine;

		// Token: 0x04001551 RID: 5457
		public static int waterLine;

		// Token: 0x04001552 RID: 5458
		public static double worldSurfaceLow;

		// Token: 0x04001553 RID: 5459
		public static double worldSurface;

		// Token: 0x04001554 RID: 5460
		public static double worldSurfaceHigh;

		// Token: 0x04001555 RID: 5461
		public static double rockLayerLow;

		// Token: 0x04001556 RID: 5462
		public static double rockLayer;

		// Token: 0x04001557 RID: 5463
		public static double rockLayerHigh;

		// Token: 0x04001558 RID: 5464
		public static int snowTop;

		// Token: 0x04001559 RID: 5465
		public static int snowBottom;

		// Token: 0x0400155A RID: 5466
		public static int snowOriginLeft;

		// Token: 0x0400155B RID: 5467
		public static int snowOriginRight;

		// Token: 0x0400155C RID: 5468
		public static int[] snowMinX;

		// Token: 0x0400155D RID: 5469
		public static int[] snowMaxX;

		// Token: 0x0400155E RID: 5470
		public static int leftBeachEnd;

		// Token: 0x0400155F RID: 5471
		public static int rightBeachStart;

		// Token: 0x04001560 RID: 5472
		public static int beachBordersWidth;

		// Token: 0x04001561 RID: 5473
		public static int beachSandRandomCenter;

		// Token: 0x04001562 RID: 5474
		public static int beachSandRandomWidthRange;

		// Token: 0x04001563 RID: 5475
		public static int beachSandDungeonExtraWidth;

		// Token: 0x04001564 RID: 5476
		public static int beachSandJungleExtraWidth;

		// Token: 0x04001565 RID: 5477
		public static int shellStartXLeft;

		// Token: 0x04001566 RID: 5478
		public static int shellStartYLeft;

		// Token: 0x04001567 RID: 5479
		public static int shellStartXRight;

		// Token: 0x04001568 RID: 5480
		public static int shellStartYRight;

		// Token: 0x04001569 RID: 5481
		public static int oceanWaterStartRandomMin;

		// Token: 0x0400156A RID: 5482
		public static int oceanWaterStartRandomMax;

		// Token: 0x0400156B RID: 5483
		public static int oceanWaterForcedJungleLength;

		// Token: 0x0400156C RID: 5484
		public static int evilBiomeBeachAvoidance;

		// Token: 0x0400156D RID: 5485
		public static int evilBiomeAvoidanceMidFixer;

		// Token: 0x0400156E RID: 5486
		public static int lakesBeachAvoidance;

		// Token: 0x0400156F RID: 5487
		public static int smallHolesBeachAvoidance;

		// Token: 0x04001570 RID: 5488
		public static int surfaceCavesBeachAvoidance;

		// Token: 0x04001571 RID: 5489
		public static int surfaceCavesBeachAvoidance2;

		// Token: 0x04001572 RID: 5490
		public static readonly int maxOceanCaveTreasure = 2;

		// Token: 0x04001573 RID: 5491
		public static int numOceanCaveTreasure = 0;

		// Token: 0x04001574 RID: 5492
		public static Point[] oceanCaveTreasure = new Point[GenVars.maxOceanCaveTreasure];

		// Token: 0x04001575 RID: 5493
		public static bool skipDesertTileCheck = false;

		// Token: 0x04001576 RID: 5494
		public static Rectangle UndergroundDesertLocation = Rectangle.Empty;

		// Token: 0x04001577 RID: 5495
		public static Rectangle UndergroundDesertHiveLocation = Rectangle.Empty;

		// Token: 0x04001578 RID: 5496
		public static int desertHiveHigh;

		// Token: 0x04001579 RID: 5497
		public static int desertHiveLow;

		// Token: 0x0400157A RID: 5498
		public static int desertHiveLeft;

		// Token: 0x0400157B RID: 5499
		public static int desertHiveRight;

		// Token: 0x0400157C RID: 5500
		public static int numLarva;

		// Token: 0x0400157D RID: 5501
		public static int[] larvaY = new int[100];

		// Token: 0x0400157E RID: 5502
		public static int[] larvaX = new int[100];

		// Token: 0x0400157F RID: 5503
		public static int numPyr;

		// Token: 0x04001580 RID: 5504
		public static int[] PyrX;

		// Token: 0x04001581 RID: 5505
		public static int[] PyrY;

		// Token: 0x04001582 RID: 5506
		public static int extraBastStatueCount;

		// Token: 0x04001583 RID: 5507
		public static int extraBastStatueCountMax;

		// Token: 0x04001584 RID: 5508
		public static int jungleOriginX;

		// Token: 0x04001585 RID: 5509
		public static int jungleMinX;

		// Token: 0x04001586 RID: 5510
		public static int jungleMaxX;

		// Token: 0x04001587 RID: 5511
		public static int JungleX;

		// Token: 0x04001588 RID: 5512
		public static ushort jungleHut;

		// Token: 0x04001589 RID: 5513
		public static bool mudWall;

		// Token: 0x0400158A RID: 5514
		public static int JungleItemCount;

		// Token: 0x0400158B RID: 5515
		public static bool gennedLivingMahoganyWands;

		// Token: 0x0400158C RID: 5516
		public static int[] JChestX = new int[100];

		// Token: 0x0400158D RID: 5517
		public static int[] JChestY = new int[100];

		// Token: 0x0400158E RID: 5518
		public static int numJChests;

		// Token: 0x0400158F RID: 5519
		public static int tLeft;

		// Token: 0x04001590 RID: 5520
		public static int tRight;

		// Token: 0x04001591 RID: 5521
		public static int tTop;

		// Token: 0x04001592 RID: 5522
		public static int tBottom;

		// Token: 0x04001593 RID: 5523
		public static int tRooms;

		// Token: 0x04001594 RID: 5524
		public static int lAltarX;

		// Token: 0x04001595 RID: 5525
		public static int lAltarY;

		// Token: 0x04001596 RID: 5526
		public static List<DungeonGenVars> dungeonGenVars = new List<DungeonGenVars>();

		// Token: 0x04001597 RID: 5527
		private static int _currentDungeon;

		// Token: 0x04001598 RID: 5528
		public static bool DualDungeon_AllowTrapGenerationInDungeon = false;

		// Token: 0x04001599 RID: 5529
		public static readonly int dungeonBeachPadding = 50;

		// Token: 0x0400159A RID: 5530
		public static int skyLakes;

		// Token: 0x0400159B RID: 5531
		public static bool generatedShadowKey;

		// Token: 0x0400159C RID: 5532
		public static bool generatedRamRune;

		// Token: 0x0400159D RID: 5533
		public static int numIslandHouses;

		// Token: 0x0400159E RID: 5534
		public static int skyIslandHouseCount;

		// Token: 0x0400159F RID: 5535
		public static bool[] skyLake = new bool[300];

		// Token: 0x040015A0 RID: 5536
		public static int[] floatingIslandHouseX = new int[300];

		// Token: 0x040015A1 RID: 5537
		public static int[] floatingIslandHouseY = new int[300];

		// Token: 0x040015A2 RID: 5538
		public static int[] floatingIslandStyle = new int[300];

		// Token: 0x040015A3 RID: 5539
		public static int numMCaves;

		// Token: 0x040015A4 RID: 5540
		public static int[] mCaveX = new int[30];

		// Token: 0x040015A5 RID: 5541
		public static int[] mCaveY = new int[30];

		// Token: 0x040015A6 RID: 5542
		public static readonly int maxTunnels = 50;

		// Token: 0x040015A7 RID: 5543
		public static int numTunnels;

		// Token: 0x040015A8 RID: 5544
		public static int[] tunnelX = new int[GenVars.maxTunnels];

		// Token: 0x040015A9 RID: 5545
		public static readonly int maxOrePatch = 50;

		// Token: 0x040015AA RID: 5546
		public static int numOrePatch;

		// Token: 0x040015AB RID: 5547
		public static int[] orePatchX = new int[GenVars.maxOrePatch];

		// Token: 0x040015AC RID: 5548
		public static readonly int maxMushroomBiomes = 50;

		// Token: 0x040015AD RID: 5549
		public static int numMushroomBiomes = 0;

		// Token: 0x040015AE RID: 5550
		public static Point[] mushroomBiomesPosition = new Point[GenVars.maxMushroomBiomes];

		// Token: 0x040015AF RID: 5551
		public static int logX;

		// Token: 0x040015B0 RID: 5552
		public static int logY;

		// Token: 0x040015B1 RID: 5553
		public static readonly int maxLakes = 50;

		// Token: 0x040015B2 RID: 5554
		public static int numLakes = 0;

		// Token: 0x040015B3 RID: 5555
		public static int[] LakeX = new int[GenVars.maxLakes];

		// Token: 0x040015B4 RID: 5556
		public static readonly int maxOasis = 20;

		// Token: 0x040015B5 RID: 5557
		public static int numOasis = 0;

		// Token: 0x040015B6 RID: 5558
		public static Point[] oasisPosition = new Point[GenVars.maxOasis];

		// Token: 0x040015B7 RID: 5559
		public static int[] oasisWidth = new int[GenVars.maxOasis];

		// Token: 0x040015B8 RID: 5560
		public static readonly int oasisHeight = 20;

		// Token: 0x040015B9 RID: 5561
		public static int hellChest;

		// Token: 0x040015BA RID: 5562
		public static int[] hellChestItem;

		// Token: 0x040015BB RID: 5563
		public static Point16[] statueList;

		// Token: 0x040015BC RID: 5564
		public static List<int> StatuesWithTraps = new List<int>(new int[]
		{
			4,
			7,
			10,
			18
		});

		// Token: 0x040015BD RID: 5565
		public static bool crimsonLeft = true;

		// Token: 0x040015BE RID: 5566
		public static Vector2D shimmerPosition;

		// Token: 0x040015BF RID: 5567
		public static bool notTheBeesAndForTheWorthyNoCelebration;

		// Token: 0x040015C0 RID: 5568
		public static bool noTrapsAndForTheWorthyNoCelebration;

		// Token: 0x040015C1 RID: 5569
		public static bool flipInfections;
	}
}
