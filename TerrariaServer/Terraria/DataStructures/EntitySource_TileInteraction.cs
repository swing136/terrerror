using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AA9 RID: 2729
	public class EntitySource_TileInteraction : AEntitySource_Tile
	{
		// Token: 0x06004F9D RID: 20381 RVA: 0x006D4DC0 File Offset: 0x006D2FC0
		public EntitySource_TileInteraction(IEntitySourceTarget entity, int tileCoordsX, int tileCoordsY) : base(tileCoordsX, tileCoordsY)
		{
			this.Entity = entity;
		}

		// Token: 0x0400770B RID: 30475
		public readonly IEntitySourceTarget Entity;
	}
}
