using System;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001A2 RID: 418
	public static class Modifiers
	{
		// Token: 0x020001A3 RID: 419
		public class ShapeScale : GenAction
		{
			// Token: 0x06001D2E RID: 7470 RVA: 0x00527838 File Offset: 0x00525A38
			public ShapeScale(int scale)
			{
				this._scale = scale;
			}

			// Token: 0x06001D2F RID: 7471 RVA: 0x00527848 File Offset: 0x00525A48
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				bool flag = false;
				for (int i = 0; i < this._scale; i++)
				{
					for (int j = 0; j < this._scale; j++)
					{
						flag |= !base.UnitApply(origin, (x - origin.X << 1) + i + origin.X, (y - origin.Y << 1) + j + origin.Y, new object[0]);
					}
				}
				return !flag;
			}

			// Token: 0x040017BB RID: 6075
			private int _scale;
		}

		// Token: 0x020001A4 RID: 420
		public class Expand : GenAction
		{
			// Token: 0x06001D30 RID: 7472 RVA: 0x005278B6 File Offset: 0x00525AB6
			public Expand(int expansion)
			{
				this._xExpansion = expansion;
				this._yExpansion = expansion;
			}

			// Token: 0x06001D31 RID: 7473 RVA: 0x005278CC File Offset: 0x00525ACC
			public Expand(int xExpansion, int yExpansion)
			{
				this._xExpansion = xExpansion;
				this._yExpansion = yExpansion;
			}

			// Token: 0x06001D32 RID: 7474 RVA: 0x005278E4 File Offset: 0x00525AE4
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				bool flag = false;
				for (int i = -this._xExpansion; i <= this._xExpansion; i++)
				{
					for (int j = -this._yExpansion; j <= this._yExpansion; j++)
					{
						flag |= !base.UnitApply(origin, x + i, y + j, args);
					}
				}
				return !flag;
			}

			// Token: 0x040017BC RID: 6076
			private int _xExpansion;

			// Token: 0x040017BD RID: 6077
			private int _yExpansion;
		}

		// Token: 0x020001A5 RID: 421
		public class RadialDither : GenAction
		{
			// Token: 0x06001D33 RID: 7475 RVA: 0x0052793A File Offset: 0x00525B3A
			public RadialDither(double innerRadius, double outerRadius)
			{
				this._innerRadius = innerRadius;
				this._outerRadius = outerRadius;
			}

			// Token: 0x06001D34 RID: 7476 RVA: 0x00527950 File Offset: 0x00525B50
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				Vector2D vector2D;
				vector2D..ctor((double)origin.X, (double)origin.Y);
				double num = Vector2D.Distance(new Vector2D((double)x, (double)y), vector2D);
				double num2 = Math.Max(0.0, Math.Min(1.0, (num - this._innerRadius) / (this._outerRadius - this._innerRadius)));
				if (GenBase._random.NextDouble() > num2)
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}

			// Token: 0x040017BE RID: 6078
			private double _innerRadius;

			// Token: 0x040017BF RID: 6079
			private double _outerRadius;
		}

		// Token: 0x020001A6 RID: 422
		public class Blotches : GenAction
		{
			// Token: 0x06001D35 RID: 7477 RVA: 0x005279D4 File Offset: 0x00525BD4
			public Blotches(int scale = 2, double chance = 0.3)
			{
				this._minX = scale;
				this._minY = scale;
				this._maxX = scale;
				this._maxY = scale;
				this._chance = chance;
			}

			// Token: 0x06001D36 RID: 7478 RVA: 0x005279FF File Offset: 0x00525BFF
			public Blotches(int xScale, int yScale, double chance = 0.3)
			{
				this._minX = xScale;
				this._maxX = xScale;
				this._minY = yScale;
				this._maxY = yScale;
				this._chance = chance;
			}

			// Token: 0x06001D37 RID: 7479 RVA: 0x00527A2A File Offset: 0x00525C2A
			public Blotches(int leftScale, int upScale, int rightScale, int downScale, double chance = 0.3)
			{
				this._minX = leftScale;
				this._maxX = rightScale;
				this._minY = upScale;
				this._maxY = downScale;
				this._chance = chance;
			}

			// Token: 0x06001D38 RID: 7480 RVA: 0x00527A58 File Offset: 0x00525C58
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._random.NextDouble();
				if (GenBase._random.NextDouble() < this._chance)
				{
					bool flag = false;
					int num = GenBase._random.Next(1 - this._minX, 1);
					int num2 = GenBase._random.Next(0, this._maxX);
					int num3 = GenBase._random.Next(1 - this._minY, 1);
					int num4 = GenBase._random.Next(0, this._maxY);
					for (int i = num; i <= num2; i++)
					{
						for (int j = num3; j <= num4; j++)
						{
							flag |= !base.UnitApply(origin, x + i, y + j, args);
						}
					}
					return !flag;
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040017C0 RID: 6080
			private int _minX;

			// Token: 0x040017C1 RID: 6081
			private int _minY;

			// Token: 0x040017C2 RID: 6082
			private int _maxX;

			// Token: 0x040017C3 RID: 6083
			private int _maxY;

			// Token: 0x040017C4 RID: 6084
			private double _chance;
		}

		// Token: 0x020001A7 RID: 423
		public class InShape : GenAction
		{
			// Token: 0x06001D39 RID: 7481 RVA: 0x00527B18 File Offset: 0x00525D18
			public InShape(ShapeData shapeData)
			{
				this._shapeData = shapeData;
			}

			// Token: 0x06001D3A RID: 7482 RVA: 0x00527B27 File Offset: 0x00525D27
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (!this._shapeData.Contains(x - origin.X, y - origin.Y))
				{
					return base.Fail();
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040017C5 RID: 6085
			private readonly ShapeData _shapeData;
		}

		// Token: 0x020001A8 RID: 424
		public class NotInShape : GenAction
		{
			// Token: 0x06001D3B RID: 7483 RVA: 0x00527B58 File Offset: 0x00525D58
			public NotInShape(ShapeData shapeData)
			{
				this._shapeData = shapeData;
			}

			// Token: 0x06001D3C RID: 7484 RVA: 0x00527B67 File Offset: 0x00525D67
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (this._shapeData.Contains(x - origin.X, y - origin.Y))
				{
					return base.Fail();
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040017C6 RID: 6086
			private readonly ShapeData _shapeData;
		}

		// Token: 0x020001A9 RID: 425
		public class Conditions : GenAction
		{
			// Token: 0x06001D3D RID: 7485 RVA: 0x00527B98 File Offset: 0x00525D98
			public Conditions(params GenCondition[] conditions)
			{
				this._conditions = conditions;
			}

			// Token: 0x06001D3E RID: 7486 RVA: 0x00527BA8 File Offset: 0x00525DA8
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				bool flag = true;
				for (int i = 0; i < this._conditions.Length; i++)
				{
					flag &= this._conditions[i].IsValid(x, y);
				}
				if (flag)
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}

			// Token: 0x040017C7 RID: 6087
			private readonly GenCondition[] _conditions;
		}

		// Token: 0x020001AA RID: 426
		public class OnlyWalls : GenAction
		{
			// Token: 0x06001D3F RID: 7487 RVA: 0x00527BF1 File Offset: 0x00525DF1
			public OnlyWalls(params ushort[] types)
			{
				this._types = types;
			}

			// Token: 0x06001D40 RID: 7488 RVA: 0x00527C00 File Offset: 0x00525E00
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				for (int i = 0; i < this._types.Length; i++)
				{
					if (GenBase._tiles[x, y].wall == this._types[i])
					{
						return base.UnitApply(origin, x, y, args);
					}
				}
				return base.Fail();
			}

			// Token: 0x040017C8 RID: 6088
			private ushort[] _types;
		}

		// Token: 0x020001AB RID: 427
		public class OnlyTiles : GenAction
		{
			// Token: 0x06001D41 RID: 7489 RVA: 0x00527C4D File Offset: 0x00525E4D
			public OnlyTiles(params ushort[] types)
			{
				this._types = types;
			}

			// Token: 0x06001D42 RID: 7490 RVA: 0x00527C5C File Offset: 0x00525E5C
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (!GenBase._tiles[x, y].active())
				{
					return base.Fail();
				}
				for (int i = 0; i < this._types.Length; i++)
				{
					if (GenBase._tiles[x, y].type == this._types[i])
					{
						return base.UnitApply(origin, x, y, args);
					}
				}
				return base.Fail();
			}

			// Token: 0x040017C9 RID: 6089
			private ushort[] _types;
		}

		// Token: 0x020001AC RID: 428
		public class Checkerboard : GenAction
		{
			// Token: 0x06001D43 RID: 7491 RVA: 0x00527CC3 File Offset: 0x00525EC3
			public Checkerboard(int percentile)
			{
				this._percentile = percentile;
			}

			// Token: 0x06001D44 RID: 7492 RVA: 0x00527CD2 File Offset: 0x00525ED2
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (x % this._percentile == 0 && y % this._percentile == 0)
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}

			// Token: 0x040017CA RID: 6090
			private int _percentile;
		}

		// Token: 0x020001AD RID: 429
		public class IsTouching : GenAction
		{
			// Token: 0x06001D45 RID: 7493 RVA: 0x00527CFA File Offset: 0x00525EFA
			public IsTouching(bool useDiagonals, params ushort[] tileIds)
			{
				this._useDiagonals = useDiagonals;
				this._tileIds = tileIds;
			}

			// Token: 0x06001D46 RID: 7494 RVA: 0x00527D10 File Offset: 0x00525F10
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				int num = this._useDiagonals ? 16 : 8;
				for (int i = 0; i < num; i += 2)
				{
					Tile tile = GenBase._tiles[x + Modifiers.IsTouching.DIRECTIONS[i], y + Modifiers.IsTouching.DIRECTIONS[i + 1]];
					if (tile.active())
					{
						for (int j = 0; j < this._tileIds.Length; j++)
						{
							if (tile.type == this._tileIds[j])
							{
								return base.UnitApply(origin, x, y, args);
							}
						}
					}
				}
				return base.Fail();
			}

			// Token: 0x040017CB RID: 6091
			private static readonly int[] DIRECTIONS = new int[]
			{
				0,
				-1,
				1,
				0,
				-1,
				0,
				0,
				1,
				-1,
				-1,
				1,
				-1,
				-1,
				1,
				1,
				1
			};

			// Token: 0x040017CC RID: 6092
			private bool _useDiagonals;

			// Token: 0x040017CD RID: 6093
			private ushort[] _tileIds;
		}

		// Token: 0x020001AE RID: 430
		public class NotTouching : GenAction
		{
			// Token: 0x06001D48 RID: 7496 RVA: 0x00527DAC File Offset: 0x00525FAC
			public NotTouching(bool useDiagonals, params ushort[] tileIds)
			{
				this._useDiagonals = useDiagonals;
				this._tileIds = tileIds;
			}

			// Token: 0x06001D49 RID: 7497 RVA: 0x00527DC4 File Offset: 0x00525FC4
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				int num = this._useDiagonals ? 16 : 8;
				for (int i = 0; i < num; i += 2)
				{
					Tile tile = GenBase._tiles[x + Modifiers.NotTouching.DIRECTIONS[i], y + Modifiers.NotTouching.DIRECTIONS[i + 1]];
					if (tile.active())
					{
						for (int j = 0; j < this._tileIds.Length; j++)
						{
							if (tile.type == this._tileIds[j])
							{
								return base.Fail();
							}
						}
					}
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040017CE RID: 6094
			private static readonly int[] DIRECTIONS = new int[]
			{
				0,
				-1,
				1,
				0,
				-1,
				0,
				0,
				1,
				-1,
				-1,
				1,
				-1,
				-1,
				1,
				1,
				1
			};

			// Token: 0x040017CF RID: 6095
			private bool _useDiagonals;

			// Token: 0x040017D0 RID: 6096
			private ushort[] _tileIds;
		}

		// Token: 0x020001AF RID: 431
		public class IsTouchingAir : GenAction
		{
			// Token: 0x06001D4B RID: 7499 RVA: 0x00527E60 File Offset: 0x00526060
			public IsTouchingAir(bool useDiagonals = false)
			{
				this._useDiagonals = useDiagonals;
			}

			// Token: 0x06001D4C RID: 7500 RVA: 0x00527E70 File Offset: 0x00526070
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				int num = this._useDiagonals ? 16 : 8;
				for (int i = 0; i < num; i += 2)
				{
					if (!GenBase._tiles[x + Modifiers.IsTouchingAir.DIRECTIONS[i], y + Modifiers.IsTouchingAir.DIRECTIONS[i + 1]].active())
					{
						return base.UnitApply(origin, x, y, args);
					}
				}
				return base.Fail();
			}

			// Token: 0x040017D1 RID: 6097
			private static readonly int[] DIRECTIONS = new int[]
			{
				0,
				-1,
				1,
				0,
				-1,
				0,
				0,
				1,
				-1,
				-1,
				1,
				-1,
				-1,
				1,
				1,
				1
			};

			// Token: 0x040017D2 RID: 6098
			private bool _useDiagonals;
		}

		// Token: 0x020001B0 RID: 432
		public class SkipTiles : GenAction
		{
			// Token: 0x06001D4E RID: 7502 RVA: 0x00527EE7 File Offset: 0x005260E7
			public SkipTiles(params ushort[] types)
			{
				this._types = types;
			}

			// Token: 0x06001D4F RID: 7503 RVA: 0x00527EF8 File Offset: 0x005260F8
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (!GenBase._tiles[x, y].active())
				{
					return base.UnitApply(origin, x, y, args);
				}
				for (int i = 0; i < this._types.Length; i++)
				{
					if (GenBase._tiles[x, y].type == this._types[i])
					{
						return base.Fail();
					}
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040017D3 RID: 6099
			private ushort[] _types;
		}

		// Token: 0x020001B1 RID: 433
		public class HasLiquid : GenAction
		{
			// Token: 0x06001D50 RID: 7504 RVA: 0x00527F64 File Offset: 0x00526164
			public HasLiquid(int liquidLevel = -1, int liquidType = -1)
			{
				this._liquidType = liquidType;
				this._liquidLevel = liquidLevel;
			}

			// Token: 0x06001D51 RID: 7505 RVA: 0x00527F7C File Offset: 0x0052617C
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				Tile tile = GenBase._tiles[x, y];
				if ((this._liquidType == -1 || this._liquidType == (int)tile.liquidType()) && ((this._liquidLevel == -1 && tile.liquid != 0) || this._liquidLevel == (int)tile.liquid))
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}

			// Token: 0x040017D4 RID: 6100
			private int _liquidType;

			// Token: 0x040017D5 RID: 6101
			private int _liquidLevel;
		}

		// Token: 0x020001B2 RID: 434
		public class NoLiquid : GenAction
		{
			// Token: 0x06001D52 RID: 7506 RVA: 0x00527FDE File Offset: 0x005261DE
			public NoLiquid(int liquidType = -1)
			{
				this._liquidType = liquidType;
			}

			// Token: 0x06001D53 RID: 7507 RVA: 0x00527FF0 File Offset: 0x005261F0
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				Tile tile = GenBase._tiles[x, y];
				if (tile.liquid > 0 && (this._liquidType == -1 || this._liquidType == (int)tile.liquidType()))
				{
					return base.Fail();
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040017D6 RID: 6102
			private int _liquidType;
		}

		// Token: 0x020001B3 RID: 435
		public class SkipWalls : GenAction
		{
			// Token: 0x06001D54 RID: 7508 RVA: 0x0052803C File Offset: 0x0052623C
			public SkipWalls(params ushort[] types)
			{
				this._types = types;
			}

			// Token: 0x06001D55 RID: 7509 RVA: 0x0052804C File Offset: 0x0052624C
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				for (int i = 0; i < this._types.Length; i++)
				{
					if (GenBase._tiles[x, y].wall == this._types[i])
					{
						return base.Fail();
					}
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040017D7 RID: 6103
			private ushort[] _types;
		}

		// Token: 0x020001B4 RID: 436
		public class SkipUnbreakableWalledTiles : GenAction
		{
			// Token: 0x06001D56 RID: 7510 RVA: 0x00528099 File Offset: 0x00526299
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (GenBase._tiles[x, y].active() && GenBase._tiles[x, y].wall == 350)
				{
					return base.Fail();
				}
				return base.UnitApply(origin, x, y, args);
			}
		}

		// Token: 0x020001B5 RID: 437
		public class IsAboveHeight : GenAction
		{
			// Token: 0x06001D58 RID: 7512 RVA: 0x005280D8 File Offset: 0x005262D8
			public IsAboveHeight(int y, bool inclusive = false)
			{
				this._y = y;
				this._inclusive = inclusive;
			}

			// Token: 0x06001D59 RID: 7513 RVA: 0x005280EE File Offset: 0x005262EE
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (this._inclusive ? (y <= this._y) : (y < this._y))
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}

			// Token: 0x040017D8 RID: 6104
			private int _y;

			// Token: 0x040017D9 RID: 6105
			private bool _inclusive;
		}

		// Token: 0x020001B6 RID: 438
		public class IsBelowHeight : GenAction
		{
			// Token: 0x06001D5A RID: 7514 RVA: 0x00528123 File Offset: 0x00526323
			public IsBelowHeight(int y, bool inclusive = false)
			{
				this._y = y;
				this._inclusive = inclusive;
			}

			// Token: 0x06001D5B RID: 7515 RVA: 0x00528139 File Offset: 0x00526339
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (this._inclusive ? (y >= this._y) : (y > this._y))
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}

			// Token: 0x040017DA RID: 6106
			private int _y;

			// Token: 0x040017DB RID: 6107
			private bool _inclusive;
		}

		// Token: 0x020001B7 RID: 439
		public class IsEmpty : GenAction
		{
			// Token: 0x06001D5C RID: 7516 RVA: 0x0052816E File Offset: 0x0052636E
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (!GenBase._tiles[x, y].active())
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}
		}

		// Token: 0x020001B8 RID: 440
		public class IsSolid : GenAction
		{
			// Token: 0x06001D5E RID: 7518 RVA: 0x00528195 File Offset: 0x00526395
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (GenBase._tiles[x, y].active() && WorldGen.SolidOrSlopedTile(x, y, false))
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}
		}

		// Token: 0x020001B9 RID: 441
		public class IsNotSolid : GenAction
		{
			// Token: 0x06001D60 RID: 7520 RVA: 0x005281C6 File Offset: 0x005263C6
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (!GenBase._tiles[x, y].active() || !WorldGen.SolidOrSlopedTile(x, y, false))
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}
		}

		// Token: 0x020001BA RID: 442
		public class RectangleMask : GenAction
		{
			// Token: 0x06001D62 RID: 7522 RVA: 0x005281F7 File Offset: 0x005263F7
			public RectangleMask(int xMin, int xMax, int yMin, int yMax)
			{
				this._xMin = xMin;
				this._yMin = yMin;
				this._xMax = xMax;
				this._yMax = yMax;
			}

			// Token: 0x06001D63 RID: 7523 RVA: 0x0052821C File Offset: 0x0052641C
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (x >= this._xMin + origin.X && x <= this._xMax + origin.X && y >= this._yMin + origin.Y && y <= this._yMax + origin.Y)
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}

			// Token: 0x040017DC RID: 6108
			private int _xMin;

			// Token: 0x040017DD RID: 6109
			private int _yMin;

			// Token: 0x040017DE RID: 6110
			private int _xMax;

			// Token: 0x040017DF RID: 6111
			private int _yMax;
		}

		// Token: 0x020001BB RID: 443
		public class Offset : GenAction
		{
			// Token: 0x06001D64 RID: 7524 RVA: 0x0052827B File Offset: 0x0052647B
			public Offset(int x, int y)
			{
				this._xOffset = x;
				this._yOffset = y;
			}

			// Token: 0x06001D65 RID: 7525 RVA: 0x00528291 File Offset: 0x00526491
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				return base.UnitApply(origin, x + this._xOffset, y + this._yOffset, args);
			}

			// Token: 0x040017E0 RID: 6112
			private int _xOffset;

			// Token: 0x040017E1 RID: 6113
			private int _yOffset;
		}

		// Token: 0x020001BC RID: 444
		public class Dither : GenAction
		{
			// Token: 0x06001D66 RID: 7526 RVA: 0x005282AC File Offset: 0x005264AC
			public Dither(double failureChance = 0.5)
			{
				this._failureChance = failureChance;
			}

			// Token: 0x06001D67 RID: 7527 RVA: 0x005282BB File Offset: 0x005264BB
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (GenBase._random.NextDouble() >= this._failureChance)
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}

			// Token: 0x040017E2 RID: 6114
			private double _failureChance;
		}

		// Token: 0x020001BD RID: 445
		public class Flip : GenAction
		{
			// Token: 0x06001D68 RID: 7528 RVA: 0x005282E1 File Offset: 0x005264E1
			public Flip(bool flipX, bool flipY)
			{
				this._flipX = flipX;
				this._flipY = flipY;
			}

			// Token: 0x06001D69 RID: 7529 RVA: 0x005282F7 File Offset: 0x005264F7
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (this._flipX)
				{
					x = origin.X * 2 - x;
				}
				if (this._flipY)
				{
					y = origin.Y * 2 - y;
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040017E3 RID: 6115
			private bool _flipX;

			// Token: 0x040017E4 RID: 6116
			private bool _flipY;
		}
	}
}
