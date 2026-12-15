using System;

namespace Terraria
{
	// Token: 0x020000C3 RID: 195
	public struct TileColorCache
	{
		// Token: 0x06001206 RID: 4614 RVA: 0x004243BB File Offset: 0x004225BB
		public void ApplyToBlock(Tile tile)
		{
			tile.color(this.Color);
			tile.fullbrightBlock(this.FullBright);
			tile.invisibleBlock(this.Invisible);
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x004243E1 File Offset: 0x004225E1
		public void ApplyToWall(Tile tile)
		{
			tile.wallColor(this.Color);
			tile.fullbrightWall(this.FullBright);
			tile.invisibleWall(this.Invisible);
		}

		// Token: 0x040011B6 RID: 4534
		public byte Color;

		// Token: 0x040011B7 RID: 4535
		public bool FullBright;

		// Token: 0x040011B8 RID: 4536
		public bool Invisible;
	}
}
