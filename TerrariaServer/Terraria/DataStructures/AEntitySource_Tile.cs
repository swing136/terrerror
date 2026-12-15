using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000AA8 RID: 2728
	public abstract class AEntitySource_Tile : IEntitySource
	{
		// Token: 0x06004F9C RID: 20380 RVA: 0x006D4DAB File Offset: 0x006D2FAB
		public AEntitySource_Tile(int tileCoordsX, int tileCoordsY)
		{
			this.TileCoords = new Point(tileCoordsX, tileCoordsY);
		}

		// Token: 0x0400770A RID: 30474
		public readonly Point TileCoords;
	}
}
