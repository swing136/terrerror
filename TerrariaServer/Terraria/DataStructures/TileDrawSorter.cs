using System;
using System.Collections.Generic;

namespace Terraria.DataStructures
{
	// Token: 0x02000AD1 RID: 2769
	public class TileDrawSorter
	{
		// Token: 0x06004FEB RID: 20459 RVA: 0x006D54AC File Offset: 0x006D36AC
		public TileDrawSorter()
		{
			this._currentCacheIndex = 0;
			this._holderLength = 9000;
			this.tilesToDraw = new TileDrawSorter.TileTexPoint[this._holderLength];
		}

		// Token: 0x06004FEC RID: 20460 RVA: 0x006D54E2 File Offset: 0x006D36E2
		public void reset()
		{
			this._currentCacheIndex = 0;
		}

		// Token: 0x06004FED RID: 20461 RVA: 0x006D54EC File Offset: 0x006D36EC
		public void Cache(int x, int y, int type)
		{
			int currentCacheIndex = this._currentCacheIndex;
			this._currentCacheIndex = currentCacheIndex + 1;
			int num = currentCacheIndex;
			this.tilesToDraw[num].X = x;
			this.tilesToDraw[num].Y = y;
			this.tilesToDraw[num].TileType = type;
			if (this._currentCacheIndex == this._holderLength)
			{
				this.IncreaseArraySize();
			}
		}

		// Token: 0x06004FEE RID: 20462 RVA: 0x006D5555 File Offset: 0x006D3755
		private void IncreaseArraySize()
		{
			this._holderLength *= 2;
			Array.Resize<TileDrawSorter.TileTexPoint>(ref this.tilesToDraw, this._holderLength);
		}

		// Token: 0x06004FEF RID: 20463 RVA: 0x006D5576 File Offset: 0x006D3776
		public void Sort()
		{
			Array.Sort<TileDrawSorter.TileTexPoint>(this.tilesToDraw, 0, this._currentCacheIndex, this._tileComparer);
		}

		// Token: 0x06004FF0 RID: 20464 RVA: 0x006D5590 File Offset: 0x006D3790
		public int GetAmountToDraw()
		{
			return this._currentCacheIndex;
		}

		// Token: 0x04007744 RID: 30532
		public TileDrawSorter.TileTexPoint[] tilesToDraw;

		// Token: 0x04007745 RID: 30533
		private int _holderLength;

		// Token: 0x04007746 RID: 30534
		private int _currentCacheIndex;

		// Token: 0x04007747 RID: 30535
		private TileDrawSorter.CustomComparer _tileComparer = new TileDrawSorter.CustomComparer();

		// Token: 0x02000AD2 RID: 2770
		public struct TileTexPoint
		{
			// Token: 0x06004FF1 RID: 20465 RVA: 0x006D5598 File Offset: 0x006D3798
			public override string ToString()
			{
				return string.Format("X:{0}, Y:{1}, Type:{2}", this.X, this.Y, this.TileType);
			}

			// Token: 0x04007748 RID: 30536
			public int X;

			// Token: 0x04007749 RID: 30537
			public int Y;

			// Token: 0x0400774A RID: 30538
			public int TileType;
		}

		// Token: 0x02000AD3 RID: 2771
		public class CustomComparer : Comparer<TileDrawSorter.TileTexPoint>
		{
			// Token: 0x06004FF2 RID: 20466 RVA: 0x006D55C5 File Offset: 0x006D37C5
			public override int Compare(TileDrawSorter.TileTexPoint x, TileDrawSorter.TileTexPoint y)
			{
				return x.TileType.CompareTo(y.TileType);
			}
		}
	}
}
