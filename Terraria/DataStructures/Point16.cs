using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000AFB RID: 2811
	public struct Point16
	{
		// Token: 0x06005162 RID: 20834 RVA: 0x006F90E6 File Offset: 0x006F72E6
		public Point16(Point point)
		{
			this.X = (short)point.X;
			this.Y = (short)point.Y;
		}

		// Token: 0x06005163 RID: 20835 RVA: 0x006F9102 File Offset: 0x006F7302
		public Point16(int X, int Y)
		{
			this.X = (short)X;
			this.Y = (short)Y;
		}

		// Token: 0x06005164 RID: 20836 RVA: 0x006F9114 File Offset: 0x006F7314
		public Point16(short X, short Y)
		{
			this.X = X;
			this.Y = Y;
		}

		// Token: 0x06005165 RID: 20837 RVA: 0x006F9124 File Offset: 0x006F7324
		public static Point16 Max(int firstX, int firstY, int secondX, int secondY)
		{
			return new Point16((firstX > secondX) ? firstX : secondX, (firstY > secondY) ? firstY : secondY);
		}

		// Token: 0x06005166 RID: 20838 RVA: 0x006F913B File Offset: 0x006F733B
		public Point16 Max(int compareX, int compareY)
		{
			return new Point16(((int)this.X > compareX) ? ((int)this.X) : compareX, ((int)this.Y > compareY) ? ((int)this.Y) : compareY);
		}

		// Token: 0x06005167 RID: 20839 RVA: 0x006F9166 File Offset: 0x006F7366
		public Point16 Max(Point16 compareTo)
		{
			return new Point16((this.X > compareTo.X) ? this.X : compareTo.X, (this.Y > compareTo.Y) ? this.Y : compareTo.Y);
		}

		// Token: 0x06005168 RID: 20840 RVA: 0x006F91A5 File Offset: 0x006F73A5
		public static bool operator ==(Point16 first, Point16 second)
		{
			return first.X == second.X && first.Y == second.Y;
		}

		// Token: 0x06005169 RID: 20841 RVA: 0x006F91C5 File Offset: 0x006F73C5
		public static bool operator !=(Point16 first, Point16 second)
		{
			return first.X != second.X || first.Y != second.Y;
		}

		// Token: 0x0600516A RID: 20842 RVA: 0x006F91E8 File Offset: 0x006F73E8
		public override bool Equals(object obj)
		{
			Point16 point = (Point16)obj;
			return this.X == point.X && this.Y == point.Y;
		}

		// Token: 0x0600516B RID: 20843 RVA: 0x006F921B File Offset: 0x006F741B
		public override int GetHashCode()
		{
			return (int)this.X << 16 | (int)((ushort)this.Y);
		}

		// Token: 0x0600516C RID: 20844 RVA: 0x006F922E File Offset: 0x006F742E
		public override string ToString()
		{
			return string.Format("{{{0}, {1}}}", this.X, this.Y);
		}

		// Token: 0x0600516D RID: 20845 RVA: 0x006F9250 File Offset: 0x006F7450
		public static implicit operator Point(Point16 p)
		{
			return new Point((int)p.X, (int)p.Y);
		}

		// Token: 0x040078B4 RID: 30900
		public short X;

		// Token: 0x040078B5 RID: 30901
		public short Y;

		// Token: 0x040078B6 RID: 30902
		public static Point16 Zero = new Point16(0, 0);

		// Token: 0x040078B7 RID: 30903
		public static Point16 NegativeOne = new Point16(-1, -1);
	}
}
