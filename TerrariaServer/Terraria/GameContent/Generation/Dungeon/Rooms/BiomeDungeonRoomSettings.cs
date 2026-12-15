using System;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x0200088C RID: 2188
	public class BiomeDungeonRoomSettings : DungeonRoomSettings
	{
		// Token: 0x0600448E RID: 17550 RVA: 0x00655E24 File Offset: 0x00654024
		public override int GetBoundingRadius()
		{
			return BiomeDungeonRoom.GetBiomeRoomOuterSize(this.StyleData);
		}
	}
}
