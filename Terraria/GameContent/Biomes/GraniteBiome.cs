using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Biomes
{
	// Token: 0x02000A07 RID: 2567
	public class GraniteBiome : MicroBiome
	{
		// Token: 0x06004CD1 RID: 19665 RVA: 0x006C64BA File Offset: 0x006C46BA
		public static bool CanPlace(Point origin, StructureMap structures)
		{
			return !WorldGen.BiomeTileCheck(origin.X, origin.Y) && !GenBase._tiles[origin.X, origin.Y].active();
		}

		// Token: 0x06004CD2 RID: 19666 RVA: 0x006C64F0 File Offset: 0x006C46F0
		public override bool Place(Point origin, StructureMap structures, GenerationProgress progress)
		{
			if (GenBase._tiles[origin.X, origin.Y].active())
			{
				return false;
			}
			origin.X -= this._sourceMagmaMap.GetLength(0) / 2;
			origin.Y -= this._sourceMagmaMap.GetLength(1) / 2;
			this.BuildMagmaMap(origin);
			Rectangle rectangle;
			this.SimulatePressure(out rectangle);
			this.PlaceGranite(origin, rectangle);
			this.CleanupTiles(origin, rectangle);
			this.PlaceDecorations(origin, rectangle);
			structures.AddStructure(rectangle.Modified(origin.X, origin.Y, 0, 0), 8);
			return true;
		}

		// Token: 0x06004CD3 RID: 19667 RVA: 0x006C6594 File Offset: 0x006C4794
		private void BuildMagmaMap(Point tileOrigin)
		{
			this._sourceMagmaMap = new GraniteBiome.Magma[200, 200];
			this._targetMagmaMap = new GraniteBiome.Magma[200, 200];
			for (int i = 0; i < this._sourceMagmaMap.GetLength(0); i++)
			{
				for (int j = 0; j < this._sourceMagmaMap.GetLength(1); j++)
				{
					int i2 = i + tileOrigin.X;
					int j2 = j + tileOrigin.Y;
					this._sourceMagmaMap[i, j] = GraniteBiome.Magma.CreateEmpty((double)(WorldGen.SolidTile(i2, j2, false) ? 4 : 1));
					this._targetMagmaMap[i, j] = this._sourceMagmaMap[i, j];
				}
			}
		}

		// Token: 0x06004CD4 RID: 19668 RVA: 0x006C6648 File Offset: 0x006C4848
		private void SimulatePressure(out Rectangle effectedMapArea)
		{
			int length = this._sourceMagmaMap.GetLength(0);
			int length2 = this._sourceMagmaMap.GetLength(1);
			int num = length / 2;
			int num2 = length2 / 2;
			int num3 = num;
			int num4 = num3;
			int num5 = num2;
			int num6 = num5;
			for (int i = 0; i < 300; i++)
			{
				for (int j = num3; j <= num4; j++)
				{
					for (int k = num5; k <= num6; k++)
					{
						GraniteBiome.Magma magma = this._sourceMagmaMap[j, k];
						if (magma.IsActive)
						{
							double num7 = 0.0;
							Vector2D vector2D = Vector2D.Zero;
							for (int l = -1; l <= 1; l++)
							{
								for (int m = -1; m <= 1; m++)
								{
									if (l != 0 || m != 0)
									{
										Vector2D vector2D2 = GraniteBiome._normalisedVectors[(l + 1) * 3 + (m + 1)];
										GraniteBiome.Magma magma2 = this._sourceMagmaMap[j + l, k + m];
										if (magma.Pressure > 0.01 && !magma2.IsActive)
										{
											if (l == -1)
											{
												num3 = Utils.Clamp<int>(j + l, 1, num3);
											}
											else
											{
												num4 = Utils.Clamp<int>(j + l, num4, length - 2);
											}
											if (m == -1)
											{
												num5 = Utils.Clamp<int>(k + m, 1, num5);
											}
											else
											{
												num6 = Utils.Clamp<int>(k + m, num6, length2 - 2);
											}
											this._targetMagmaMap[j + l, k + m] = magma2.ToFlow();
										}
										double pressure = magma2.Pressure;
										num7 += pressure;
										vector2D += pressure * vector2D2;
									}
								}
							}
							num7 /= 8.0;
							if (num7 > magma.Resistance)
							{
								double num8 = vector2D.Length() / 8.0;
								double num9 = Math.Max(num7 - num8 - magma.Pressure, 0.0) + num8 + magma.Pressure * 0.875 - magma.Resistance;
								num9 = Math.Max(0.0, num9);
								this._targetMagmaMap[j, k] = GraniteBiome.Magma.CreateFlow(num9, Math.Max(0.0, magma.Resistance - num9 * 0.02));
							}
						}
					}
				}
				if (i < 2)
				{
					this._targetMagmaMap[num, num2] = GraniteBiome.Magma.CreateFlow(25.0, 0.0);
				}
				Utils.Swap<GraniteBiome.Magma[,]>(ref this._sourceMagmaMap, ref this._targetMagmaMap);
			}
			effectedMapArea = new Rectangle(num3, num5, num4 - num3 + 1, num6 - num5 + 1);
		}

		// Token: 0x06004CD5 RID: 19669 RVA: 0x006C6914 File Offset: 0x006C4B14
		private bool ShouldUseLava(Point tileOrigin)
		{
			int length = this._sourceMagmaMap.GetLength(0);
			int length2 = this._sourceMagmaMap.GetLength(1);
			int num = length / 2;
			int num2 = length2 / 2;
			if (tileOrigin.Y + num2 <= GenVars.lavaLine - 30)
			{
				return false;
			}
			for (int i = -50; i < 50; i++)
			{
				for (int j = -50; j < 50; j++)
				{
					if (WorldGen.InWorld(tileOrigin.X + num + i, tileOrigin.Y + num2 + j, 10) && GenBase._tiles[tileOrigin.X + num + i, tileOrigin.Y + num2 + j].active())
					{
						ushort type = GenBase._tiles[tileOrigin.X + num + i, tileOrigin.Y + num2 + j].type;
						if (type == 147 || type - 161 <= 2 || type == 200)
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06004CD6 RID: 19670 RVA: 0x006C6A0C File Offset: 0x006C4C0C
		private void PlaceGranite(Point tileOrigin, Rectangle magmaMapArea)
		{
			bool flag = this.ShouldUseLava(tileOrigin);
			ushort type = 368;
			ushort wall = 180;
			if (WorldGen.drunkWorldGen)
			{
				type = 367;
				wall = 178;
			}
			for (int i = magmaMapArea.Left; i < magmaMapArea.Right; i++)
			{
				for (int j = magmaMapArea.Top; j < magmaMapArea.Bottom; j++)
				{
					if (WorldGen.InWorld(tileOrigin.X + i, tileOrigin.Y + j, 10))
					{
						GraniteBiome.Magma magma = this._sourceMagmaMap[i, j];
						if (magma.IsActive)
						{
							Tile tile = GenBase._tiles[tileOrigin.X + i, tileOrigin.Y + j];
							double num = Math.Sin((double)(tileOrigin.Y + j) * 0.4) * 0.7 + 1.2;
							double num2 = 0.2 + 0.5 / Math.Sqrt(Math.Max(0.0, magma.Pressure - magma.Resistance));
							if (Math.Max(1.0 - Math.Max(0.0, num * num2), magma.Pressure / 15.0) > 0.35 + (WorldGen.SolidTile(tileOrigin.X + i, tileOrigin.Y + j, false) ? 0.0 : 0.5))
							{
								if (TileID.Sets.Ore[(int)tile.type])
								{
									tile.ResetToType(tile.type);
								}
								else
								{
									tile.ResetToType(type);
								}
								tile.wall = wall;
							}
							else if (magma.Resistance < 0.01)
							{
								WorldUtils.ClearTile(tileOrigin.X + i, tileOrigin.Y + j, false);
								tile.wall = wall;
							}
							if (tile.liquid > 0 && flag)
							{
								tile.liquidType(1);
							}
						}
					}
				}
			}
		}

		// Token: 0x06004CD7 RID: 19671 RVA: 0x006C6C24 File Offset: 0x006C4E24
		private void CleanupTiles(Point tileOrigin, Rectangle magmaMapArea)
		{
			ushort wall = 180;
			if (WorldGen.drunkWorldGen)
			{
				wall = 178;
			}
			List<Point16> list = new List<Point16>();
			for (int i = magmaMapArea.Left; i < magmaMapArea.Right; i++)
			{
				for (int j = magmaMapArea.Top; j < magmaMapArea.Bottom; j++)
				{
					if (this._sourceMagmaMap[i, j].IsActive)
					{
						int num = 0;
						int num2 = i + tileOrigin.X;
						int num3 = j + tileOrigin.Y;
						if (WorldGen.InWorld(num2, num3, 10) && WorldGen.SolidTile(num2, num3, false))
						{
							for (int k = -1; k <= 1; k++)
							{
								for (int l = -1; l <= 1; l++)
								{
									if (WorldGen.SolidTile(num2 + k, num3 + l, false))
									{
										num++;
									}
								}
							}
							if (num < 3)
							{
								list.Add(new Point16(num2, num3));
							}
						}
					}
				}
			}
			foreach (Point16 point in list)
			{
				int x = (int)point.X;
				int y = (int)point.Y;
				WorldUtils.ClearTile(x, y, true);
				GenBase._tiles[x, y].wall = wall;
			}
			list.Clear();
		}

		// Token: 0x06004CD8 RID: 19672 RVA: 0x006C6D84 File Offset: 0x006C4F84
		private void PlaceDecorations(Point tileOrigin, Rectangle magmaMapArea)
		{
			FastRandom fastRandom = new FastRandom(Main.ActiveWorldFileData.Seed).WithModifier(65440UL);
			for (int i = magmaMapArea.Left; i < magmaMapArea.Right; i++)
			{
				for (int j = magmaMapArea.Top; j < magmaMapArea.Bottom; j++)
				{
					GraniteBiome.Magma magma = this._sourceMagmaMap[i, j];
					int num = i + tileOrigin.X;
					int num2 = j + tileOrigin.Y;
					if (WorldGen.InWorld(num, num2, 10) && magma.IsActive)
					{
						WorldUtils.TileFrame(num, num2, false);
						WorldGen.SquareWallFrame(num, num2, true);
						FastRandom fastRandom2 = fastRandom.WithModifier(num, num2);
						if (fastRandom2.Next(8) == 0 && GenBase._tiles[num, num2].active())
						{
							if (!GenBase._tiles[num, num2 + 1].active())
							{
								WorldGen.PlaceUncheckedStalactite(num, num2 + 1, fastRandom2.Next(2) == 0, fastRandom2.Next(3), false);
							}
							if (!GenBase._tiles[num, num2 - 1].active())
							{
								WorldGen.PlaceUncheckedStalactite(num, num2 - 1, fastRandom2.Next(2) == 0, fastRandom2.Next(3), false);
							}
						}
						if (fastRandom2.Next(2) == 0)
						{
							Tile.SmoothSlope(num, num2, true, false);
						}
					}
				}
			}
		}

		// Token: 0x0400756F RID: 30063
		private const int MAX_MAGMA_ITERATIONS = 300;

		// Token: 0x04007570 RID: 30064
		private GraniteBiome.Magma[,] _sourceMagmaMap = new GraniteBiome.Magma[200, 200];

		// Token: 0x04007571 RID: 30065
		private GraniteBiome.Magma[,] _targetMagmaMap = new GraniteBiome.Magma[200, 200];

		// Token: 0x04007572 RID: 30066
		private static Vector2D[] _normalisedVectors = new Vector2D[]
		{
			Vector2D.Normalize(new Vector2D(-1.0, -1.0)),
			Vector2D.Normalize(new Vector2D(-1.0, 0.0)),
			Vector2D.Normalize(new Vector2D(-1.0, 1.0)),
			Vector2D.Normalize(new Vector2D(0.0, -1.0)),
			new Vector2D(0.0, 0.0),
			Vector2D.Normalize(new Vector2D(0.0, 1.0)),
			Vector2D.Normalize(new Vector2D(1.0, -1.0)),
			Vector2D.Normalize(new Vector2D(1.0, 0.0)),
			Vector2D.Normalize(new Vector2D(1.0, 1.0))
		};

		// Token: 0x02000A08 RID: 2568
		private struct Magma
		{
			// Token: 0x06004CDB RID: 19675 RVA: 0x006C706F File Offset: 0x006C526F
			private Magma(double pressure, double resistance, bool active)
			{
				this.Pressure = pressure;
				this.Resistance = resistance;
				this.IsActive = active;
			}

			// Token: 0x06004CDC RID: 19676 RVA: 0x006C7086 File Offset: 0x006C5286
			public GraniteBiome.Magma ToFlow()
			{
				return new GraniteBiome.Magma(this.Pressure, this.Resistance, true);
			}

			// Token: 0x06004CDD RID: 19677 RVA: 0x006C709A File Offset: 0x006C529A
			public static GraniteBiome.Magma CreateFlow(double pressure, double resistance = 0.0)
			{
				return new GraniteBiome.Magma(pressure, resistance, true);
			}

			// Token: 0x06004CDE RID: 19678 RVA: 0x006C70A4 File Offset: 0x006C52A4
			public static GraniteBiome.Magma CreateEmpty(double resistance = 0.0)
			{
				return new GraniteBiome.Magma(0.0, resistance, false);
			}

			// Token: 0x04007573 RID: 30067
			public readonly double Pressure;

			// Token: 0x04007574 RID: 30068
			public readonly double Resistance;

			// Token: 0x04007575 RID: 30069
			public readonly bool IsActive;
		}
	}
}
