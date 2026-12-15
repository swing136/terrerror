using System;
using Microsoft.Xna.Framework;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000167 RID: 359
	public static class Searches
	{
		// Token: 0x06001930 RID: 6448 RVA: 0x004F3FFB File Offset: 0x004F21FB
		public static GenSearch Chain(GenSearch search, params GenCondition[] conditions)
		{
			return search.Conditions(conditions);
		}

		// Token: 0x02000168 RID: 360
		public class Left : GenSearch
		{
			// Token: 0x06001931 RID: 6449 RVA: 0x004F4004 File Offset: 0x004F2204
			public Left(int maxDistance)
			{
				this._maxDistance = maxDistance;
			}

			// Token: 0x06001932 RID: 6450 RVA: 0x004F4014 File Offset: 0x004F2214
			public override Point Find(Point origin)
			{
				for (int i = 0; i < this._maxDistance; i++)
				{
					if (base.Check(origin.X - i, origin.Y))
					{
						return new Point(origin.X - i, origin.Y);
					}
				}
				return GenSearch.NOT_FOUND;
			}

			// Token: 0x04001513 RID: 5395
			private int _maxDistance;
		}

		// Token: 0x02000169 RID: 361
		public class Right : GenSearch
		{
			// Token: 0x06001933 RID: 6451 RVA: 0x004F4061 File Offset: 0x004F2261
			public Right(int maxDistance)
			{
				this._maxDistance = maxDistance;
			}

			// Token: 0x06001934 RID: 6452 RVA: 0x004F4070 File Offset: 0x004F2270
			public override Point Find(Point origin)
			{
				for (int i = 0; i < this._maxDistance; i++)
				{
					if (base.Check(origin.X + i, origin.Y))
					{
						return new Point(origin.X + i, origin.Y);
					}
				}
				return GenSearch.NOT_FOUND;
			}

			// Token: 0x04001514 RID: 5396
			private int _maxDistance;
		}

		// Token: 0x0200016A RID: 362
		public class Down : GenSearch
		{
			// Token: 0x06001935 RID: 6453 RVA: 0x004F40BD File Offset: 0x004F22BD
			public Down(int maxDistance)
			{
				this._maxDistance = maxDistance;
			}

			// Token: 0x06001936 RID: 6454 RVA: 0x004F40CC File Offset: 0x004F22CC
			public override Point Find(Point origin)
			{
				int num = 0;
				while (num < this._maxDistance && origin.Y + num < Main.maxTilesY)
				{
					if (base.Check(origin.X, origin.Y + num))
					{
						return new Point(origin.X, origin.Y + num);
					}
					num++;
				}
				return GenSearch.NOT_FOUND;
			}

			// Token: 0x04001515 RID: 5397
			private int _maxDistance;
		}

		// Token: 0x0200016B RID: 363
		public class Up : GenSearch
		{
			// Token: 0x06001937 RID: 6455 RVA: 0x004F4128 File Offset: 0x004F2328
			public Up(int maxDistance)
			{
				this._maxDistance = maxDistance;
			}

			// Token: 0x06001938 RID: 6456 RVA: 0x004F4138 File Offset: 0x004F2338
			public override Point Find(Point origin)
			{
				for (int i = 0; i < this._maxDistance; i++)
				{
					if (base.Check(origin.X, origin.Y - i))
					{
						return new Point(origin.X, origin.Y - i);
					}
				}
				return GenSearch.NOT_FOUND;
			}

			// Token: 0x04001516 RID: 5398
			private int _maxDistance;
		}

		// Token: 0x0200016C RID: 364
		public class Rectangle : GenSearch
		{
			// Token: 0x06001939 RID: 6457 RVA: 0x004F4185 File Offset: 0x004F2385
			public Rectangle(int width, int height)
			{
				this._width = width;
				this._height = height;
			}

			// Token: 0x0600193A RID: 6458 RVA: 0x004F419C File Offset: 0x004F239C
			public override Point Find(Point origin)
			{
				for (int i = 0; i < this._width; i++)
				{
					for (int j = 0; j < this._height; j++)
					{
						if (base.Check(origin.X + i, origin.Y + j))
						{
							return new Point(origin.X + i, origin.Y + j);
						}
					}
				}
				return GenSearch.NOT_FOUND;
			}

			// Token: 0x04001517 RID: 5399
			private int _width;

			// Token: 0x04001518 RID: 5400
			private int _height;
		}
	}
}
