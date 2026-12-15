using System;
using Terraria.ID;

namespace Terraria.GameContent.Biomes.Desert
{
	// Token: 0x0200097F RID: 2431
	public class SurfaceMap
	{
		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06004A77 RID: 19063 RVA: 0x006AD7E4 File Offset: 0x006AB9E4
		public int Width
		{
			get
			{
				return this._heights.Length;
			}
		}

		// Token: 0x06004A78 RID: 19064 RVA: 0x006AD7F0 File Offset: 0x006AB9F0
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

		// Token: 0x17000554 RID: 1364
		public short this[int absoluteX]
		{
			get
			{
				return this._heights[absoluteX - this.X];
			}
		}

		// Token: 0x06004A7A RID: 19066 RVA: 0x006AD894 File Offset: 0x006ABA94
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

		// Token: 0x04007315 RID: 29461
		public readonly double Average;

		// Token: 0x04007316 RID: 29462
		public readonly int Bottom;

		// Token: 0x04007317 RID: 29463
		public readonly int Top;

		// Token: 0x04007318 RID: 29464
		public readonly int X;

		// Token: 0x04007319 RID: 29465
		private readonly short[] _heights;
	}
}
