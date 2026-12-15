using System;
using Microsoft.Xna.Framework;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001C8 RID: 456
	public static class Searches
	{
		// Token: 0x06001D85 RID: 7557 RVA: 0x00528803 File Offset: 0x00526A03
		public static GenSearch Chain(GenSearch search, params GenCondition[] conditions)
		{
			return search.Conditions(conditions);
		}

		// Token: 0x020001C9 RID: 457
		public class Left : GenSearch
		{
			// Token: 0x06001D86 RID: 7558 RVA: 0x0052880C File Offset: 0x00526A0C
			public Left(int maxDistance)
			{
				this._maxDistance = maxDistance;
			}

			// Token: 0x06001D87 RID: 7559 RVA: 0x0052881C File Offset: 0x00526A1C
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

			// Token: 0x040017F3 RID: 6131
			private int _maxDistance;
		}

		// Token: 0x020001CA RID: 458
		public class Right : GenSearch
		{
			// Token: 0x06001D88 RID: 7560 RVA: 0x00528869 File Offset: 0x00526A69
			public Right(int maxDistance)
			{
				this._maxDistance = maxDistance;
			}

			// Token: 0x06001D89 RID: 7561 RVA: 0x00528878 File Offset: 0x00526A78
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

			// Token: 0x040017F4 RID: 6132
			private int _maxDistance;
		}

		// Token: 0x020001CB RID: 459
		public class Down : GenSearch
		{
			// Token: 0x06001D8A RID: 7562 RVA: 0x005288C5 File Offset: 0x00526AC5
			public Down(int maxDistance)
			{
				this._maxDistance = maxDistance;
			}

			// Token: 0x06001D8B RID: 7563 RVA: 0x005288D4 File Offset: 0x00526AD4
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

			// Token: 0x040017F5 RID: 6133
			private int _maxDistance;
		}

		// Token: 0x020001CC RID: 460
		public class Up : GenSearch
		{
			// Token: 0x06001D8C RID: 7564 RVA: 0x00528930 File Offset: 0x00526B30
			public Up(int maxDistance)
			{
				this._maxDistance = maxDistance;
			}

			// Token: 0x06001D8D RID: 7565 RVA: 0x00528940 File Offset: 0x00526B40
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

			// Token: 0x040017F6 RID: 6134
			private int _maxDistance;
		}

		// Token: 0x020001CD RID: 461
		public class Rectangle : GenSearch
		{
			// Token: 0x06001D8E RID: 7566 RVA: 0x0052898D File Offset: 0x00526B8D
			public Rectangle(int width, int height)
			{
				this._width = width;
				this._height = height;
			}

			// Token: 0x06001D8F RID: 7567 RVA: 0x005289A4 File Offset: 0x00526BA4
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

			// Token: 0x040017F7 RID: 6135
			private int _width;

			// Token: 0x040017F8 RID: 6136
			private int _height;
		}
	}
}
