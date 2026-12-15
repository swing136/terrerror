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
	// Token: 0x020001D2 RID: 466
	public static class GenVars
	{
		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06001D98 RID: 7576 RVA: 0x00528A7E File Offset: 0x00526C7E
		// (set) Token: 0x06001D97 RID: 7575 RVA: 0x00528A6A File Offset: 0x00526C6A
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

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06001D99 RID: 7577 RVA: 0x00528A85 File Offset: 0x00526C85
		public static DungeonGenVars CurrentDungeonGenVars
		{
			get
			{
				return GenVars.dungeonGenVars[GenVars.CurrentDungeon];
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06001D9A RID: 7578 RVA: 0x00528A96 File Offset: 0x00526C96
		// (set) Token: 0x06001D9B RID: 7579 RVA: 0x00528A9D File Offset: 0x00526C9D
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

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06001D9C RID: 7580 RVA: 0x00528AA5 File Offset: 0x00526CA5
		// (set) Token: 0x06001D9D RID: 7581 RVA: 0x00528AAC File Offset: 0x00526CAC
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

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06001D9E RID: 7582 RVA: 0x00528AB4 File Offset: 0x00526CB4
		// (set) Token: 0x06001D9F RID: 7583 RVA: 0x00528ABB File Offset: 0x00526CBB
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

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06001DA0 RID: 7584 RVA: 0x00528AC3 File Offset: 0x00526CC3
		// (set) Token: 0x06001DA1 RID: 7585 RVA: 0x00528ACA File Offset: 0x00526CCA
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

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06001DA2 RID: 7586 RVA: 0x00528AD2 File Offset: 0x00526CD2
		// (set) Token: 0x06001DA3 RID: 7587 RVA: 0x00528AD9 File Offset: 0x00526CD9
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

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06001DA4 RID: 7588 RVA: 0x00528AE1 File Offset: 0x00526CE1
		// (set) Token: 0x06001DA5 RID: 7589 RVA: 0x00528AE8 File Offset: 0x00526CE8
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

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06001DA6 RID: 7590 RVA: 0x00528AF0 File Offset: 0x00526CF0
		// (set) Token: 0x06001DA7 RID: 7591 RVA: 0x00528AF7 File Offset: 0x00526CF7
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

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06001DA8 RID: 7592 RVA: 0x00528AFF File Offset: 0x00526CFF
		// (set) Token: 0x06001DA9 RID: 7593 RVA: 0x00528B06 File Offset: 0x00526D06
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

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06001DAA RID: 7594 RVA: 0x00528B0E File Offset: 0x00526D0E
		// (set) Token: 0x06001DAB RID: 7595 RVA: 0x00528B15 File Offset: 0x00526D15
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

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06001DAC RID: 7596 RVA: 0x00528B1D File Offset: 0x00526D1D
		// (set) Token: 0x06001DAD RID: 7597 RVA: 0x00528B24 File Offset: 0x00526D24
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

		// Token: 0x04001805 RID: 6149
		[JsonIgnore]
		public static WorldGenConfiguration configuration;

		// Token: 0x04001806 RID: 6150
		public static StructureMap structures;

		// Token: 0x04001807 RID: 6151
		public static int copper;

		// Token: 0x04001808 RID: 6152
		public static int iron;

		// Token: 0x04001809 RID: 6153
		public static int silver;

		// Token: 0x0400180A RID: 6154
		public static int gold;

		// Token: 0x0400180B RID: 6155
		public static int copperBar = 20;

		// Token: 0x0400180C RID: 6156
		public static int ironBar = 22;

		// Token: 0x0400180D RID: 6157
		public static int silverBar = 21;

		// Token: 0x0400180E RID: 6158
		public static int goldBar = 19;

		// Token: 0x0400180F RID: 6159
		public static bool worldSpawnHasBeenRandomized = false;

		// Token: 0x04001810 RID: 6160
		public static List<LandmassData> landmassData = new List<LandmassData>();

		// Token: 0x04001811 RID: 6161
		public static int remixSurfaceLayerLow;

		// Token: 0x04001812 RID: 6162
		public static int remixSurfaceLayerHigh;

		// Token: 0x04001813 RID: 6163
		public static int remixMushroomLayerLow;

		// Token: 0x04001814 RID: 6164
		public static int remixMushroomLayerHigh;

		// Token: 0x04001815 RID: 6165
		public static int lowestCloud = -1;

		// Token: 0x04001816 RID: 6166
		public static int boulderPetsPlaced = 0;

		// Token: 0x04001817 RID: 6167
		public static ushort crimStoneWall = 83;

		// Token: 0x04001818 RID: 6168
		public static ushort crimStone = 203;

		// Token: 0x04001819 RID: 6169
		public static ushort ebonStoneWall = 3;

		// Token: 0x0400181A RID: 6170
		public static ushort ebonStone = 25;

		// Token: 0x0400181B RID: 6171
		public static ushort mossTile = 179;

		// Token: 0x0400181C RID: 6172
		public static ushort mossWall = 54;

		// Token: 0x0400181D RID: 6173
		public static int lavaLine;

		// Token: 0x0400181E RID: 6174
		public static int waterLine;

		// Token: 0x0400181F RID: 6175
		public static double worldSurfaceLow;

		// Token: 0x04001820 RID: 6176
		public static double worldSurface;

		// Token: 0x04001821 RID: 6177
		public static double worldSurfaceHigh;

		// Token: 0x04001822 RID: 6178
		public static double rockLayerLow;

		// Token: 0x04001823 RID: 6179
		public static double rockLayer;

		// Token: 0x04001824 RID: 6180
		public static double rockLayerHigh;

		// Token: 0x04001825 RID: 6181
		public static int snowTop;

		// Token: 0x04001826 RID: 6182
		public static int snowBottom;

		// Token: 0x04001827 RID: 6183
		public static int snowOriginLeft;

		// Token: 0x04001828 RID: 6184
		public static int snowOriginRight;

		// Token: 0x04001829 RID: 6185
		public static int[] snowMinX;

		// Token: 0x0400182A RID: 6186
		public static int[] snowMaxX;

		// Token: 0x0400182B RID: 6187
		public static int leftBeachEnd;

		// Token: 0x0400182C RID: 6188
		public static int rightBeachStart;

		// Token: 0x0400182D RID: 6189
		public static int beachBordersWidth;

		// Token: 0x0400182E RID: 6190
		public static int beachSandRandomCenter;

		// Token: 0x0400182F RID: 6191
		public static int beachSandRandomWidthRange;

		// Token: 0x04001830 RID: 6192
		public static int beachSandDungeonExtraWidth;

		// Token: 0x04001831 RID: 6193
		public static int beachSandJungleExtraWidth;

		// Token: 0x04001832 RID: 6194
		public static int shellStartXLeft;

		// Token: 0x04001833 RID: 6195
		public static int shellStartYLeft;

		// Token: 0x04001834 RID: 6196
		public static int shellStartXRight;

		// Token: 0x04001835 RID: 6197
		public static int shellStartYRight;

		// Token: 0x04001836 RID: 6198
		public static int oceanWaterStartRandomMin;

		// Token: 0x04001837 RID: 6199
		public static int oceanWaterStartRandomMax;

		// Token: 0x04001838 RID: 6200
		public static int oceanWaterForcedJungleLength;

		// Token: 0x04001839 RID: 6201
		public static int evilBiomeBeachAvoidance;

		// Token: 0x0400183A RID: 6202
		public static int evilBiomeAvoidanceMidFixer;

		// Token: 0x0400183B RID: 6203
		public static int lakesBeachAvoidance;

		// Token: 0x0400183C RID: 6204
		public static int smallHolesBeachAvoidance;

		// Token: 0x0400183D RID: 6205
		public static int surfaceCavesBeachAvoidance;

		// Token: 0x0400183E RID: 6206
		public static int surfaceCavesBeachAvoidance2;

		// Token: 0x0400183F RID: 6207
		public static readonly int maxOceanCaveTreasure = 2;

		// Token: 0x04001840 RID: 6208
		public static int numOceanCaveTreasure = 0;

		// Token: 0x04001841 RID: 6209
		public static Point[] oceanCaveTreasure = new Point[GenVars.maxOceanCaveTreasure];

		// Token: 0x04001842 RID: 6210
		public static bool skipDesertTileCheck = false;

		// Token: 0x04001843 RID: 6211
		public static Rectangle UndergroundDesertLocation = Rectangle.Empty;

		// Token: 0x04001844 RID: 6212
		public static Rectangle UndergroundDesertHiveLocation = Rectangle.Empty;

		// Token: 0x04001845 RID: 6213
		public static int desertHiveHigh;

		// Token: 0x04001846 RID: 6214
		public static int desertHiveLow;

		// Token: 0x04001847 RID: 6215
		public static int desertHiveLeft;

		// Token: 0x04001848 RID: 6216
		public static int desertHiveRight;

		// Token: 0x04001849 RID: 6217
		public static int numLarva;

		// Token: 0x0400184A RID: 6218
		public static int[] larvaY = new int[100];

		// Token: 0x0400184B RID: 6219
		public static int[] larvaX = new int[100];

		// Token: 0x0400184C RID: 6220
		public static int numPyr;

		// Token: 0x0400184D RID: 6221
		public static int[] PyrX;

		// Token: 0x0400184E RID: 6222
		public static int[] PyrY;

		// Token: 0x0400184F RID: 6223
		public static int extraBastStatueCount;

		// Token: 0x04001850 RID: 6224
		public static int extraBastStatueCountMax;

		// Token: 0x04001851 RID: 6225
		public static int jungleOriginX;

		// Token: 0x04001852 RID: 6226
		public static int jungleMinX;

		// Token: 0x04001853 RID: 6227
		public static int jungleMaxX;

		// Token: 0x04001854 RID: 6228
		public static int JungleX;

		// Token: 0x04001855 RID: 6229
		public static ushort jungleHut;

		// Token: 0x04001856 RID: 6230
		public static bool mudWall;

		// Token: 0x04001857 RID: 6231
		public static int JungleItemCount;

		// Token: 0x04001858 RID: 6232
		public static bool gennedLivingMahoganyWands;

		// Token: 0x04001859 RID: 6233
		public static int[] JChestX = new int[100];

		// Token: 0x0400185A RID: 6234
		public static int[] JChestY = new int[100];

		// Token: 0x0400185B RID: 6235
		public static int numJChests;

		// Token: 0x0400185C RID: 6236
		public static int tLeft;

		// Token: 0x0400185D RID: 6237
		public static int tRight;

		// Token: 0x0400185E RID: 6238
		public static int tTop;

		// Token: 0x0400185F RID: 6239
		public static int tBottom;

		// Token: 0x04001860 RID: 6240
		public static int tRooms;

		// Token: 0x04001861 RID: 6241
		public static int lAltarX;

		// Token: 0x04001862 RID: 6242
		public static int lAltarY;

		// Token: 0x04001863 RID: 6243
		public static List<DungeonGenVars> dungeonGenVars = new List<DungeonGenVars>();

		// Token: 0x04001864 RID: 6244
		private static int _currentDungeon;

		// Token: 0x04001865 RID: 6245
		public static bool DualDungeon_AllowTrapGenerationInDungeon = false;

		// Token: 0x04001866 RID: 6246
		public static readonly int dungeonBeachPadding = 50;

		// Token: 0x04001867 RID: 6247
		public static int skyLakes;

		// Token: 0x04001868 RID: 6248
		public static bool generatedShadowKey;

		// Token: 0x04001869 RID: 6249
		public static bool generatedRamRune;

		// Token: 0x0400186A RID: 6250
		public static int numIslandHouses;

		// Token: 0x0400186B RID: 6251
		public static int skyIslandHouseCount;

		// Token: 0x0400186C RID: 6252
		public static bool[] skyLake = new bool[300];

		// Token: 0x0400186D RID: 6253
		public static int[] floatingIslandHouseX = new int[300];

		// Token: 0x0400186E RID: 6254
		public static int[] floatingIslandHouseY = new int[300];

		// Token: 0x0400186F RID: 6255
		public static int[] floatingIslandStyle = new int[300];

		// Token: 0x04001870 RID: 6256
		public static int numMCaves;

		// Token: 0x04001871 RID: 6257
		public static int[] mCaveX = new int[30];

		// Token: 0x04001872 RID: 6258
		public static int[] mCaveY = new int[30];

		// Token: 0x04001873 RID: 6259
		public static readonly int maxTunnels = 50;

		// Token: 0x04001874 RID: 6260
		public static int numTunnels;

		// Token: 0x04001875 RID: 6261
		public static int[] tunnelX = new int[GenVars.maxTunnels];

		// Token: 0x04001876 RID: 6262
		public static readonly int maxOrePatch = 50;

		// Token: 0x04001877 RID: 6263
		public static int numOrePatch;

		// Token: 0x04001878 RID: 6264
		public static int[] orePatchX = new int[GenVars.maxOrePatch];

		// Token: 0x04001879 RID: 6265
		public static readonly int maxMushroomBiomes = 50;

		// Token: 0x0400187A RID: 6266
		public static int numMushroomBiomes = 0;

		// Token: 0x0400187B RID: 6267
		public static Point[] mushroomBiomesPosition = new Point[GenVars.maxMushroomBiomes];

		// Token: 0x0400187C RID: 6268
		public static int logX;

		// Token: 0x0400187D RID: 6269
		public static int logY;

		// Token: 0x0400187E RID: 6270
		public static readonly int maxLakes = 50;

		// Token: 0x0400187F RID: 6271
		public static int numLakes = 0;

		// Token: 0x04001880 RID: 6272
		public static int[] LakeX = new int[GenVars.maxLakes];

		// Token: 0x04001881 RID: 6273
		public static readonly int maxOasis = 20;

		// Token: 0x04001882 RID: 6274
		public static int numOasis = 0;

		// Token: 0x04001883 RID: 6275
		public static Point[] oasisPosition = new Point[GenVars.maxOasis];

		// Token: 0x04001884 RID: 6276
		public static int[] oasisWidth = new int[GenVars.maxOasis];

		// Token: 0x04001885 RID: 6277
		public static readonly int oasisHeight = 20;

		// Token: 0x04001886 RID: 6278
		public static int hellChest;

		// Token: 0x04001887 RID: 6279
		public static int[] hellChestItem;

		// Token: 0x04001888 RID: 6280
		public static Point16[] statueList;

		// Token: 0x04001889 RID: 6281
		public static List<int> StatuesWithTraps = new List<int>(new int[]
		{
			4,
			7,
			10,
			18
		});

		// Token: 0x0400188A RID: 6282
		public static bool crimsonLeft = true;

		// Token: 0x0400188B RID: 6283
		public static Vector2D shimmerPosition;

		// Token: 0x0400188C RID: 6284
		public static bool notTheBeesAndForTheWorthyNoCelebration;

		// Token: 0x0400188D RID: 6285
		public static bool noTrapsAndForTheWorthyNoCelebration;

		// Token: 0x0400188E RID: 6286
		public static bool flipInfections;
	}
}
