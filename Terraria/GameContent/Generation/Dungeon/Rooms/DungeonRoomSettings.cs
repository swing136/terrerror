using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Biomes;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x0200099C RID: 2460
	public abstract class DungeonRoomSettings
	{
		// Token: 0x06004ABE RID: 19134
		public abstract int GetBoundingRadius();

		// Token: 0x0400742B RID: 29739
		public DungeonControlLine ControlLine;

		// Token: 0x0400742C RID: 29740
		public Point RoomPosition;

		// Token: 0x0400742D RID: 29741
		public DungeonRoomType RoomType;

		// Token: 0x0400742E RID: 29742
		public int RandomSeed;

		// Token: 0x0400742F RID: 29743
		public DungeonGenerationStyleData StyleData;

		// Token: 0x04007430 RID: 29744
		public int ProgressionStage;

		// Token: 0x04007431 RID: 29745
		public bool StartingRoom;

		// Token: 0x04007432 RID: 29746
		public int OverridePaintTile = -1;

		// Token: 0x04007433 RID: 29747
		public int OverridePaintWall = -1;

		// Token: 0x04007434 RID: 29748
		public bool ForceStyleForDoorsAndPlatforms;

		// Token: 0x04007435 RID: 29749
		public bool OnCurvedLine;

		// Token: 0x04007436 RID: 29750
		public SnakeOrientation Orientation;

		// Token: 0x04007437 RID: 29751
		public DungeonUtils.GetHallwayConnectionPoint HallwayConnectionPointOverride;

		// Token: 0x04007438 RID: 29752
		public int? HallwayPointAdjuster;
	}
}
