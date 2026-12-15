using System;
using Microsoft.Xna.Framework;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x02000880 RID: 2176
	public class DungeonShapes
	{
		// Token: 0x02000881 RID: 2177
		public class CircleRoom : GenShape
		{
			// Token: 0x170004FC RID: 1276
			// (get) Token: 0x06004459 RID: 17497 RVA: 0x00652F6C File Offset: 0x0065116C
			public int VerticalRadius
			{
				get
				{
					return this._verticalRadius;
				}
			}

			// Token: 0x170004FD RID: 1277
			// (get) Token: 0x0600445A RID: 17498 RVA: 0x00652F74 File Offset: 0x00651174
			public int HorizontalRadius
			{
				get
				{
					return this._horizontalRadius;
				}
			}

			// Token: 0x0600445B RID: 17499 RVA: 0x00652F7C File Offset: 0x0065117C
			public CircleRoom(int radius)
			{
				this._verticalRadius = radius;
				this._horizontalRadius = radius;
			}

			// Token: 0x0600445C RID: 17500 RVA: 0x00652F92 File Offset: 0x00651192
			public CircleRoom(int horizontalRadius, int verticalRadius)
			{
				this._horizontalRadius = horizontalRadius;
				this._verticalRadius = verticalRadius;
			}

			// Token: 0x0600445D RID: 17501 RVA: 0x00652FA8 File Offset: 0x006511A8
			public void SetRadius(int radius)
			{
				this._verticalRadius = radius;
				this._horizontalRadius = radius;
			}

			// Token: 0x0600445E RID: 17502 RVA: 0x00652FB8 File Offset: 0x006511B8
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

			// Token: 0x04006FC3 RID: 28611
			private int _verticalRadius;

			// Token: 0x04006FC4 RID: 28612
			private int _horizontalRadius;
		}

		// Token: 0x02000882 RID: 2178
		public class MoundRoom : GenShape
		{
			// Token: 0x0600445F RID: 17503 RVA: 0x0065306C File Offset: 0x0065126C
			public MoundRoom(int halfWidth, int height)
			{
				this._halfWidth = halfWidth;
				this._height = height;
			}

			// Token: 0x06004460 RID: 17504 RVA: 0x00653084 File Offset: 0x00651284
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

			// Token: 0x04006FC5 RID: 28613
			private int _halfWidth;

			// Token: 0x04006FC6 RID: 28614
			private int _height;
		}

		// Token: 0x02000883 RID: 2179
		public class HourglassRoom : GenShape
		{
			// Token: 0x06004461 RID: 17505 RVA: 0x00653123 File Offset: 0x00651323
			public HourglassRoom(int width, int height, float percentileAddon)
			{
				this._width = width;
				this._height = height;
				this._percentileAddon = percentileAddon;
			}

			// Token: 0x06004462 RID: 17506 RVA: 0x00653140 File Offset: 0x00651340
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

			// Token: 0x04006FC7 RID: 28615
			private int _width;

			// Token: 0x04006FC8 RID: 28616
			private int _height;

			// Token: 0x04006FC9 RID: 28617
			private float _percentileAddon;
		}

		// Token: 0x02000884 RID: 2180
		public class QuadCircleRoom : GenShape
		{
			// Token: 0x170004FE RID: 1278
			// (get) Token: 0x06004463 RID: 17507 RVA: 0x0065320E File Offset: 0x0065140E
			public int Radius
			{
				get
				{
					return this._radius;
				}
			}

			// Token: 0x06004464 RID: 17508 RVA: 0x00653216 File Offset: 0x00651416
			public QuadCircleRoom(int radius, int distanceBetweenSpheres)
			{
				this._radius = radius;
				this._distanceBetweenSpheres = distanceBetweenSpheres;
			}

			// Token: 0x06004465 RID: 17509 RVA: 0x0065322C File Offset: 0x0065142C
			public void SetRadius(int radius)
			{
				this._radius = radius;
			}

			// Token: 0x06004466 RID: 17510 RVA: 0x00653238 File Offset: 0x00651438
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

			// Token: 0x04006FCA RID: 28618
			private int _radius;

			// Token: 0x04006FCB RID: 28619
			private int _distanceBetweenSpheres;
		}
	}
}
