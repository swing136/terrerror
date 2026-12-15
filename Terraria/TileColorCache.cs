using System;

namespace Terraria
{
	// Token: 0x020000AE RID: 174
	public struct TileColorCache
	{
		// Token: 0x06000E0A RID: 3594 RVA: 0x0036A74B File Offset: 0x0036894B
		public void ApplyToBlock(Tile tile)
		{
			tile.color(this.Color);
			tile.fullbrightBlock(this.FullBright);
			tile.invisibleBlock(this.Invisible);
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0036A771 File Offset: 0x00368971
		public void ApplyToWall(Tile tile)
		{
			tile.wallColor(this.Color);
			tile.fullbrightWall(this.FullBright);
			tile.invisibleWall(this.Invisible);
		}

		// Token: 0x04000C5F RID: 3167
		public byte Color;

		// Token: 0x04000C60 RID: 3168
		public bool FullBright;

		// Token: 0x04000C61 RID: 3169
		public bool Invisible;
	}
}
