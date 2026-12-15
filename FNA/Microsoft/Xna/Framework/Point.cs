using System;
using System.ComponentModel;
using System.Diagnostics;
using Microsoft.Xna.Framework.Design;

namespace Microsoft.Xna.Framework
{
	// Token: 0x02000030 RID: 48
	[TypeConverter(typeof(PointConverter))]
	[DebuggerDisplay("{DebugDisplayString,nq}")]
	[Serializable]
	public struct Point : IEquatable<Point>
	{
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x00018DAE File Offset: 0x00016FAE
		public static Point Zero
		{
			get
			{
				return Point.zeroPoint;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000CDA RID: 3290 RVA: 0x00018DB5 File Offset: 0x00016FB5
		internal string DebugDisplayString
		{
			get
			{
				return this.X.ToString() + " " + this.Y.ToString();
			}
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x00018DD7 File Offset: 0x00016FD7
		public Point(int x, int y)
		{
			this.X = x;
			this.Y = y;
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x00018DE7 File Offset: 0x00016FE7
		public bool Equals(Point other)
		{
			return this.X == other.X && this.Y == other.Y;
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x00018E07 File Offset: 0x00017007
		public override bool Equals(object obj)
		{
			return obj is Point && this.Equals((Point)obj);
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x00018E1F File Offset: 0x0001701F
		public override int GetHashCode()
		{
			return this.X ^ this.Y;
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x00018E30 File Offset: 0x00017030
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{X:",
				this.X.ToString(),
				" Y:",
				this.Y.ToString(),
				"}"
			});
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00018E7C File Offset: 0x0001707C
		public static Point operator +(Point value1, Point value2)
		{
			return new Point(value1.X + value2.X, value1.Y + value2.Y);
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x00018E9D File Offset: 0x0001709D
		public static Point operator -(Point value1, Point value2)
		{
			return new Point(value1.X - value2.X, value1.Y - value2.Y);
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x00018EBE File Offset: 0x000170BE
		public static Point operator *(Point value1, Point value2)
		{
			return new Point(value1.X * value2.X, value1.Y * value2.Y);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x00018EDF File Offset: 0x000170DF
		public static Point operator /(Point value1, Point value2)
		{
			return new Point(value1.X / value2.X, value1.Y / value2.Y);
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x00018F00 File Offset: 0x00017100
		public static bool operator ==(Point a, Point b)
		{
			return a.Equals(b);
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x00018F0A File Offset: 0x0001710A
		public static bool operator !=(Point a, Point b)
		{
			return !a.Equals(b);
		}

		// Token: 0x040005AF RID: 1455
		public int X;

		// Token: 0x040005B0 RID: 1456
		public int Y;

		// Token: 0x040005B1 RID: 1457
		private static Point zeroPoint;
	}
}
