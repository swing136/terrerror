using System;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x0200098C RID: 2444
	public class BiomeDungeonRoomSettings : DungeonRoomSettings
	{
		// Token: 0x06004A72 RID: 19058 RVA: 0x006A1D95 File Offset: 0x0069FF95
		public override int GetBoundingRadius()
		{
			return BiomeDungeonRoom.GetBiomeRoomOuterSize(this.StyleData);
		}
	}
}
