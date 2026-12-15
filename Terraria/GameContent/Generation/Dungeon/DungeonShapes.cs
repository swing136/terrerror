using System;
using Microsoft.Xna.Framework;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x02000985 RID: 2437
	public class DungeonShapes
	{
		// Token: 0x02000986 RID: 2438
		public class CircleRoom : GenShape
		{
			// Token: 0x1700054C RID: 1356
			// (get) Token: 0x06004A61 RID: 19041 RVA: 0x006A1938 File Offset: 0x0069FB38
			public int VerticalRadius
			{
				get
				{
					return this._verticalRadius;
				}
			}

			// Token: 0x1700054D RID: 1357
			// (get) Token: 0x06004A62 RID: 19042 RVA: 0x006A1940 File Offset: 0x0069FB40
			public int HorizontalRadius
			{
				get
				{
					return this._horizontalRadius;
				}
			}

			// Token: 0x06004A63 RID: 19043 RVA: 0x006A1948 File Offset: 0x0069FB48
			public CircleRoom(int radius)
			{
				this._verticalRadius = radius;
				this._horizontalRadius = radius;
			}

			// Token: 0x06004A64 RID: 19044 RVA: 0x006A195E File Offset: 0x0069FB5E
			public CircleRoom(int horizontalRadius, int verticalRadius)
			{
				this._horizontalRadius = horizontalRadius;
				this._verticalRadius = verticalRadius;
			}

			// Token: 0x06004A65 RID: 19045 RVA: 0x006A1974 File Offset: 0x0069FB74
			public void SetRadius(int radius)
			{
				this._verticalRadius = radius;
				this._horizontalRadius = radius;
			}

			// Token: 0x06004A66 RID: 19046 RVA: 0x006A1984 File Offset: 0x0069FB84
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

			// Token: 0x040073D8 RID: 29656
			private int _verticalRadius;

			// Token: 0x040073D9 RID: 29657
			private int _horizontalRadius;
		}

		// Token: 0x02000987 RID: 2439
		public class MoundRoom : GenShape
		{
			// Token: 0x06004A67 RID: 19047 RVA: 0x006A1A38 File Offset: 0x0069FC38
			public MoundRoom(int halfWidth, int height)
			{
				this._halfWidth = halfWidth;
				this._height = height;
			}

			// Token: 0x06004A68 RID: 19048 RVA: 0x006A1A50 File Offset: 0x0069FC50
			public override bool Perform(Point origin, GenAction action)
			{
				int height = this._height;
				float num = (float)this._halfWidth;
				int num2 = this._height / 2;
				for (int i = -this._halfWidth; i <= this._halfWidth; i++)
				{
					int num3 = Math.Min(this._height, (int)(-((float)(this._height + 1) / (num * num)) * ((float)i + num) * ((float)i - num)));
					for (int j = 0; j < num3; j++)
					{
						if (!base.UnitApply(action, origin, i + origin.X, origin.Y - j + num2, new object[0]) && this._quitOnFail)
						{
							return false;
						}
					}
				}
				return true;
			}

			// Token: 0x040073DA RID: 29658
			private int _halfWidth;

			// Token: 0x040073DB RID: 29659
			private int _height;
		}

		// Token: 0x02000988 RID: 2440
		public class HourglassRoom : GenShape
		{
			// Token: 0x06004A69 RID: 19049 RVA: 0x006A1AEF File Offset: 0x0069FCEF
			public HourglassRoom(int width, int height, float percentileAddon)
			{
				this._width = width;
				this._height = height;
				this._percentileAddon = percentileAddon;
			}

			// Token: 0x06004A6A RID: 19050 RVA: 0x006A1B0C File Offset: 0x0069FD0C
			public override bool Perform(Point origin, GenAction action)
			{
				int num = this._height / 2;
				for (int i = -num; i <= num; i++)
				{
					int y = origin.Y + i;
					float percent = ((float)i + (float)num) / (float)this._height;
					float num2 = Math.Max(0f, Math.Min(1f, Utils.MultiLerp(Utils.WrappedLerp(0f, 1f, percent), new float[]
					{
						1f,
						1f,
						0.75f,
						0.65f,
						0.45f,
						0.4f,
						0.35f,
						0.35f
					}) + this._percentileAddon));
					int num3 = (int)((float)this._width * num2) / 2;
					for (int j = -num3; j <= num3; j++)
					{
						int x = origin.X + j;
						if (!base.UnitApply(action, origin, x, y, new object[0]) && this._quitOnFail)
						{
							return false;
						}
					}
				}
				return true;
			}

			// Token: 0x040073DC RID: 29660
			private int _width;

			// Token: 0x040073DD RID: 29661
			private int _height;

			// Token: 0x040073DE RID: 29662
			private float _percentileAddon;
		}

		// Token: 0x02000989 RID: 2441
		public class QuadCircleRoom : GenShape
		{
			// Token: 0x1700054E RID: 1358
			// (get) Token: 0x06004A6B RID: 19051 RVA: 0x006A1BDA File Offset: 0x0069FDDA
			public int Radius
			{
				get
				{
					return this._radius;
				}
			}

			// Token: 0x06004A6C RID: 19052 RVA: 0x006A1BE2 File Offset: 0x0069FDE2
			public QuadCircleRoom(int radius, int distanceBetweenSpheres)
			{
				this._radius = radius;
				this._distanceBetweenSpheres = distanceBetweenSpheres;
			}

			// Token: 0x06004A6D RID: 19053 RVA: 0x006A1BF8 File Offset: 0x0069FDF8
			public void SetRadius(int radius)
			{
				this._radius = radius;
			}

			// Token: 0x06004A6E RID: 19054 RVA: 0x006A1C04 File Offset: 0x0069FE04
			public override bool Perform(Point origin, GenAction action)
			{
				int num = (this._radius + 1) * (this._radius + 1);
				int num2 = 3;
				for (int i = 0; i < 5; i++)
				{
					Point point;
					switch (i)
					{
					default:
						point = new Vector2((float)origin.X, (float)(origin.Y - this._distanceBetweenSpheres + num2)).ToPoint();
						break;
					case 1:
						point = new Vector2((float)origin.X, (float)(origin.Y + this._distanceBetweenSpheres - num2)).ToPoint();
						break;
					case 2:
						point = new Vector2((float)(origin.X - this._distanceBetweenSpheres + num2), (float)origin.Y).ToPoint();
						break;
					case 3:
						point = new Vector2((float)(origin.X + this._distanceBetweenSpheres - num2), (float)origin.Y).ToPoint();
						break;
					case 4:
						point = origin;
						break;
					}
					for (int j = point.Y - this._radius; j <= point.Y + this._radius; j++)
					{
						double num3 = (double)this._radius / (double)this._radius * (double)(j - point.Y);
						int num4 = Math.Min(this._radius, (int)Math.Sqrt((double)num - num3 * num3));
						for (int k = point.X - num4; k <= point.X + num4; k++)
						{
							if (!base.UnitApply(action, origin, k, j, new object[0]) && this._quitOnFail)
							{
								return false;
							}
						}
					}
				}
				return true;
			}

			// Token: 0x040073DF RID: 29663
			private int _radius;

			// Token: 0x040073E0 RID: 29664
			private int _distanceBetweenSpheres;
		}
	}
}
