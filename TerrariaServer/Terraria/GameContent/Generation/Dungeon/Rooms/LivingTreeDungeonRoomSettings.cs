using System;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x02000888 RID: 2184
	public class LivingTreeDungeonRoomSettings : DungeonRoomSettings
	{
		// Token: 0x06004478 RID: 17528 RVA: 0x00654C22 File Offset: 0x00652E22
		public override int GetBoundingRadius()
		{
			return this.BoundingRadius;
		}

		// Token: 0x04006FDD RID: 28637
		public int InnerWidth;

		// Token: 0x04006FDE RID: 28638
		public int InnerHeight;

		// Token: 0x04006FDF RID: 28639
		public int Depth;

		// Token: 0x04006FE0 RID: 28640
		public int BoundingRadius;
	}
}
