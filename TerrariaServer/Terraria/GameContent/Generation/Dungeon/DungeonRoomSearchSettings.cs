using System;
using Terraria.GameContent.Generation.Dungeon.Rooms;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x0200086F RID: 2159
	public struct DungeonRoomSearchSettings
	{
		// Token: 0x04006EFC RID: 28412
		public int Fluff;

		// Token: 0x04006EFD RID: 28413
		public DungeonRoom ExcludedRoom;

		// Token: 0x04006EFE RID: 28414
		public ProgressionStageCheck ProgressionStageCheck;

		// Token: 0x04006EFF RID: 28415
		public int? ProgressionStage;

		// Token: 0x04006F00 RID: 28416
		public int? MaximumDistance;

		// Token: 0x04006F01 RID: 28417
		public bool UseOuterBounds;
	}
}
