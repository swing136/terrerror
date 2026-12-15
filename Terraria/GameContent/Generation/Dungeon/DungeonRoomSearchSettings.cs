using System;
using Terraria.GameContent.Generation.Dungeon.Rooms;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x02000974 RID: 2420
	public struct DungeonRoomSearchSettings
	{
		// Token: 0x04007311 RID: 29457
		public int Fluff;

		// Token: 0x04007312 RID: 29458
		public DungeonRoom ExcludedRoom;

		// Token: 0x04007313 RID: 29459
		public ProgressionStageCheck ProgressionStageCheck;

		// Token: 0x04007314 RID: 29460
		public int? ProgressionStage;

		// Token: 0x04007315 RID: 29461
		public int? MaximumDistance;

		// Token: 0x04007316 RID: 29462
		public bool UseOuterBounds;
	}
}
