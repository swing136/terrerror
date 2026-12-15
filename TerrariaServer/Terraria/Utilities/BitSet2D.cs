using System;
using Microsoft.Xna.Framework;

namespace Terraria.Utilities
{
	// Token: 0x02000199 RID: 409
	public class BitSet2D
	{
		// Token: 0x06001A46 RID: 6726 RVA: 0x004F8324 File Offset: 0x004F6524
		public void Reset(Point center, int maxDist)
		{
			this.size = maxDist * 2 + 1;
			this.offset = new Point(center.X - maxDist, center.Y - maxDist);
			int num = this.size * this.size + 63 >> 6;
			if (this.bits == null || this.bits.Length < num)
			{
				Array.Resize<Bits64>(ref this.bits, num);
			}
			Array.Clear(this.bits, 0, this.bits.Length);
		}

		// Token: 0x06001A47 RID: 6727 RVA: 0x004F83A0 File Offset: 0x004F65A0
		private int Coord(Point p)
		{
			int num = p.X - this.offset.X;
			return (p.Y - this.offset.Y) * this.size + num;
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x004F83DC File Offset: 0x004F65DC
		public bool InBounds(Point p)
		{
			int num = p.X - this.offset.X;
			int num2 = p.Y - this.offset.Y;
			return num >= 0 && num < this.size && num2 >= 0 && num2 < this.size;
		}

		// Token: 0x1700023E RID: 574
		public bool this[Point p]
		{
			get
			{
				int num = this.Coord(p);
				return this.bits[num >> 6][num & 63];
			}
			set
			{
				int num = this.Coord(p);
				this.bits[num >> 6][num & 63] = value;
			}
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x004F8488 File Offset: 0x004F6688
		public bool Add(Point p)
		{
			int num = this.Coord(p);
			if (this.bits[num >> 6][num & 63])
			{
				return false;
			}
			this.bits[num >> 6][num & 63] = true;
			return true;
		}

		// Token: 0x06001A4C RID: 6732 RVA: 0x004F84D4 File Offset: 0x004F66D4
		public bool Remove(Point p)
		{
			int num = this.Coord(p);
			if (!this.bits[num >> 6][num & 63])
			{
				return false;
			}
			this.bits[num >> 6][num & 63] = false;
			return true;
		}

		// Token: 0x0400162A RID: 5674
		private Point offset;

		// Token: 0x0400162B RID: 5675
		private int size;

		// Token: 0x0400162C RID: 5676
		private Bits64[] bits;
	}
}
