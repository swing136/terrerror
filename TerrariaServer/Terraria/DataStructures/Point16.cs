using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000AF2 RID: 2802
	public struct Point16
	{
		// Token: 0x060050FF RID: 20735 RVA: 0x006F652A File Offset: 0x006F472A
		public Point16(Point point)
		{
			this.X = (short)point.X;
			this.Y = (short)point.Y;
		}

		// Token: 0x06005100 RID: 20736 RVA: 0x006F6546 File Offset: 0x006F4746
		public Point16(int X, int Y)
		{
			this.X = (short)X;
			this.Y = (short)Y;
		}

		// Token: 0x06005101 RID: 20737 RVA: 0x006F6558 File Offset: 0x006F4758
		public Point16(short X, short Y)
		{
			this.X = X;
			this.Y = Y;
		}

		// Token: 0x06005102 RID: 20738 RVA: 0x006F6568 File Offset: 0x006F4768
		public static Point16 Max(int firstX, int firstY, int secondX, int secondY)
		{
			return new Point16((firstX > secondX) ? firstX : secondX, (firstY > secondY) ? firstY : secondY);
		}

		// Token: 0x06005103 RID: 20739 RVA: 0x006F657F File Offset: 0x006F477F
		public Point16 Max(int compareX, int compareY)
		{
			return new Point16(((int)this.X > compareX) ? ((int)this.X) : compareX, ((int)this.Y > compareY) ? ((int)this.Y) : compareY);
		}

		// Token: 0x06005104 RID: 20740 RVA: 0x006F65AA File Offset: 0x006F47AA
		public Point16 Max(Point16 compareTo)
		{
			return new Point16((this.X > compareTo.X) ? this.X : compareTo.X, (this.Y > compareTo.Y) ? this.Y : compareTo.Y);
		}

		// Token: 0x06005105 RID: 20741 RVA: 0x006F65E9 File Offset: 0x006F47E9
		public static bool operator ==(Point16 first, Point16 second)
		{
			return first.X == second.X && first.Y == second.Y;
		}

		// Token: 0x06005106 RID: 20742 RVA: 0x006F6609 File Offset: 0x006F4809
		public static bool operator !=(Point16 first, Point16 second)
		{
			return first.X != second.X || first.Y != second.Y;
		}

		// Token: 0x06005107 RID: 20743 RVA: 0x006F662C File Offset: 0x006F482C
		public override bool Equals(object obj)
		{
			Point16 point = (Point16)obj;
			return this.X == point.X && this.Y == point.Y;
		}

		// Token: 0x06005108 RID: 20744 RVA: 0x006F665F File Offset: 0x006F485F
		public override int GetHashCode()
		{
			return (int)this.X << 16 | (int)((ushort)this.Y);
		}

		// Token: 0x06005109 RID: 20745 RVA: 0x006F6672 File Offset: 0x006F4872
		public override string ToString()
		{
			return string.Format("{{{0}, {1}}}", this.X, this.Y);
		}

		// Token: 0x0600510A RID: 20746 RVA: 0x006F6694 File Offset: 0x006F4894
		public static implicit operator Point(Point16 p)
		{
			return new Point((int)p.X, (int)p.Y);
		}

		// Token: 0x0400786A RID: 30826
		public short X;

		// Token: 0x0400786B RID: 30827
		public short Y;

		// Token: 0x0400786C RID: 30828
		public static Point16 Zero = new Point16(0, 0);

		// Token: 0x0400786D RID: 30829
		public static Point16 NegativeOne = new Point16(-1, -1);
	}
}
