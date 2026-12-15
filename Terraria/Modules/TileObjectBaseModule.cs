using System;
using Terraria.DataStructures;
using Terraria.Enums;

namespace Terraria.Modules
{
	// Token: 0x02000104 RID: 260
	public class TileObjectBaseModule
	{
		// Token: 0x06001894 RID: 6292 RVA: 0x004FE258 File Offset: 0x004FC458
		public TileObjectBaseModule(TileObjectBaseModule copyFrom = null)
		{
			if (copyFrom == null)
			{
				this.width = 1;
				this.height = 1;
				this.origin = Point16.Zero;
				this.direction = TileObjectDirection.None;
				this.randomRange = 0;
				this.flattenAnchors = false;
				this.specificRandomStyles = null;
				return;
			}
			this.width = copyFrom.width;
			this.height = copyFrom.height;
			this.origin = copyFrom.origin;
			this.direction = copyFrom.direction;
			this.randomRange = copyFrom.randomRange;
			this.flattenAnchors = copyFrom.flattenAnchors;
			this.specificRandomStyles = null;
			if (copyFrom.specificRandomStyles != null)
			{
				this.specificRandomStyles = new int[copyFrom.specificRandomStyles.Length];
				copyFrom.specificRandomStyles.CopyTo(this.specificRandomStyles, 0);
			}
		}

		// Token: 0x040014CC RID: 5324
		public int width;

		// Token: 0x040014CD RID: 5325
		public int height;

		// Token: 0x040014CE RID: 5326
		public Point16 origin;

		// Token: 0x040014CF RID: 5327
		public TileObjectDirection direction;

		// Token: 0x040014D0 RID: 5328
		public int randomRange;

		// Token: 0x040014D1 RID: 5329
		public bool flattenAnchors;

		// Token: 0x040014D2 RID: 5330
		public int[] specificRandomStyles;
	}
}
