using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria.Modules
{
	// Token: 0x020001CA RID: 458
	public class TileObjectCoordinatesModule
	{
		// Token: 0x06001BB4 RID: 7092 RVA: 0x00507E58 File Offset: 0x00506058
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

		// Token: 0x040016FD RID: 5885
		public int width;

		// Token: 0x040016FE RID: 5886
		public int[] heights;

		// Token: 0x040016FF RID: 5887
		public int padding;

		// Token: 0x04001700 RID: 5888
		public Point16 paddingFix;

		// Token: 0x04001701 RID: 5889
		public int styleWidth;

		// Token: 0x04001702 RID: 5890
		public int styleHeight;

		// Token: 0x04001703 RID: 5891
		public bool calculated;

		// Token: 0x04001704 RID: 5892
		public int drawStyleOffset;

		// Token: 0x04001705 RID: 5893
		public Rectangle[,] drawFrameOffsets;
	}
}
