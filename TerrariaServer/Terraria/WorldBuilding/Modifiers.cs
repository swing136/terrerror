using System;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000140 RID: 320
	public static class Modifiers
	{
		// Token: 0x02000141 RID: 321
		public class ShapeScale : GenAction
		{
			// Token: 0x060018CC RID: 6348 RVA: 0x004F2EDC File Offset: 0x004F10DC
			public ShapeScale(int scale)
			{
				this._scale = scale;
			}

			// Token: 0x060018CD RID: 6349 RVA: 0x004F2EEC File Offset: 0x004F10EC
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

			// Token: 0x040014D6 RID: 5334
			private int _scale;
		}

		// Token: 0x02000142 RID: 322
		public class Expand : GenAction
		{
			// Token: 0x060018CE RID: 6350 RVA: 0x004F2F5A File Offset: 0x004F115A
			public Expand(int expansion)
			{
				this._xExpansion = expansion;
				this._yExpansion = expansion;
			}

			// Token: 0x060018CF RID: 6351 RVA: 0x004F2F70 File Offset: 0x004F1170
			public Expand(int xExpansion, int yExpansion)
			{
				this._xExpansion = xExpansion;
				this._yExpansion = yExpansion;
			}

			// Token: 0x060018D0 RID: 6352 RVA: 0x004F2F88 File Offset: 0x004F1188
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

			// Token: 0x040014D7 RID: 5335
			private int _xExpansion;

			// Token: 0x040014D8 RID: 5336
			private int _yExpansion;
		}

		// Token: 0x02000143 RID: 323
		public class RadialDither : GenAction
		{
			// Token: 0x060018D1 RID: 6353 RVA: 0x004F2FDE File Offset: 0x004F11DE
			public RadialDither(double innerRadius, double outerRadius)
			{
				this._innerRadius = innerRadius;
				this._outerRadius = outerRadius;
			}

			// Token: 0x060018D2 RID: 6354 RVA: 0x004F2FF4 File Offset: 0x004F11F4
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

			// Token: 0x040014D9 RID: 5337
			private double _innerRadius;

			// Token: 0x040014DA RID: 5338
			private double _outerRadius;
		}

		// Token: 0x02000144 RID: 324
		public class Blotches : GenAction
		{
			// Token: 0x060018D3 RID: 6355 RVA: 0x004F3078 File Offset: 0x004F1278
			public Blotches(int scale = 2, double chance = 0.3)
			{
				this._minX = scale;
				this._minY = scale;
				this._maxX = scale;
				this._maxY = scale;
				this._chance = chance;
			}

			// Token: 0x060018D4 RID: 6356 RVA: 0x004F30A3 File Offset: 0x004F12A3
			public Blotches(int xScale, int yScale, double chance = 0.3)
			{
				this._minX = xScale;
				this._maxX = xScale;
				this._minY = yScale;
				this._maxY = yScale;
				this._chance = chance;
			}

			// Token: 0x060018D5 RID: 6357 RVA: 0x004F30CE File Offset: 0x004F12CE
			public Blotches(int leftScale, int upScale, int rightScale, int downScale, double chance = 0.3)
			{
				this._minX = leftScale;
				this._maxX = rightScale;
				this._minY = upScale;
				this._maxY = downScale;
				this._chance = chance;
			}

			// Token: 0x060018D6 RID: 6358 RVA: 0x004F30FC File Offset: 0x004F12FC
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

			// Token: 0x040014DB RID: 5339
			private int _minX;

			// Token: 0x040014DC RID: 5340
			private int _minY;

			// Token: 0x040014DD RID: 5341
			private int _maxX;

			// Token: 0x040014DE RID: 5342
			private int _maxY;

			// Token: 0x040014DF RID: 5343
			private double _chance;
		}

		// Token: 0x02000145 RID: 325
		public class InShape : GenAction
		{
			// Token: 0x060018D7 RID: 6359 RVA: 0x004F31BC File Offset: 0x004F13BC
			public InShape(ShapeData shapeData)
			{
				this._shapeData = shapeData;
			}

			// Token: 0x060018D8 RID: 6360 RVA: 0x004F31CB File Offset: 0x004F13CB
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (!this._shapeData.Contains(x - origin.X, y - origin.Y))
				{
					return base.Fail();
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014E0 RID: 5344
			private readonly ShapeData _shapeData;
		}

		// Token: 0x02000146 RID: 326
		public class NotInShape : GenAction
		{
			// Token: 0x060018D9 RID: 6361 RVA: 0x004F31FC File Offset: 0x004F13FC
			public NotInShape(ShapeData shapeData)
			{
				this._shapeData = shapeData;
			}

			// Token: 0x060018DA RID: 6362 RVA: 0x004F320B File Offset: 0x004F140B
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (this._shapeData.Contains(x - origin.X, y - origin.Y))
				{
					return base.Fail();
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014E1 RID: 5345
			private readonly ShapeData _shapeData;
		}

		// Token: 0x02000147 RID: 327
		public class Conditions : GenAction
		{
			// Token: 0x060018DB RID: 6363 RVA: 0x004F323C File Offset: 0x004F143C
			public Conditions(params GenCondition[] conditions)
			{
				this._conditions = conditions;
			}

			// Token: 0x060018DC RID: 6364 RVA: 0x004F324C File Offset: 0x004F144C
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

			// Token: 0x040014E2 RID: 5346
			private readonly GenCondition[] _conditions;
		}

		// Token: 0x02000148 RID: 328
		public class OnlyWalls : GenAction
		{
			// Token: 0x060018DD RID: 6365 RVA: 0x004F3295 File Offset: 0x004F1495
			public OnlyWalls(params ushort[] types)
			{
				this._types = types;
			}

			// Token: 0x060018DE RID: 6366 RVA: 0x004F32A4 File Offset: 0x004F14A4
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

			// Token: 0x040014E3 RID: 5347
			private ushort[] _types;
		}

		// Token: 0x02000149 RID: 329
		public class OnlyTiles : GenAction
		{
			// Token: 0x060018DF RID: 6367 RVA: 0x004F32F1 File Offset: 0x004F14F1
			public OnlyTiles(params ushort[] types)
			{
				this._types = types;
			}

			// Token: 0x060018E0 RID: 6368 RVA: 0x004F3300 File Offset: 0x004F1500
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

			// Token: 0x040014E4 RID: 5348
			private ushort[] _types;
		}

		// Token: 0x0200014A RID: 330
		public class Checkerboard : GenAction
		{
			// Token: 0x060018E1 RID: 6369 RVA: 0x004F3367 File Offset: 0x004F1567
			public Checkerboard(int percentile)
			{
				this._percentile = percentile;
			}

			// Token: 0x060018E2 RID: 6370 RVA: 0x004F3376 File Offset: 0x004F1576
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (x % this._percentile == 0 && y % this._percentile == 0)
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}

			// Token: 0x040014E5 RID: 5349
			private int _percentile;
		}

		// Token: 0x0200014B RID: 331
		public class IsTouching : GenAction
		{
			// Token: 0x060018E3 RID: 6371 RVA: 0x004F339E File Offset: 0x004F159E
			public IsTouching(bool useDiagonals, params ushort[] tileIds)
			{
				this._useDiagonals = useDiagonals;
				this._tileIds = tileIds;
			}

			// Token: 0x060018E4 RID: 6372 RVA: 0x004F33B4 File Offset: 0x004F15B4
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

			// Token: 0x040014E6 RID: 5350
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

			// Token: 0x040014E7 RID: 5351
			private bool _useDiagonals;

			// Token: 0x040014E8 RID: 5352
			private ushort[] _tileIds;
		}

		// Token: 0x0200014C RID: 332
		public class NotTouching : GenAction
		{
			// Token: 0x060018E6 RID: 6374 RVA: 0x004F3450 File Offset: 0x004F1650
			public NotTouching(bool useDiagonals, params ushort[] tileIds)
			{
				this._useDiagonals = useDiagonals;
				this._tileIds = tileIds;
			}

			// Token: 0x060018E7 RID: 6375 RVA: 0x004F3468 File Offset: 0x004F1668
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

			// Token: 0x040014E9 RID: 5353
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

			// Token: 0x040014EA RID: 5354
			private bool _useDiagonals;

			// Token: 0x040014EB RID: 5355
			private ushort[] _tileIds;
		}

		// Token: 0x0200014D RID: 333
		public class IsTouchingAir : GenAction
		{
			// Token: 0x060018E9 RID: 6377 RVA: 0x004F3504 File Offset: 0x004F1704
			public IsTouchingAir(bool useDiagonals = false)
			{
				this._useDiagonals = useDiagonals;
			}

			// Token: 0x060018EA RID: 6378 RVA: 0x004F3514 File Offset: 0x004F1714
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

			// Token: 0x040014EC RID: 5356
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

			// Token: 0x040014ED RID: 5357
			private bool _useDiagonals;
		}

		// Token: 0x0200014E RID: 334
		public class SkipTiles : GenAction
		{
			// Token: 0x060018EC RID: 6380 RVA: 0x004F358B File Offset: 0x004F178B
			public SkipTiles(params ushort[] types)
			{
				this._types = types;
			}

			// Token: 0x060018ED RID: 6381 RVA: 0x004F359C File Offset: 0x004F179C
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

			// Token: 0x040014EE RID: 5358
			private ushort[] _types;
		}

		// Token: 0x0200014F RID: 335
		public class HasLiquid : GenAction
		{
			// Token: 0x060018EE RID: 6382 RVA: 0x004F3608 File Offset: 0x004F1808
			public HasLiquid(int liquidLevel = -1, int liquidType = -1)
			{
				this._liquidType = liquidType;
				this._liquidLevel = liquidLevel;
			}

			// Token: 0x060018EF RID: 6383 RVA: 0x004F3620 File Offset: 0x004F1820
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				Tile tile = GenBase._tiles[x, y];
				if ((this._liquidType == -1 || this._liquidType == (int)tile.liquidType()) && ((this._liquidLevel == -1 && tile.liquid != 0) || this._liquidLevel == (int)tile.liquid))
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}

			// Token: 0x040014EF RID: 5359
			private int _liquidType;

			// Token: 0x040014F0 RID: 5360
			private int _liquidLevel;
		}

		// Token: 0x02000150 RID: 336
		public class NoLiquid : GenAction
		{
			// Token: 0x060018F0 RID: 6384 RVA: 0x004F3682 File Offset: 0x004F1882
			public NoLiquid(int liquidType = -1)
			{
				this._liquidType = liquidType;
			}

			// Token: 0x060018F1 RID: 6385 RVA: 0x004F3694 File Offset: 0x004F1894
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				Tile tile = GenBase._tiles[x, y];
				if (tile.liquid > 0 && (this._liquidType == -1 || this._liquidType == (int)tile.liquidType()))
				{
					return base.Fail();
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014F1 RID: 5361
			private int _liquidType;
		}

		// Token: 0x02000151 RID: 337
		public class SkipWalls : GenAction
		{
			// Token: 0x060018F2 RID: 6386 RVA: 0x004F36E0 File Offset: 0x004F18E0
			public SkipWalls(params ushort[] types)
			{
				this._types = types;
			}

			// Token: 0x060018F3 RID: 6387 RVA: 0x004F36F0 File Offset: 0x004F18F0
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

			// Token: 0x040014F2 RID: 5362
			private ushort[] _types;
		}

		// Token: 0x02000152 RID: 338
		public class SkipUnbreakableWalledTiles : GenAction
		{
			// Token: 0x060018F4 RID: 6388 RVA: 0x004F373D File Offset: 0x004F193D
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (GenBase._tiles[x, y].active() && GenBase._tiles[x, y].wall == 350)
				{
					return base.Fail();
				}
				return base.UnitApply(origin, x, y, args);
			}
		}

		// Token: 0x02000153 RID: 339
		public class IsAboveHeight : GenAction
		{
			// Token: 0x060018F6 RID: 6390 RVA: 0x004F377C File Offset: 0x004F197C
			public IsAboveHeight(int y, bool inclusive = false)
			{
				this._y = y;
				this._inclusive = inclusive;
			}

			// Token: 0x060018F7 RID: 6391 RVA: 0x004F3792 File Offset: 0x004F1992
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (this._inclusive ? (y <= this._y) : (y < this._y))
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}

			// Token: 0x040014F3 RID: 5363
			private int _y;

			// Token: 0x040014F4 RID: 5364
			private bool _inclusive;
		}

		// Token: 0x02000154 RID: 340
		public class IsBelowHeight : GenAction
		{
			// Token: 0x060018F8 RID: 6392 RVA: 0x004F37C7 File Offset: 0x004F19C7
			public IsBelowHeight(int y, bool inclusive = false)
			{
				this._y = y;
				this._inclusive = inclusive;
			}

			// Token: 0x060018F9 RID: 6393 RVA: 0x004F37DD File Offset: 0x004F19DD
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (this._inclusive ? (y >= this._y) : (y > this._y))
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}

			// Token: 0x040014F5 RID: 5365
			private int _y;

			// Token: 0x040014F6 RID: 5366
			private bool _inclusive;
		}

		// Token: 0x02000155 RID: 341
		public class IsEmpty : GenAction
		{
			// Token: 0x060018FA RID: 6394 RVA: 0x004F3812 File Offset: 0x004F1A12
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (!GenBase._tiles[x, y].active())
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}
		}

		// Token: 0x02000156 RID: 342
		public class IsSolid : GenAction
		{
			// Token: 0x060018FC RID: 6396 RVA: 0x004F3839 File Offset: 0x004F1A39
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (GenBase._tiles[x, y].active() && WorldGen.SolidOrSlopedTile(x, y, false))
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}
		}

		// Token: 0x02000157 RID: 343
		public class IsNotSolid : GenAction
		{
			// Token: 0x060018FE RID: 6398 RVA: 0x004F386A File Offset: 0x004F1A6A
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (!GenBase._tiles[x, y].active() || !WorldGen.SolidOrSlopedTile(x, y, false))
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}
		}

		// Token: 0x02000158 RID: 344
		public class RectangleMask : GenAction
		{
			// Token: 0x06001900 RID: 6400 RVA: 0x004F389B File Offset: 0x004F1A9B
			public RectangleMask(int xMin, int xMax, int yMin, int yMax)
			{
				this._xMin = xMin;
				this._yMin = yMin;
				this._xMax = xMax;
				this._yMax = yMax;
			}

			// Token: 0x06001901 RID: 6401 RVA: 0x004F38C0 File Offset: 0x004F1AC0
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (x >= this._xMin + origin.X && x <= this._xMax + origin.X && y >= this._yMin + origin.Y && y <= this._yMax + origin.Y)
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}

			// Token: 0x040014F7 RID: 5367
			private int _xMin;

			// Token: 0x040014F8 RID: 5368
			private int _yMin;

			// Token: 0x040014F9 RID: 5369
			private int _xMax;

			// Token: 0x040014FA RID: 5370
			private int _yMax;
		}

		// Token: 0x02000159 RID: 345
		public class Offset : GenAction
		{
			// Token: 0x06001902 RID: 6402 RVA: 0x004F391F File Offset: 0x004F1B1F
			public Offset(int x, int y)
			{
				this._xOffset = x;
				this._yOffset = y;
			}

			// Token: 0x06001903 RID: 6403 RVA: 0x004F3935 File Offset: 0x004F1B35
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				return base.UnitApply(origin, x + this._xOffset, y + this._yOffset, args);
			}

			// Token: 0x040014FB RID: 5371
			private int _xOffset;

			// Token: 0x040014FC RID: 5372
			private int _yOffset;
		}

		// Token: 0x0200015A RID: 346
		public class Dither : GenAction
		{
			// Token: 0x06001904 RID: 6404 RVA: 0x004F3950 File Offset: 0x004F1B50
			public Dither(double failureChance = 0.5)
			{
				this._failureChance = failureChance;
			}

			// Token: 0x06001905 RID: 6405 RVA: 0x004F395F File Offset: 0x004F1B5F
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (GenBase._random.NextDouble() >= this._failureChance)
				{
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}

			// Token: 0x040014FD RID: 5373
			private double _failureChance;
		}

		// Token: 0x0200015B RID: 347
		public class Flip : GenAction
		{
			// Token: 0x06001906 RID: 6406 RVA: 0x004F3985 File Offset: 0x004F1B85
			public Flip(bool flipX, bool flipY)
			{
				this._flipX = flipX;
				this._flipY = flipY;
			}

			// Token: 0x06001907 RID: 6407 RVA: 0x004F399B File Offset: 0x004F1B9B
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

			// Token: 0x040014FE RID: 5374
			private bool _flipX;

			// Token: 0x040014FF RID: 5375
			private bool _flipY;
		}
	}
}
