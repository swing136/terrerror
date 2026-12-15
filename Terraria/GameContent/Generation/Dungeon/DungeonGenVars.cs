using System;
using System.Collections.Generic;
using ReLogic.Utilities;
using Terraria.GameContent.Biomes;
using Terraria.GameContent.Generation.Dungeon.Entrances;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x02000978 RID: 2424
	public class DungeonGenVars
	{
		// Token: 0x04007322 RID: 29474
		public int dungeonSide;

		// Token: 0x04007323 RID: 29475
		public int dungeonLocation;

		// Token: 0x04007324 RID: 29476
		public DungeonColor dungeonColor;

		// Token: 0x04007325 RID: 29477
		public ushort brickTileType = 41;

		// Token: 0x04007326 RID: 29478
		public ushort brickWallType = 7;

		// Token: 0x04007327 RID: 29479
		public ushort brickCrackedTileType = 481;

		// Token: 0x04007328 RID: 29480
		public ushort windowGlassWallType = 91;

		// Token: 0x04007329 RID: 29481
		public ushort windowClosedGlassWallType = 149;

		// Token: 0x0400732A RID: 29482
		public ushort windowEdgeWallType = 8;

		// Token: 0x0400732B RID: 29483
		public int[] windowPlatformItemTypes;

		// Token: 0x0400732C RID: 29484
		public int generatingDungeonPositionX;

		// Token: 0x0400732D RID: 29485
		public int generatingDungeonPositionY;

		// Token: 0x0400732E RID: 29486
		public int generatingDungeonTopX;

		// Token: 0x0400732F RID: 29487
		public int dungeonLootStyle;

		// Token: 0x04007330 RID: 29488
		public DungeonBounds outerPotentialDungeonBounds = new DungeonBounds();

		// Token: 0x04007331 RID: 29489
		public DungeonBounds innerPotentialDungeonBounds = new DungeonBounds();

		// Token: 0x04007332 RID: 29490
		public DungeonGenerationStyleData dungeonStyle;

		// Token: 0x04007333 RID: 29491
		public List<DungeonGenerationStyleData> dungeonGenerationStyles = new List<DungeonGenerationStyleData>();

		// Token: 0x04007334 RID: 29492
		public DitherSnake dungeonDitherSnake = new DitherSnake();

		// Token: 0x04007335 RID: 29493
		public bool[] isCrackedBrick;

		// Token: 0x04007336 RID: 29494
		public bool[] isPitTrapTile;

		// Token: 0x04007337 RID: 29495
		public bool[] isDungeonTile;

		// Token: 0x04007338 RID: 29496
		public bool[] isDungeonWall;

		// Token: 0x04007339 RID: 29497
		public bool[] isDungeonWallEdge;

		// Token: 0x0400733A RID: 29498
		public bool[] isDungeonWallGlass;

		// Token: 0x0400733B RID: 29499
		public bool GeneratingDungeon;

		// Token: 0x0400733C RID: 29500
		public PreGenDungeonEntranceSettings preGenDungeonEntranceSettings;

		// Token: 0x0400733D RID: 29501
		public Vector2D dungeonEntrancePosition;

		// Token: 0x0400733E RID: 29502
		public bool desertChestLootState;
	}
}
