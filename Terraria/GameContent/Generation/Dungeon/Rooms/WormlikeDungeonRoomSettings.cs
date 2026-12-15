using System;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x02000993 RID: 2451
	public class WormlikeDungeonRoomSettings : DungeonRoomSettings
	{
		// Token: 0x06004AA0 RID: 19104 RVA: 0x006A482C File Offset: 0x006A2A2C
		public override int GetBoundingRadius()
		{
			return (int)((16.200000000000003 + (double)(this.FirstSideIterations + this.SecondSideIterations) * 0.5 * 1.4) * 0.5);
		}

		// Token: 0x04007401 RID: 29697
		public int FirstSideIterations;

		// Token: 0x04007402 RID: 29698
		public int SecondSideIterations;
	}
}
