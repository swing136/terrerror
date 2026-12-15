using System;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001D5 RID: 469
	public static class Shapes
	{
		// Token: 0x020001D6 RID: 470
		public class Circle : GenShape
		{
			// Token: 0x06001DB5 RID: 7605 RVA: 0x00528D75 File Offset: 0x00526F75
			public Circle(int radius)
			{
				this._verticalRadius = radius;
				this._horizontalRadius = radius;
			}

			// Token: 0x06001DB6 RID: 7606 RVA: 0x00528D8B File Offset: 0x00526F8B
			public Circle(int horizontalRadius, int verticalRadius)
			{
				this._horizontalRadius = horizontalRadius;
				this._verticalRadius = verticalRadius;
			}

			// Token: 0x06001DB7 RID: 7607 RVA: 0x00528DA1 File Offset: 0x00526FA1
			public void SetRadius(int radius)
			{
				this._verticalRadius = radius;
				this._horizontalRadius = radius;
			}

			// Token: 0x06001DB8 RID: 7608 RVA: 0x00528DB4 File Offset: 0x00526FB4
			public override bool Perform(Point origin, GenAction action)
			{
				int num = (this._horizontalRadius + 1) * (this._horizontalRadius + 1);
				for (int i = origin.Y - this._verticalRadius; i <= origin.Y + this._verticalRadius; i++)
				{
					double num2 = (double)this._horizontalRadius / (double)this._verticalRadius * (double)(i - origin.Y);
					int num3 = Math.Min(this._horizontalRadius, (int)Math.Sqrt((double)num - num2 * num2));
					for (int j = origin.X - num3; j <= origin.X + num3; j++)
					{
						if (!base.UnitApply(action, origin, j, i, new object[0]) && this._quitOnFail)
						{
							return false;
						}
					}
				}
				return true;
			}

			// Token: 0x04001891 RID: 6289
			private int _verticalRadius;

			// Token: 0x04001892 RID: 6290
			private int _horizontalRadius;
		}

		// Token: 0x020001D7 RID: 471
		public class HalfCircle : GenShape
		{
			// Token: 0x06001DB9 RID: 7609 RVA: 0x00528E68 File Offset: 0x00527068
			public HalfCircle(int radius, bool bottomHalf = false)
			{
				this._radius = radius;
				this._bottomHalf = bottomHalf;
			}

			// Token: 0x06001DBA RID: 7610 RVA: 0x00528E80 File Offset: 0x00527080
			public override bool Perform(Point origin, GenAction action)
			{
				int num = (this._radius + 1) * (this._radius + 1);
				int num2 = origin.Y - this._radius;
				int num3 = origin.Y;
				int num4 = 0;
				if (this._bottomHalf)
				{
					num2 = origin.Y;
					num3 = origin.Y + this._radius;
					num4 = -this._radius;
				}
				for (int i = num2; i <= num3; i++)
				{
					int num5 = Math.Min(this._radius, (int)Math.Sqrt((double)(num - (i - origin.Y) * (i - origin.Y))));
					int y = i + num4;
					for (int j = origin.X - num5; j <= origin.X + num5; j++)
					{
						if (!base.UnitApply(action, origin, j, y, new object[0]) && this._quitOnFail)
						{
							return false;
						}
					}
				}
				return true;
			}

			// Token: 0x04001893 RID: 6291
			private int _radius;

			// Token: 0x04001894 RID: 6292
			private bool _bottomHalf;
		}

		// Token: 0x020001D8 RID: 472
		public class Slime : GenShape
		{
			// Token: 0x06001DBB RID: 7611 RVA: 0x00528F59 File Offset: 0x00527159
			public Slime(int radius)
			{
				this._radius = radius;
				this._xScale = 1.0;
				this._yScale = 1.0;
			}

			// Token: 0x06001DBC RID: 7612 RVA: 0x00528F86 File Offset: 0x00527186
			public Slime(int radius, double xScale, double yScale)
			{
				this._radius = radius;
				this._xScale = xScale;
				this._yScale = yScale;
			}

			// Token: 0x06001DBD RID: 7613 RVA: 0x00528FA4 File Offset: 0x005271A4
			public override bool Perform(Point origin, GenAction action)
			{
				double num = (double)this._radius;
				int num2 = (this._radius + 1) * (this._radius + 1);
				for (int i = origin.Y - (int)(num * this._yScale); i <= origin.Y; i++)
				{
					double num3 = (double)(i - origin.Y) / this._yScale;
					int num4 = (int)Math.Min((double)this._radius * this._xScale, this._xScale * Math.Sqrt((double)num2 - num3 * num3));
					for (int j = origin.X - num4; j <= origin.X + num4; j++)
					{
						if (!base.UnitApply(action, origin, j, i, new object[0]) && this._quitOnFail)
						{
							return false;
						}
					}
				}
				for (int k = origin.Y + 1; k <= origin.Y + (int)(num * this._yScale * 0.5) - 1; k++)
				{
					double num5 = (double)(k - origin.Y) * (2.0 / this._yScale);
					int num6 = (int)Math.Min((double)this._radius * this._xScale, this._xScale * Math.Sqrt((double)num2 - num5 * num5));
					for (int l = origin.X - num6; l <= origin.X + num6; l++)
					{
						if (!base.UnitApply(action, origin, l, k, new object[0]) && this._quitOnFail)
						{
							return false;
						}
					}
				}
				return true;
			}

			// Token: 0x04001895 RID: 6293
			private int _radius;

			// Token: 0x04001896 RID: 6294
			private double _xScale;

			// Token: 0x04001897 RID: 6295
			private double _yScale;
		}

		// Token: 0x020001D9 RID: 473
		public class Rectangle : GenShape
		{
			// Token: 0x06001DBE RID: 7614 RVA: 0x00529122 File Offset: 0x00527322
			public Rectangle(Microsoft.Xna.Framework.Rectangle area)
			{
				this._area = area;
			}

			// Token: 0x06001DBF RID: 7615 RVA: 0x00529131 File Offset: 0x00527331
			public Rectangle(int width, int height)
			{
				this._area = new Microsoft.Xna.Framework.Rectangle(0, 0, width, height);
			}

			// Token: 0x06001DC0 RID: 7616 RVA: 0x00529148 File Offset: 0x00527348
			public void SetArea(Microsoft.Xna.Framework.Rectangle area)
			{
				this._area = area;
			}

			// Token: 0x06001DC1 RID: 7617 RVA: 0x00529154 File Offset: 0x00527354
			public override bool Perform(Point origin, GenAction action)
			{
				for (int i = origin.X + this._area.Left; i < origin.X + this._area.Right; i++)
				{
					for (int j = origin.Y + this._area.Top; j < origin.Y + this._area.Bottom; j++)
					{
						if (!base.UnitApply(action, origin, i, j, new object[0]) && this._quitOnFail)
						{
							return false;
						}
					}
				}
				return true;
			}

			// Token: 0x04001898 RID: 6296
			private Microsoft.Xna.Framework.Rectangle _area;
		}

		// Token: 0x020001DA RID: 474
		public class Tail : GenShape
		{
			// Token: 0x06001DC2 RID: 7618 RVA: 0x005291DA File Offset: 0x005273DA
			public Tail(double width, Vector2D endOffset)
			{
				this._width = width * 16.0;
				this._endOffset = endOffset * 16.0;
			}

			// Token: 0x06001DC3 RID: 7619 RVA: 0x00529208 File Offset: 0x00527408
			public override bool Perform(Point origin, GenAction action)
			{
				Vector2D vector2D = new Vector2D((double)(origin.X << 4), (double)(origin.Y << 4));
				return Utils.PlotTileTale(vector2D, vector2D + this._endOffset, this._width, (int x, int y) => this.UnitApply(action, origin, x, y, new object[0]) || !this._quitOnFail);
			}

			// Token: 0x04001899 RID: 6297
			private double _width;

			// Token: 0x0400189A RID: 6298
			private Vector2D _endOffset;
		}

		// Token: 0x020001DC RID: 476
		public class Mound : GenShape
		{
			// Token: 0x06001DC6 RID: 7622 RVA: 0x005292A7 File Offset: 0x005274A7
			public Mound(int halfWidth, int height)
			{
				this._halfWidth = halfWidth;
				this._height = height;
			}

			// Token: 0x06001DC7 RID: 7623 RVA: 0x005292C0 File Offset: 0x005274C0
			public override bool Perform(Point origin, GenAction action)
			{
				int height = this._height;
				double num = (double)this._halfWidth;
				for (int i = -this._halfWidth; i <= this._halfWidth; i++)
				{
					int num2 = Math.Min(this._height, (int)(-((double)(this._height + 1) / (num * num)) * ((double)i + num) * ((double)i - num)));
					for (int j = 0; j < num2; j++)
					{
						if (!base.UnitApply(action, origin, i + origin.X, origin.Y - j, new object[0]) && this._quitOnFail)
						{
							return false;
						}
					}
				}
				return true;
			}

			// Token: 0x0400189E RID: 6302
			private int _halfWidth;

			// Token: 0x0400189F RID: 6303
			private int _height;
		}
	}
}
