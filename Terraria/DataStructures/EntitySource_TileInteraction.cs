using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AB4 RID: 2740
	public class EntitySource_TileInteraction : AEntitySource_Tile
	{
		// Token: 0x06004FDF RID: 20447 RVA: 0x006D72E8 File Offset: 0x006D54E8
		public EntitySource_TileInteraction(IEntitySourceTarget entity, int tileCoordsX, int tileCoordsY) : base(tileCoordsX, tileCoordsY)
		{
			this.Entity = entity;
		}

		// Token: 0x04007732 RID: 30514
		public readonly IEntitySourceTarget Entity;
	}
}
