using System;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x02000991 RID: 2449
	public class LivingTreeDungeonRoomSettings : DungeonRoomSettings
	{
		// Token: 0x06004A94 RID: 19092 RVA: 0x006A3D3A File Offset: 0x006A1F3A
		public override int GetBoundingRadius()
		{
			return this.BoundingRadius;
		}

		// Token: 0x040073F9 RID: 29689
		public int InnerWidth;

		// Token: 0x040073FA RID: 29690
		public int InnerHeight;

		// Token: 0x040073FB RID: 29691
		public int Depth;

		// Token: 0x040073FC RID: 29692
		public int BoundingRadius;
	}
}
