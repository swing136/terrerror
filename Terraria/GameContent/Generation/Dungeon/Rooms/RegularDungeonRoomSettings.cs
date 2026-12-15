using System;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x02000998 RID: 2456
	public class RegularDungeonRoomSettings : DungeonRoomSettings
	{
		// Token: 0x06004AB8 RID: 19128 RVA: 0x006A55A4 File Offset: 0x006A37A4
		public override int GetBoundingRadius()
		{
			return (this.OverrideInnerBoundsSize + this.OverrideOuterBoundsSize) * 142 / 100;
		}

		// Token: 0x04007416 RID: 29718
		public int OverrideInnerBoundsSize;

		// Token: 0x04007417 RID: 29719
		public int OverrideOuterBoundsSize;
	}
}
