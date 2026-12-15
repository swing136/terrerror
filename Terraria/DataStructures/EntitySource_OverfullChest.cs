using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AB5 RID: 2741
	public class EntitySource_OverfullChest : AEntitySource_Tile
	{
		// Token: 0x06004FE0 RID: 20448 RVA: 0x006D72F9 File Offset: 0x006D54F9
		public EntitySource_OverfullChest(int tileCoordsX, int tileCoordsY, Chest chest) : base(tileCoordsX, tileCoordsY)
		{
			this.Chest = chest;
		}

		// Token: 0x04007733 RID: 30515
		public readonly Chest Chest;
	}
}
