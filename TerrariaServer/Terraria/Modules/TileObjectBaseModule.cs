using System;
using Terraria.DataStructures;
using Terraria.Enums;

namespace Terraria.Modules
{
	// Token: 0x020001C9 RID: 457
	public class TileObjectBaseModule
	{
		// Token: 0x06001BB3 RID: 7091 RVA: 0x00507D90 File Offset: 0x00505F90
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

		// Token: 0x040016F6 RID: 5878
		public int width;

		// Token: 0x040016F7 RID: 5879
		public int height;

		// Token: 0x040016F8 RID: 5880
		public Point16 origin;

		// Token: 0x040016F9 RID: 5881
		public TileObjectDirection direction;

		// Token: 0x040016FA RID: 5882
		public int randomRange;

		// Token: 0x040016FB RID: 5883
		public bool flattenAnchors;

		// Token: 0x040016FC RID: 5884
		public int[] specificRandomStyles;
	}
}
