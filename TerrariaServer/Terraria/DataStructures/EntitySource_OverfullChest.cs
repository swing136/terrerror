using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AAA RID: 2730
	public class EntitySource_OverfullChest : AEntitySource_Tile
	{
		// Token: 0x06004F9E RID: 20382 RVA: 0x006D4DD1 File Offset: 0x006D2FD1
		public EntitySource_OverfullChest(int tileCoordsX, int tileCoordsY, Chest chest) : base(tileCoordsX, tileCoordsY)
		{
			this.Chest = chest;
		}

		// Token: 0x0400770C RID: 30476
		public readonly Chest Chest;
	}
}
