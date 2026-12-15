using System;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x0200088A RID: 2186
	public class WormlikeDungeonRoomSettings : DungeonRoomSettings
	{
		// Token: 0x06004484 RID: 17540 RVA: 0x0065571C File Offset: 0x0065391C
		public override int GetBoundingRadius()
		{
			return (int)((16.200000000000003 + (double)(this.FirstSideIterations + this.SecondSideIterations) * 0.5 * 1.4) * 0.5);
		}

		// Token: 0x04006FE5 RID: 28645
		public int FirstSideIterations;

		// Token: 0x04006FE6 RID: 28646
		public int SecondSideIterations;
	}
}
