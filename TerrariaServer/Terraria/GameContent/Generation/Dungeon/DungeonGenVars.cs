using System;
using System.Collections.Generic;
using ReLogic.Utilities;
using Terraria.GameContent.Biomes;
using Terraria.GameContent.Generation.Dungeon.Entrances;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x02000873 RID: 2163
	public class DungeonGenVars
	{
		// Token: 0x04006F0D RID: 28429
		public int dungeonSide;

		// Token: 0x04006F0E RID: 28430
		public int dungeonLocation;

		// Token: 0x04006F0F RID: 28431
		public DungeonColor dungeonColor;

		// Token: 0x04006F10 RID: 28432
		public ushort brickTileType = 41;

		// Token: 0x04006F11 RID: 28433
		public ushort brickWallType = 7;

		// Token: 0x04006F12 RID: 28434
		public ushort brickCrackedTileType = 481;

		// Token: 0x04006F13 RID: 28435
		public ushort windowGlassWallType = 91;

		// Token: 0x04006F14 RID: 28436
		public ushort windowClosedGlassWallType = 149;

		// Token: 0x04006F15 RID: 28437
		public ushort windowEdgeWallType = 8;

		// Token: 0x04006F16 RID: 28438
		public int[] windowPlatformItemTypes;

		// Token: 0x04006F17 RID: 28439
		public int generatingDungeonPositionX;

		// Token: 0x04006F18 RID: 28440
		public int generatingDungeonPositionY;

		// Token: 0x04006F19 RID: 28441
		public int generatingDungeonTopX;

		// Token: 0x04006F1A RID: 28442
		public int dungeonLootStyle;

		// Token: 0x04006F1B RID: 28443
		public DungeonBounds outerPotentialDungeonBounds = new DungeonBounds();

		// Token: 0x04006F1C RID: 28444
		public DungeonBounds innerPotentialDungeonBounds = new DungeonBounds();

		// Token: 0x04006F1D RID: 28445
		public DungeonGenerationStyleData dungeonStyle;

		// Token: 0x04006F1E RID: 28446
		public List<DungeonGenerationStyleData> dungeonGenerationStyles = new List<DungeonGenerationStyleData>();

		// Token: 0x04006F1F RID: 28447
		public DitherSnake dungeonDitherSnake = new DitherSnake();

		// Token: 0x04006F20 RID: 28448
		public bool[] isCrackedBrick;

		// Token: 0x04006F21 RID: 28449
		public bool[] isPitTrapTile;

		// Token: 0x04006F22 RID: 28450
		public bool[] isDungeonTile;

		// Token: 0x04006F23 RID: 28451
		public bool[] isDungeonWall;

		// Token: 0x04006F24 RID: 28452
		public bool[] isDungeonWallEdge;

		// Token: 0x04006F25 RID: 28453
		public bool[] isDungeonWallGlass;

		// Token: 0x04006F26 RID: 28454
		public bool GeneratingDungeon;

		// Token: 0x04006F27 RID: 28455
		public PreGenDungeonEntranceSettings preGenDungeonEntranceSettings;

		// Token: 0x04006F28 RID: 28456
		public Vector2D dungeonEntrancePosition;

		// Token: 0x04006F29 RID: 28457
		public bool desertChestLootState;
	}
}
