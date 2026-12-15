using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria.Modules
{
	// Token: 0x0200010B RID: 267
	public class TileObjectCoordinatesModule
	{
		// Token: 0x0600189B RID: 6299 RVA: 0x004FE5A8 File Offset: 0x004FC7A8
		public TileObjectCoordinatesModule(TileObjectCoordinatesModule copyFrom = null, int[] drawHeight = null, Rectangle[,] drawFrameOffs = null)
		{
			if (copyFrom == null)
			{
				this.width = 0;
				this.padding = 0;
				this.paddingFix = Point16.Zero;
				this.styleWidth = 0;
				this.drawStyleOffset = 0;
				this.styleHeight = 0;
				this.calculated = false;
				this.heights = drawHeight;
				this.drawFrameOffsets = drawFrameOffs;
				return;
			}
			this.width = copyFrom.width;
			this.padding = copyFrom.padding;
			this.paddingFix = copyFrom.paddingFix;
			this.drawStyleOffset = copyFrom.drawStyleOffset;
			this.styleWidth = copyFrom.styleWidth;
			this.styleHeight = copyFrom.styleHeight;
			this.calculated = copyFrom.calculated;
			if (drawHeight == null)
			{
				if (copyFrom.heights == null)
				{
					this.heights = null;
				}
				else
				{
					this.heights = new int[copyFrom.heights.Length];
					Array.Copy(copyFrom.heights, this.heights, this.heights.Length);
				}
			}
			else
			{
				this.heights = drawHeight;
			}
			if (drawFrameOffs != null)
			{
				this.drawFrameOffsets = drawFrameOffs;
				return;
			}
			if (copyFrom.drawFrameOffsets == null)
			{
				this.drawFrameOffsets = null;
				return;
			}
			this.drawFrameOffsets = new Rectangle[copyFrom.drawFrameOffsets.GetLength(0), copyFrom.drawFrameOffsets.GetLength(1)];
			Array.Copy(copyFrom.drawFrameOffsets, this.drawFrameOffsets, this.drawFrameOffsets.Length);
		}

		// Token: 0x040014E9 RID: 5353
		public int width;

		// Token: 0x040014EA RID: 5354
		public int[] heights;

		// Token: 0x040014EB RID: 5355
		public int padding;

		// Token: 0x040014EC RID: 5356
		public Point16 paddingFix;

		// Token: 0x040014ED RID: 5357
		public int styleWidth;

		// Token: 0x040014EE RID: 5358
		public int styleHeight;

		// Token: 0x040014EF RID: 5359
		public bool calculated;

		// Token: 0x040014F0 RID: 5360
		public int drawStyleOffset;

		// Token: 0x040014F1 RID: 5361
		public Rectangle[,] drawFrameOffsets;
	}
}
