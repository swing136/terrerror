using System;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Biomes
{
	// Token: 0x0200096D RID: 2413
	public class MarbleBiome : MicroBiome
	{
		// Token: 0x06004A32 RID: 18994 RVA: 0x006AA698 File Offset: 0x006A8898
		private void SmoothSlope(int x, int y)
		{
			MarbleBiome.Slab slab = this._slabs[x, y];
			if (!slab.IsSolid)
			{
				return;
			}
			bool isSolid = this._slabs[x, y - 1].IsSolid;
			bool isSolid2 = this._slabs[x, y + 1].IsSolid;
			bool isSolid3 = this._slabs[x - 1, y].IsSolid;
			bool isSolid4 = this._slabs[x + 1, y].IsSolid;
			switch ((isSolid ? 1 : 0) << 3 | (isSolid2 ? 1 : 0) << 2 | (isSolid3 ? 1 : 0) << 1 | (isSolid4 ? 1 : 0))
			{
			case 4:
				this._slabs[x, y] = slab.WithState(new MarbleBiome.SlabState(MarbleBiome.SlabStates.HalfBrick));
				return;
			case 5:
				this._slabs[x, y] = slab.WithState(new MarbleBiome.SlabState(MarbleBiome.SlabStates.BottomRightFilled));
				return;
			case 6:
				this._slabs[x, y] = slab.WithState(new MarbleBiome.SlabState(MarbleBiome.SlabStates.BottomLeftFilled));
				return;
			case 9:
				this._slabs[x, y] = slab.WithState(new MarbleBiome.SlabState(MarbleBiome.SlabStates.TopRightFilled));
				return;
			case 10:
				this._slabs[x, y] = slab.WithState(new MarbleBiome.SlabState(MarbleBiome.SlabStates.TopLeftFilled));
				return;
			}
			this._slabs[x, y] = slab.WithState(new MarbleBiome.SlabState(MarbleBiome.SlabStates.Solid));
		}

		// Token: 0x06004A33 RID: 18995 RVA: 0x006AA828 File Offset: 0x006A8A28
		private void PlaceSlab(MarbleBiome.Slab slab, int originX, int originY, int scale)
		{
			ushort num = 367;
			ushort wall = 178;
			if (WorldGen.drunkWorldGen)
			{
				num = 368;
				wall = 180;
			}
			int num2 = -1;
			int num3 = scale + 1;
			int num4 = 0;
			int num5 = scale;
			for (int i = num2; i < num3; i++)
			{
				if ((i != num2 && i != num3 - 1) || WorldGen.genRand.Next(2) != 0)
				{
					if (WorldGen.genRand.Next(2) == 0)
					{
						num4--;
					}
					if (WorldGen.genRand.Next(2) == 0)
					{
						num5++;
					}
					for (int j = num4; j < num5; j++)
					{
						Tile tile = GenBase._tiles[originX + i, originY + j];
						tile.ResetToType(TileID.Sets.Ore[(int)tile.type] ? tile.type : num);
						bool active = slab.State(i, j, scale);
						tile.active(active);
						if (slab.HasWall)
						{
							tile.wall = wall;
						}
						WorldUtils.TileFrame(originX + i, originY + j, true);
						WorldGen.SquareWallFrame(originX + i, originY + j, true);
						Tile.SmoothSlope(originX + i, originY + j, true, false);
						if (WorldGen.SolidTile(originX + i, originY + j - 1, false) && GenBase._random.Next(4) == 0)
						{
							WorldGen.PlaceTight(originX + i, originY + j, false);
						}
						if (WorldGen.SolidTile(originX + i, originY + j, false) && GenBase._random.Next(4) == 0)
						{
							WorldGen.PlaceTight(originX + i, originY + j - 1, false);
						}
					}
				}
			}
		}

		// Token: 0x06004A34 RID: 18996 RVA: 0x006AA9B8 File Offset: 0x006A8BB8
		private static bool IsGroupSolid(int x, int y, int scale)
		{
			int num = 0;
			for (int i = 0; i < scale; i++)
			{
				for (int j = 0; j < scale; j++)
				{
					if (WorldGen.SolidOrSlopedTile(x + i, y + j, false))
					{
						num++;
					}
				}
			}
			return num > scale / 4 * 3;
		}

		// Token: 0x06004A35 RID: 18997 RVA: 0x006AA9FC File Offset: 0x006A8BFC
		public override bool Place(Point origin, StructureMap structures, GenerationProgress progress)
		{
			if (WorldGen.BiomeTileCheck(origin.X, origin.Y))
			{
				return false;
			}
			if (this._slabs == null)
			{
				this._slabs = new MarbleBiome.Slab[56, 26];
			}
			int num = GenBase._random.Next(80, 150) / 3;
			int num2 = GenBase._random.Next(40, 60) / 3;
			int num3 = (num2 * 3 - GenBase._random.Next(20, 30)) / 3;
			origin.X -= num * 3 / 2;
			origin.Y -= num2 * 3 / 2;
			for (int i = -1; i < num + 1; i++)
			{
				double num4 = (double)(i - num / 2) / (double)num + 0.5;
				int num5 = (int)((0.5 - Math.Abs(num4 - 0.5)) * 5.0) - 2;
				for (int j = -1; j < num2 + 1; j++)
				{
					bool hasWall = true;
					bool flag = false;
					bool flag2 = MarbleBiome.IsGroupSolid(i * 3 + origin.X, j * 3 + origin.Y, 3);
					int num6 = Math.Abs(j - num2 / 2) - num3 / 4 + num5;
					if (num6 > 3)
					{
						flag = flag2;
						hasWall = false;
					}
					else if (num6 > 0)
					{
						flag = (j - num2 / 2 > 0 || flag2);
						hasWall = (j - num2 / 2 < 0 || num6 <= 2);
					}
					else if (num6 == 0)
					{
						flag = (GenBase._random.Next(2) == 0 && (j - num2 / 2 > 0 || flag2));
					}
					if (Math.Abs(num4 - 0.5) > 0.35 + GenBase._random.NextDouble() * 0.1 && !flag2)
					{
						hasWall = false;
						flag = false;
					}
					this._slabs[i + 1, j + 1] = MarbleBiome.Slab.Create(flag ? new MarbleBiome.SlabState(MarbleBiome.SlabStates.Solid) : new MarbleBiome.SlabState(MarbleBiome.SlabStates.Empty), hasWall);
				}
			}
			for (int k = 0; k < num; k++)
			{
				for (int l = 0; l < num2; l++)
				{
					this.SmoothSlope(k + 1, l + 1);
				}
			}
			int num7 = num / 2;
			int num8 = num2 / 2;
			int num9 = (num8 + 1) * (num8 + 1);
			double value = GenBase._random.NextDouble() * 2.0 - 1.0;
			double num10 = GenBase._random.NextDouble() * 2.0 - 1.0;
			double value2 = GenBase._random.NextDouble() * 2.0 - 1.0;
			double num11 = 0.0;
			for (int m = 0; m <= num; m++)
			{
				double num12 = (double)num8 / (double)num7 * (double)(m - num7);
				int num13 = Math.Min(num8, (int)Math.Sqrt(Math.Max(0.0, (double)num9 - num12 * num12)));
				if (m < num / 2)
				{
					num11 += Utils.Lerp(value, num10, (double)m / (double)(num / 2));
				}
				else
				{
					num11 += Utils.Lerp(num10, value2, (double)m / (double)(num / 2) - 1.0);
				}
				for (int n = num8 - num13; n <= num8 + num13; n++)
				{
					this.PlaceSlab(this._slabs[m + 1, n + 1], m * 3 + origin.X, n * 3 + origin.Y + (int)num11, 3);
				}
			}
			structures.AddStructure(new Rectangle(origin.X, origin.Y, num * 3, num2 * 3), 8);
			return true;
		}

		// Token: 0x040072FE RID: 29438
		private const int SCALE = 3;

		// Token: 0x040072FF RID: 29439
		private MarbleBiome.Slab[,] _slabs;

		// Token: 0x0200096E RID: 2414
		// (Invoke) Token: 0x06004A38 RID: 19000
		private delegate bool SlabState(int x, int y, int scale);

		// Token: 0x0200096F RID: 2415
		private static class SlabStates
		{
			// Token: 0x06004A3B RID: 19003 RVA: 0x001D13AB File Offset: 0x001CF5AB
			public static bool Empty(int x, int y, int scale)
			{
				return false;
			}

			// Token: 0x06004A3C RID: 19004 RVA: 0x0012871C File Offset: 0x0012691C
			public static bool Solid(int x, int y, int scale)
			{
				return true;
			}

			// Token: 0x06004A3D RID: 19005 RVA: 0x006AADA6 File Offset: 0x006A8FA6
			public static bool HalfBrick(int x, int y, int scale)
			{
				return y >= scale / 2;
			}

			// Token: 0x06004A3E RID: 19006 RVA: 0x006AADB1 File Offset: 0x006A8FB1
			public static bool BottomRightFilled(int x, int y, int scale)
			{
				return x >= scale - y;
			}

			// Token: 0x06004A3F RID: 19007 RVA: 0x006AADBC File Offset: 0x006A8FBC
			public static bool BottomLeftFilled(int x, int y, int scale)
			{
				return x < y;
			}

			// Token: 0x06004A40 RID: 19008 RVA: 0x006AADC2 File Offset: 0x006A8FC2
			public static bool TopRightFilled(int x, int y, int scale)
			{
				return x > y;
			}

			// Token: 0x06004A41 RID: 19009 RVA: 0x006AADC8 File Offset: 0x006A8FC8
			public static bool TopLeftFilled(int x, int y, int scale)
			{
				return x < scale - y;
			}
		}

		// Token: 0x02000970 RID: 2416
		private struct Slab
		{
			// Token: 0x1700054A RID: 1354
			// (get) Token: 0x06004A42 RID: 19010 RVA: 0x006AADD0 File Offset: 0x006A8FD0
			public bool IsSolid
			{
				get
				{
					return this.State != new MarbleBiome.SlabState(MarbleBiome.SlabStates.Empty);
				}
			}

			// Token: 0x06004A43 RID: 19011 RVA: 0x006AADE9 File Offset: 0x006A8FE9
			private Slab(MarbleBiome.SlabState state, bool hasWall)
			{
				this.State = state;
				this.HasWall = hasWall;
			}

			// Token: 0x06004A44 RID: 19012 RVA: 0x006AADF9 File Offset: 0x006A8FF9
			public MarbleBiome.Slab WithState(MarbleBiome.SlabState state)
			{
				return new MarbleBiome.Slab(state, this.HasWall);
			}

			// Token: 0x06004A45 RID: 19013 RVA: 0x006AAE07 File Offset: 0x006A9007
			public static MarbleBiome.Slab Create(MarbleBiome.SlabState state, bool hasWall)
			{
				return new MarbleBiome.Slab(state, hasWall);
			}

			// Token: 0x04007300 RID: 29440
			public readonly MarbleBiome.SlabState State;

			// Token: 0x04007301 RID: 29441
			public readonly bool HasWall;
		}
	}
}
