using System;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x02000891 RID: 2193
	public class RegularDungeonRoomSettings : DungeonRoomSettings
	{
		// Token: 0x060044AD RID: 17581 RVA: 0x00656BC8 File Offset: 0x00654DC8
		public override int GetBoundingRadius()
		{
			return (this.OverrideInnerBoundsSize + this.OverrideOuterBoundsSize) * 142 / 100;
		}

		// Token: 0x04006FFF RID: 28671
		public int OverrideInnerBoundsSize;

		// Token: 0x04007000 RID: 28672
		public int OverrideOuterBoundsSize;
	}
}
