using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.WorldBuilding;

namespace Terraria
{
	// Token: 0x0200002F RID: 47
	public class SceneMetrics
	{
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00010616 File Offset: 0x0000E816
		// (set) Token: 0x06000137 RID: 311 RVA: 0x0001061E File Offset: 0x0000E81E
		public uint LastScanTime { get; private set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00010627 File Offset: 0x0000E827
		// (set) Token: 0x06000139 RID: 313 RVA: 0x0001062F File Offset: 0x0000E82F
		public Vector2 Center { get; private set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00010638 File Offset: 0x0000E838
		// (set) Token: 0x0600013B RID: 315 RVA: 0x00010640 File Offset: 0x0000E840
		public Point TileCenter { get; private set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00010649 File Offset: 0x0000E849
		// (set) Token: 0x0600013D RID: 317 RVA: 0x00010651 File Offset: 0x0000E851
		public Point BestOrePosition { get; private set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600013E RID: 318 RVA: 0x0001065A File Offset: 0x0000E85A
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

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600013F RID: 319 RVA: 0x0001066E File Offset: 0x0000E86E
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

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00010682 File Offset: 0x0000E882
		// (set) Token: 0x06000141 RID: 321 RVA: 0x0001068A File Offset: 0x0000E88A
		public int ShimmerTileCount { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00010693 File Offset: 0x0000E893
		// (set) Token: 0x06000143 RID: 323 RVA: 0x0001069B File Offset: 0x0000E89B
		public int EvilTileCount { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000144 RID: 324 RVA: 0x000106A4 File Offset: 0x0000E8A4
		// (set) Token: 0x06000145 RID: 325 RVA: 0x000106AC File Offset: 0x0000E8AC
		public int HolyTileCount { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000146 RID: 326 RVA: 0x000106B5 File Offset: 0x0000E8B5
		// (set) Token: 0x06000147 RID: 327 RVA: 0x000106BD File Offset: 0x0000E8BD
		public int HoneyBlockCount { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000148 RID: 328 RVA: 0x000106C6 File Offset: 0x0000E8C6
		// (set) Token: 0x06000149 RID: 329 RVA: 0x000106CE File Offset: 0x0000E8CE
		public int ActiveMusicBox { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600014A RID: 330 RVA: 0x000106D7 File Offset: 0x0000E8D7
		// (set) Token: 0x0600014B RID: 331 RVA: 0x000106DF File Offset: 0x0000E8DF
		public bool MusicBoxSilence { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600014C RID: 332 RVA: 0x000106E8 File Offset: 0x0000E8E8
		// (set) Token: 0x0600014D RID: 333 RVA: 0x000106F0 File Offset: 0x0000E8F0
		public int SandTileCount { get; private set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600014E RID: 334 RVA: 0x000106F9 File Offset: 0x0000E8F9
		// (set) Token: 0x0600014F RID: 335 RVA: 0x00010701 File Offset: 0x0000E901
		public int MushroomTileCount { get; private set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000150 RID: 336 RVA: 0x0001070A File Offset: 0x0000E90A
		// (set) Token: 0x06000151 RID: 337 RVA: 0x00010712 File Offset: 0x0000E912
		public int SnowTileCount { get; private set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000152 RID: 338 RVA: 0x0001071B File Offset: 0x0000E91B
		// (set) Token: 0x06000153 RID: 339 RVA: 0x00010723 File Offset: 0x0000E923
		public int WaterCandleCount { get; private set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000154 RID: 340 RVA: 0x0001072C File Offset: 0x0000E92C
		// (set) Token: 0x06000155 RID: 341 RVA: 0x00010734 File Offset: 0x0000E934
		public int PeaceCandleCount { get; private set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000156 RID: 342 RVA: 0x0001073D File Offset: 0x0000E93D
		// (set) Token: 0x06000157 RID: 343 RVA: 0x00010745 File Offset: 0x0000E945
		public int ShadowCandleCount { get; private set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000158 RID: 344 RVA: 0x0001074E File Offset: 0x0000E94E
		// (set) Token: 0x06000159 RID: 345 RVA: 0x00010756 File Offset: 0x0000E956
		public int PartyMonolithCount { get; private set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600015A RID: 346 RVA: 0x0001075F File Offset: 0x0000E95F
		// (set) Token: 0x0600015B RID: 347 RVA: 0x00010767 File Offset: 0x0000E967
		public int MeteorTileCount { get; private set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600015C RID: 348 RVA: 0x00010770 File Offset: 0x0000E970
		// (set) Token: 0x0600015D RID: 349 RVA: 0x00010778 File Offset: 0x0000E978
		public int BloodTileCount { get; private set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00010781 File Offset: 0x0000E981
		// (set) Token: 0x0600015F RID: 351 RVA: 0x00010789 File Offset: 0x0000E989
		public int JungleTileCount { get; private set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00010792 File Offset: 0x0000E992
		// (set) Token: 0x06000161 RID: 353 RVA: 0x0001079A File Offset: 0x0000E99A
		public int DungeonTileCount { get; private set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000162 RID: 354 RVA: 0x000107A3 File Offset: 0x0000E9A3
		// (set) Token: 0x06000163 RID: 355 RVA: 0x000107AB File Offset: 0x0000E9AB
		public bool HasSunflower { get; private set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000164 RID: 356 RVA: 0x000107B4 File Offset: 0x0000E9B4
		// (set) Token: 0x06000165 RID: 357 RVA: 0x000107BC File Offset: 0x0000E9BC
		public bool HasGardenGnome { get; private set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000166 RID: 358 RVA: 0x000107C5 File Offset: 0x0000E9C5
		// (set) Token: 0x06000167 RID: 359 RVA: 0x000107CD File Offset: 0x0000E9CD
		public bool HasClock { get; private set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000168 RID: 360 RVA: 0x000107D6 File Offset: 0x0000E9D6
		// (set) Token: 0x06000169 RID: 361 RVA: 0x000107DE File Offset: 0x0000E9DE
		public bool HasCampfire { get; private set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600016A RID: 362 RVA: 0x000107E7 File Offset: 0x0000E9E7
		// (set) Token: 0x0600016B RID: 363 RVA: 0x000107EF File Offset: 0x0000E9EF
		public bool HasStarInBottle { get; private set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600016C RID: 364 RVA: 0x000107F8 File Offset: 0x0000E9F8
		// (set) Token: 0x0600016D RID: 365 RVA: 0x00010800 File Offset: 0x0000EA00
		public bool HasHeartLantern { get; private set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00010809 File Offset: 0x0000EA09
		// (set) Token: 0x0600016F RID: 367 RVA: 0x00010811 File Offset: 0x0000EA11
		public int ActiveFountainColor { get; private set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000170 RID: 368 RVA: 0x0001081A File Offset: 0x0000EA1A
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00010822 File Offset: 0x0000EA22
		public int ActiveMonolithType { get; private set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000172 RID: 370 RVA: 0x0001082B File Offset: 0x0000EA2B
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00010833 File Offset: 0x0000EA33
		public bool BloodMoonMonolith { get; private set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000174 RID: 372 RVA: 0x0001083C File Offset: 0x0000EA3C
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00010844 File Offset: 0x0000EA44
		public bool MoonLordMonolith { get; private set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000176 RID: 374 RVA: 0x0001084D File Offset: 0x0000EA4D
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00010855 File Offset: 0x0000EA55
		public bool EchoMonolith { get; private set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000178 RID: 376 RVA: 0x0001085E File Offset: 0x0000EA5E
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00010866 File Offset: 0x0000EA66
		public int ShimmerMonolithState { get; private set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600017A RID: 378 RVA: 0x0001086F File Offset: 0x0000EA6F
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00010877 File Offset: 0x0000EA77
		public bool CRTMonolith { get; private set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00010880 File Offset: 0x0000EA80
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00010888 File Offset: 0x0000EA88
		public bool RetroMonolith { get; private set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00010891 File Offset: 0x0000EA91
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00010899 File Offset: 0x0000EA99
		public bool NoirMonolith { get; private set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000180 RID: 384 RVA: 0x000108A2 File Offset: 0x0000EAA2
		// (set) Token: 0x06000181 RID: 385 RVA: 0x000108AA File Offset: 0x0000EAAA
		public bool RadioThingMonolith { get; private set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000182 RID: 386 RVA: 0x000108B3 File Offset: 0x0000EAB3
		// (set) Token: 0x06000183 RID: 387 RVA: 0x000108BB File Offset: 0x0000EABB
		public bool HasCatBast { get; private set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000184 RID: 388 RVA: 0x000108C4 File Offset: 0x0000EAC4
		// (set) Token: 0x06000185 RID: 389 RVA: 0x000108CC File Offset: 0x0000EACC
		public int GraveyardTileCount { get; private set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000186 RID: 390 RVA: 0x000108D5 File Offset: 0x0000EAD5
		// (set) Token: 0x06000187 RID: 391 RVA: 0x000108DD File Offset: 0x0000EADD
		public int DesertSandTileCount { get; private set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000188 RID: 392 RVA: 0x000108E6 File Offset: 0x0000EAE6
		// (set) Token: 0x06000189 RID: 393 RVA: 0x000108EE File Offset: 0x0000EAEE
		public int OceanSandTileCount { get; private set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600018A RID: 394 RVA: 0x000108F7 File Offset: 0x0000EAF7
		public bool EnoughTilesForShimmer
		{
			get
			{
				return this.ShimmerTileCount >= SceneMetrics.ShimmerTileThreshold;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00010909 File Offset: 0x0000EB09
		public bool EnoughTilesForJungle
		{
			get
			{
				return this.JungleTileCount >= SceneMetrics.JungleTileThreshold;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600018C RID: 396 RVA: 0x0001091B File Offset: 0x0000EB1B
		public bool EnoughTilesForHallow
		{
			get
			{
				return this.HolyTileCount >= SceneMetrics.HallowTileThreshold;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600018D RID: 397 RVA: 0x0001092D File Offset: 0x0000EB2D
		public bool EnoughTilesForSnow
		{
			get
			{
				return this.SnowTileCount >= SceneMetrics.SnowTileThreshold;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600018E RID: 398 RVA: 0x0001093F File Offset: 0x0000EB3F
		public bool EnoughTilesForGlowingMushroom
		{
			get
			{
				return this.MushroomTileCount >= SceneMetrics.MushroomTileThreshold;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00010951 File Offset: 0x0000EB51
		public bool EnoughTilesForDesert
		{
			get
			{
				return this.DesertSandTileCount >= SceneMetrics.DesertTileThreshold;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00010963 File Offset: 0x0000EB63
		public bool EnoughTilesForCorruption
		{
			get
			{
				return this.EvilTileCount >= SceneMetrics.CorruptionTileThreshold;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00010975 File Offset: 0x0000EB75
		public bool EnoughTilesForCrimson
		{
			get
			{
				return this.BloodTileCount >= SceneMetrics.CrimsonTileThreshold;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00010987 File Offset: 0x0000EB87
		public bool EnoughTilesForMeteor
		{
			get
			{
				return this.MeteorTileCount >= SceneMetrics.MeteorTileThreshold;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00010999 File Offset: 0x0000EB99
		public bool EnoughTilesForDungeon
		{
			get
			{
				return this.DungeonTileCount >= SceneMetrics.DungeonTileThreshold;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000194 RID: 404 RVA: 0x000109AB File Offset: 0x0000EBAB
		public bool EnoughTilesForGraveyard
		{
			get
			{
				return this.GraveyardTileCount >= SceneMetrics.GraveyardTileThreshold;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000195 RID: 405 RVA: 0x000109BD File Offset: 0x0000EBBD
		// (set) Token: 0x06000196 RID: 406 RVA: 0x000109C5 File Offset: 0x0000EBC5
		public bool BehindBackwall { get; private set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000197 RID: 407 RVA: 0x000109CE File Offset: 0x0000EBCE
		public bool CloseEnoughToSolarTower
		{
			get
			{
				return this.WithinRangeOfNPC(517, (double)SceneMetrics.NPCEventZoneRadius);
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000198 RID: 408 RVA: 0x000109E1 File Offset: 0x0000EBE1
		public bool CloseEnoughToVortexTower
		{
			get
			{
				return this.WithinRangeOfNPC(422, (double)SceneMetrics.NPCEventZoneRadius);
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000199 RID: 409 RVA: 0x000109F4 File Offset: 0x0000EBF4
		public bool CloseEnoughToNebulaTower
		{
			get
			{
				return this.WithinRangeOfNPC(507, (double)SceneMetrics.NPCEventZoneRadius);
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00010A07 File Offset: 0x0000EC07
		public bool CloseEnoughToStardustTower
		{
			get
			{
				return this.WithinRangeOfNPC(493, (double)SceneMetrics.NPCEventZoneRadius);
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00010A1A File Offset: 0x0000EC1A
		public bool CloseEnoughToDD2LanePortal
		{
			get
			{
				return this.WithinRangeOfNPC(549, (double)SceneMetrics.NPCEventZoneRadius);
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00010A30 File Offset: 0x0000EC30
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

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00010A78 File Offset: 0x0000EC78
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

		// Token: 0x0600019E RID: 414 RVA: 0x00010AC6 File Offset: 0x0000ECC6
		public bool AnyNPCs(int type)
		{
			return this.ClosestNPCPosition[type] != Vector2.Zero;
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00010ADE File Offset: 0x0000ECDE
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00010AE6 File Offset: 0x0000ECE6
		public int TownNPCCount { get; private set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00010AEF File Offset: 0x0000ECEF
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x00010AF7 File Offset: 0x0000ECF7
		public Player PerspectivePlayer { get; private set; }

		// Token: 0x060001A3 RID: 419 RVA: 0x00010B00 File Offset: 0x0000ED00
		public SceneMetrics()
		{
			this.Reset();
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00010B5C File Offset: 0x0000ED5C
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

		// Token: 0x060001A5 RID: 421 RVA: 0x00010C24 File Offset: 0x0000EE24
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

		// Token: 0x060001A6 RID: 422 RVA: 0x00010F38 File Offset: 0x0000F138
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

		// Token: 0x060001A7 RID: 423 RVA: 0x00011230 File Offset: 0x0000F430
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

		// Token: 0x060001A8 RID: 424 RVA: 0x00011858 File Offset: 0x0000FA58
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

		// Token: 0x060001A9 RID: 425 RVA: 0x00011D70 File Offset: 0x0000FF70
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

		// Token: 0x060001AA RID: 426 RVA: 0x00011E3C File Offset: 0x0001003C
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

		// Token: 0x060001AB RID: 427 RVA: 0x00011EE3 File Offset: 0x000100E3
		public int GetTileCount(ushort tileId)
		{
			return this._tileCounts[(int)tileId];
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00011EF0 File Offset: 0x000100F0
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

		// Token: 0x060001AD RID: 429 RVA: 0x00012180 File Offset: 0x00010380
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

		// Token: 0x060001AE RID: 430 RVA: 0x00012238 File Offset: 0x00010438
		public static bool IsValidForOreFinder(Tile t)
		{
			if (t.type == 227)
			{
				return t.frameX >= 272 && t.frameX <= 374;
			}
			return t.type != 129 || t.frameX >= 324;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00012294 File Offset: 0x00010494
		public bool WithinRangeOfNPC(int type, double range)
		{
			Vector2 vector = this.ClosestNPCPosition[type];
			return vector != Vector2.Zero && (double)Vector2.DistanceSquared(this.Center, vector) <= range * range;
		}

		// Token: 0x04000103 RID: 259
		private static readonly Point AssumedConstantScreenSize = new Point(1920, 1200);

		// Token: 0x04000104 RID: 260
		private static readonly int ZoneScanPadding = 25;

		// Token: 0x04000105 RID: 261
		public static readonly Point ZoneScanSize = new Point(SceneMetrics.AssumedConstantScreenSize.X / 16 + SceneMetrics.ZoneScanPadding * 2 - 1, SceneMetrics.AssumedConstantScreenSize.Y / 16 + SceneMetrics.ZoneScanPadding * 2 - 1);

		// Token: 0x04000106 RID: 262
		public static readonly Vector2 TownNPCRectSize = SceneMetrics.AssumedConstantScreenSize.ToVector2() * 2f;

		// Token: 0x0400010A RID: 266
		private int _bestOreDistSq;

		// Token: 0x0400010C RID: 268
		public int BestOreType;

		// Token: 0x0400010D RID: 269
		public static int ShimmerTileThreshold = 300;

		// Token: 0x0400010E RID: 270
		public static int CorruptionTileThreshold = 300;

		// Token: 0x0400010F RID: 271
		public static int CorruptionTileMax = 1000;

		// Token: 0x04000110 RID: 272
		public static int CrimsonTileThreshold = 300;

		// Token: 0x04000111 RID: 273
		public static int CrimsonTileMax = 1000;

		// Token: 0x04000112 RID: 274
		public static int HallowTileThreshold = 125;

		// Token: 0x04000113 RID: 275
		public static int HallowTileMax = 600;

		// Token: 0x04000114 RID: 276
		public static int JungleTileThreshold = 140;

		// Token: 0x04000115 RID: 277
		public static int JungleTileMax = 700;

		// Token: 0x04000116 RID: 278
		public static int SnowTileNormalThreshold = 1500;

		// Token: 0x04000117 RID: 279
		public static int SnowTileSkyblockThreshold = 300;

		// Token: 0x04000118 RID: 280
		public static int SnowTileMax = 6000;

		// Token: 0x04000119 RID: 281
		public static int DesertTileNormalThreshold = 1500;

		// Token: 0x0400011A RID: 282
		public static int DesertTileSkyblockThreshold = 300;

		// Token: 0x0400011B RID: 283
		public static int MushroomTileThreshold = 100;

		// Token: 0x0400011C RID: 284
		public static int MushroomTileMax = 160;

		// Token: 0x0400011D RID: 285
		public static int MeteorTileThreshold = 75;

		// Token: 0x0400011E RID: 286
		public static int DungeonTileThreshold = 250;

		// Token: 0x0400011F RID: 287
		public static int GraveyardTileMax = 36;

		// Token: 0x04000120 RID: 288
		public static int GraveyardTileMin = 16;

		// Token: 0x04000121 RID: 289
		public static int GraveyardTileThreshold = 28;

		// Token: 0x04000148 RID: 328
		public bool BelowSurface;

		// Token: 0x04000149 RID: 329
		public bool ZoneSkyHeight;

		// Token: 0x0400014A RID: 330
		public bool ZoneOverworldHeight;

		// Token: 0x0400014B RID: 331
		public bool ZoneDirtLayerHeight;

		// Token: 0x0400014C RID: 332
		public bool ZoneRockLayerHeight;

		// Token: 0x0400014D RID: 333
		public bool ZoneUnderworldHeight;

		// Token: 0x0400014E RID: 334
		public bool ZoneCorrupt;

		// Token: 0x0400014F RID: 335
		public bool ZoneCrimson;

		// Token: 0x04000150 RID: 336
		public bool ZoneHallow;

		// Token: 0x04000151 RID: 337
		public bool ZoneJungle;

		// Token: 0x04000152 RID: 338
		public bool ZoneSnow;

		// Token: 0x04000153 RID: 339
		public bool ZoneDesert;

		// Token: 0x04000154 RID: 340
		public bool ZoneGlowshroom;

		// Token: 0x04000155 RID: 341
		public bool ZoneMeteor;

		// Token: 0x04000156 RID: 342
		public bool ZoneGraveyard;

		// Token: 0x04000157 RID: 343
		public bool ZoneDungeon;

		// Token: 0x04000158 RID: 344
		public bool ZoneLihzhardTemple;

		// Token: 0x04000159 RID: 345
		public bool ZoneGranite;

		// Token: 0x0400015A RID: 346
		public bool ZoneMarble;

		// Token: 0x0400015B RID: 347
		public bool ZoneHive;

		// Token: 0x0400015C RID: 348
		public bool ZoneGemCave;

		// Token: 0x0400015D RID: 349
		public bool ZoneBeach;

		// Token: 0x0400015E RID: 350
		public bool ZoneUndergroundDesert;

		// Token: 0x0400015F RID: 351
		public bool ZoneRain;

		// Token: 0x04000160 RID: 352
		public bool ZoneSandstorm;

		// Token: 0x04000161 RID: 353
		public bool SurfaceAtmospherics;

		// Token: 0x04000162 RID: 354
		public bool UndergroundForShimmering;

		// Token: 0x04000163 RID: 355
		public bool ZoneShimmer;

		// Token: 0x04000164 RID: 356
		public bool ZoneWaterCandle;

		// Token: 0x04000165 RID: 357
		public bool ZonePeaceCandle;

		// Token: 0x04000166 RID: 358
		public bool ZoneShadowCandle;

		// Token: 0x04000167 RID: 359
		public bool InTorchGodMinigame;

		// Token: 0x04000168 RID: 360
		public static int NPCEventZoneRadius = 4000;

		// Token: 0x04000169 RID: 361
		public bool CanPlayCreditsRoll;

		// Token: 0x0400016A RID: 362
		public bool[] NPCBannerBuff = new bool[BannerSystem.MaxBannerTypes];

		// Token: 0x0400016B RID: 363
		public bool hasBanner;

		// Token: 0x0400016C RID: 364
		public Vector2[] ClosestNPCPosition = new Vector2[(int)NPCID.Count];

		// Token: 0x0400016F RID: 367
		private static Player _dummyPlayer = new Player();

		// Token: 0x04000170 RID: 368
		private readonly int[] _tileCounts = new int[(int)TileID.Count];

		// Token: 0x04000171 RID: 369
		private readonly int[] _liquidCounts = new int[(int)LiquidID.Count];
	}
}
