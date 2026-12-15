using System;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200016F RID: 367
	public static class Shapes
	{
		// Token: 0x02000170 RID: 368
		public class Circle : GenShape
		{
			// Token: 0x06001941 RID: 6465 RVA: 0x004F425C File Offset: 0x004F245C
			public Circle(int radius)
			{
				this._verticalRadius = radius;
				this._horizontalRadius = radius;
			}

			// Token: 0x06001942 RID: 6466 RVA: 0x004F4272 File Offset: 0x004F2472
			public Circle(int horizontalRadius, int verticalRadius)
			{
				this._horizontalRadius = horizontalRadius;
				this._verticalRadius = verticalRadius;
			}

			// Token: 0x06001943 RID: 6467 RVA: 0x004F4288 File Offset: 0x004F2488
			public void SetRadius(int radius)
			{
				this._verticalRadius = radius;
				this._horizontalRadius = radius;
			}

			// Token: 0x06001944 RID: 6468 RVA: 0x004F4298 File Offset: 0x004F2498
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

			// Token: 0x0400151D RID: 5405
			private int _verticalRadius;

			// Token: 0x0400151E RID: 5406
			private int _horizontalRadius;
		}

		// Token: 0x02000171 RID: 369
		public class HalfCircle : GenShape
		{
			// Token: 0x06001945 RID: 6469 RVA: 0x004F434C File Offset: 0x004F254C
			public HalfCircle(int radius, bool bottomHalf = false)
			{
				this._radius = radius;
				this._bottomHalf = bottomHalf;
			}

			// Token: 0x06001946 RID: 6470 RVA: 0x004F4364 File Offset: 0x004F2564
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

			// Token: 0x0400151F RID: 5407
			private int _radius;

			// Token: 0x04001520 RID: 5408
			private bool _bottomHalf;
		}

		// Token: 0x02000172 RID: 370
		public class Slime : GenShape
		{
			// Token: 0x06001947 RID: 6471 RVA: 0x004F443D File Offset: 0x004F263D
			public Slime(int radius)
			{
				this._radius = radius;
				this._xScale = 1.0;
				this._yScale = 1.0;
			}

			// Token: 0x06001948 RID: 6472 RVA: 0x004F446A File Offset: 0x004F266A
			public Slime(int radius, double xScale, double yScale)
			{
				this._radius = radius;
				this._xScale = xScale;
				this._yScale = yScale;
			}

			// Token: 0x06001949 RID: 6473 RVA: 0x004F4488 File Offset: 0x004F2688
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

			// Token: 0x04001521 RID: 5409
			private int _radius;

			// Token: 0x04001522 RID: 5410
			private double _xScale;

			// Token: 0x04001523 RID: 5411
			private double _yScale;
		}

		// Token: 0x02000173 RID: 371
		public class Rectangle : GenShape
		{
			// Token: 0x0600194A RID: 6474 RVA: 0x004F4606 File Offset: 0x004F2806
			public Rectangle(Microsoft.Xna.Framework.Rectangle area)
			{
				this._area = area;
			}

			// Token: 0x0600194B RID: 6475 RVA: 0x004F4615 File Offset: 0x004F2815
			public Rectangle(int width, int height)
			{
				this._area = new Microsoft.Xna.Framework.Rectangle(0, 0, width, height);
			}

			// Token: 0x0600194C RID: 6476 RVA: 0x004F462C File Offset: 0x004F282C
			public void SetArea(Microsoft.Xna.Framework.Rectangle area)
			{
				this._area = area;
			}

			// Token: 0x0600194D RID: 6477 RVA: 0x004F4638 File Offset: 0x004F2838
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

			// Token: 0x04001524 RID: 5412
			private Microsoft.Xna.Framework.Rectangle _area;
		}

		// Token: 0x02000174 RID: 372
		public class Tail : GenShape
		{
			// Token: 0x0600194E RID: 6478 RVA: 0x004F46BE File Offset: 0x004F28BE
			public Tail(double width, Vector2D endOffset)
			{
				this._width = width * 16.0;
				this._endOffset = endOffset * 16.0;
			}

			// Token: 0x0600194F RID: 6479 RVA: 0x004F46EC File Offset: 0x004F28EC
			public override bool Perform(Point origin, GenAction action)
			{
				Vector2D vector2D = new Vector2D((double)(origin.X << 4), (double)(origin.Y << 4));
				return Utils.PlotTileTale(vector2D, vector2D + this._endOffset, this._width, (int x, int y) => this.UnitApply(action, origin, x, y, new object[0]) || !this._quitOnFail);
			}

			// Token: 0x04001525 RID: 5413
			private double _width;

			// Token: 0x04001526 RID: 5414
			private Vector2D _endOffset;
		}

		// Token: 0x02000176 RID: 374
		public class Mound : GenShape
		{
			// Token: 0x06001952 RID: 6482 RVA: 0x004F478B File Offset: 0x004F298B
			public Mound(int halfWidth, int height)
			{
				this._halfWidth = halfWidth;
				this._height = height;
			}

			// Token: 0x06001953 RID: 6483 RVA: 0x004F47A4 File Offset: 0x004F29A4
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

			// Token: 0x0400152A RID: 5418
			private int _halfWidth;

			// Token: 0x0400152B RID: 5419
			private int _height;
		}
	}
}
