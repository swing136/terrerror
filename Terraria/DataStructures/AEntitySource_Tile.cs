using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000AB3 RID: 2739
	public abstract class AEntitySource_Tile : IEntitySource
	{
		// Token: 0x06004FDE RID: 20446 RVA: 0x006D72D3 File Offset: 0x006D54D3
		public AEntitySource_Tile(int tileCoordsX, int tileCoordsY)
		{
			this.TileCoords = new Point(tileCoordsX, tileCoordsY);
		}

		// Token: 0x04007731 RID: 30513
		public readonly Point TileCoords;
	}
}
