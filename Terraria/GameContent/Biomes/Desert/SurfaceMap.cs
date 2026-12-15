using System;
using Terraria.ID;

namespace Terraria.GameContent.Biomes.Desert
{
	// Token: 0x02000A23 RID: 2595
	public class SurfaceMap
	{
		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06004D4F RID: 19791 RVA: 0x006CCE14 File Offset: 0x006CB014
		public int Width
		{
			get
			{
				return this._heights.Length;
			}
		}

		// Token: 0x06004D50 RID: 19792 RVA: 0x006CCE20 File Offset: 0x006CB020
		private SurfaceMap(short[] heights, int x)
		{
			this._heights = heights;
			this.X = x;
			int num = 0;
			int num2 = int.MaxValue;
			int num3 = 0;
			for (int i = 0; i < heights.Length; i++)
			{
				num3 += (int)heights[i];
				num = Math.Max(num, (int)heights[i]);
				num2 = Math.Min(num2, (int)heights[i]);
			}
			if ((double)num > Main.worldSurface - 10.0)
			{
				num = (int)Main.worldSurface - 10;
			}
			this.Bottom = num;
			this.Top = num2;
			this.Average = (double)num3 / (double)this._heights.Length;
		}

		// Token: 0x1700057C RID: 1404
		public short this[int absoluteX]
		{
			get
			{
				return this._heights[absoluteX - this.X];
			}
		}

		// Token: 0x06004D52 RID: 19794 RVA: 0x006CCEC4 File Offset: 0x006CB0C4
		public static SurfaceMap FromArea(int startX, int width)
		{
			int num = Main.maxTilesY / 2;
			short[] array = new short[width];
			for (int i = startX; i < startX + width; i++)
			{
				bool flag = false;
				int num2 = 0;
				for (int j = 50; j < 50 + num; j++)
				{
					if (Main.tile[i, j].active())
					{
						if (TileID.Sets.Clouds[(int)Main.tile[i, j].type])
						{
							flag = false;
						}
						else if (!flag)
						{
							num2 = j;
							flag = true;
						}
					}
					if (!flag)
					{
						num2 = num + 50;
					}
				}
				array[i - startX] = (short)num2;
			}
			return new SurfaceMap(array, startX);
		}

		// Token: 0x04007599 RID: 30105
		public readonly double Average;

		// Token: 0x0400759A RID: 30106
		public readonly int Bottom;

		// Token: 0x0400759B RID: 30107
		public readonly int Top;

		// Token: 0x0400759C RID: 30108
		public readonly int X;

		// Token: 0x0400759D RID: 30109
		private readonly short[] _heights;
	}
}
