using System;
using Microsoft.Xna.Framework;

namespace Terraria.Utilities
{
	// Token: 0x020001FF RID: 511
	public class BitSet2D
	{
		// Token: 0x06001E99 RID: 7833 RVA: 0x0052CBA8 File Offset: 0x0052ADA8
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

		// Token: 0x06001E9A RID: 7834 RVA: 0x0052CC24 File Offset: 0x0052AE24
		private int Coord(Point p)
		{
			int num = p.X - this.offset.X;
			return (p.Y - this.offset.Y) * this.size + num;
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x0052CC60 File Offset: 0x0052AE60
		public bool InBounds(Point p)
		{
			int num = p.X - this.offset.X;
			int num2 = p.Y - this.offset.Y;
			return num >= 0 && num < this.size && num2 >= 0 && num2 < this.size;
		}

		// Token: 0x170002FA RID: 762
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

		// Token: 0x06001E9E RID: 7838 RVA: 0x0052CD0C File Offset: 0x0052AF0C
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

		// Token: 0x06001E9F RID: 7839 RVA: 0x0052CD58 File Offset: 0x0052AF58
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

		// Token: 0x0400191A RID: 6426
		private Point offset;

		// Token: 0x0400191B RID: 6427
		private int size;

		// Token: 0x0400191C RID: 6428
		private Bits64[] bits;
	}
}
