using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Biomes;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x02000895 RID: 2197
	public abstract class DungeonRoomSettings
	{
		// Token: 0x060044B3 RID: 17587
		public abstract int GetBoundingRadius();

		// Token: 0x04007014 RID: 28692
		public DungeonControlLine ControlLine;

		// Token: 0x04007015 RID: 28693
		public Point RoomPosition;

		// Token: 0x04007016 RID: 28694
		public DungeonRoomType RoomType;

		// Token: 0x04007017 RID: 28695
		public int RandomSeed;

		// Token: 0x04007018 RID: 28696
		public DungeonGenerationStyleData StyleData;

		// Token: 0x04007019 RID: 28697
		public int ProgressionStage;

		// Token: 0x0400701A RID: 28698
		public bool StartingRoom;

		// Token: 0x0400701B RID: 28699
		public int OverridePaintTile = -1;

		// Token: 0x0400701C RID: 28700
		public int OverridePaintWall = -1;

		// Token: 0x0400701D RID: 28701
		public bool ForceStyleForDoorsAndPlatforms;

		// Token: 0x0400701E RID: 28702
		public bool OnCurvedLine;

		// Token: 0x0400701F RID: 28703
		public SnakeOrientation Orientation;

		// Token: 0x04007020 RID: 28704
		public DungeonUtils.GetHallwayConnectionPoint HallwayConnectionPointOverride;

		// Token: 0x04007021 RID: 28705
		public int? HallwayPointAdjuster;
	}
}
