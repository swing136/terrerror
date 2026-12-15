using System;
using System.Collections.Generic;

namespace Terraria.DataStructures
{
	// Token: 0x02000AD4 RID: 2772
	public class TileDrawSorter
	{
		// Token: 0x06005008 RID: 20488 RVA: 0x006D7546 File Offset: 0x006D5746
		public TileDrawSorter()
		{
			this._currentCacheIndex = 0;
			this._holderLength = 9000;
			this.tilesToDraw = new TileDrawSorter.TileTexPoint[this._holderLength];
		}

		// Token: 0x06005009 RID: 20489 RVA: 0x006D757C File Offset: 0x006D577C
		public void reset()
		{
			this._currentCacheIndex = 0;
		}

		// Token: 0x0600500A RID: 20490 RVA: 0x006D7588 File Offset: 0x006D5788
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

		// Token: 0x0600500B RID: 20491 RVA: 0x006D75F1 File Offset: 0x006D57F1
		private void IncreaseArraySize()
		{
			this._holderLength *= 2;
			Array.Resize<TileDrawSorter.TileTexPoint>(ref this.tilesToDraw, this._holderLength);
		}

		// Token: 0x0600500C RID: 20492 RVA: 0x006D7612 File Offset: 0x006D5812
		public void Sort()
		{
			Array.Sort<TileDrawSorter.TileTexPoint>(this.tilesToDraw, 0, this._currentCacheIndex, this._tileComparer);
		}

		// Token: 0x0600500D RID: 20493 RVA: 0x006D762C File Offset: 0x006D582C
		public int GetAmountToDraw()
		{
			return this._currentCacheIndex;
		}

		// Token: 0x04007753 RID: 30547
		public TileDrawSorter.TileTexPoint[] tilesToDraw;

		// Token: 0x04007754 RID: 30548
		private int _holderLength;

		// Token: 0x04007755 RID: 30549
		private int _currentCacheIndex;

		// Token: 0x04007756 RID: 30550
		private TileDrawSorter.CustomComparer _tileComparer = new TileDrawSorter.CustomComparer();

		// Token: 0x02000AD5 RID: 2773
		public struct TileTexPoint
		{
			// Token: 0x0600500E RID: 20494 RVA: 0x006D7634 File Offset: 0x006D5834
			public override string ToString()
			{
				return string.Format("X:{0}, Y:{1}, Type:{2}", this.X, this.Y, this.TileType);
			}

			// Token: 0x04007757 RID: 30551
			public int X;

			// Token: 0x04007758 RID: 30552
			public int Y;

			// Token: 0x04007759 RID: 30553
			public int TileType;
		}

		// Token: 0x02000AD6 RID: 2774
		public class CustomComparer : Comparer<TileDrawSorter.TileTexPoint>
		{
			// Token: 0x0600500F RID: 20495 RVA: 0x006D7661 File Offset: 0x006D5861
			public override int Compare(TileDrawSorter.TileTexPoint x, TileDrawSorter.TileTexPoint y)
			{
				return x.TileType.CompareTo(y.TileType);
			}
		}
	}
}
