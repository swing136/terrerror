using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AF7 RID: 2807
	public class TileObjectPreviewData
	{
		// Token: 0x0600513E RID: 20798 RVA: 0x006F8B4C File Offset: 0x006F6D4C
		public void Reset()
		{
			this._active = false;
			this._size = Point16.Zero;
			this._coordinates = Point16.Zero;
			this._objectStart = Point16.Zero;
			this._percentValid = 0f;
			this._type = 0;
			this._style = 0;
			this._alternate = -1;
			this._random = -1;
			if (this._data != null)
			{
				Array.Clear(this._data, 0, (int)(this._dataSize.X * this._dataSize.Y));
			}
		}

		// Token: 0x0600513F RID: 20799 RVA: 0x006F8BD4 File Offset: 0x006F6DD4
		public void CopyFrom(TileObjectPreviewData copy)
		{
			this._type = copy._type;
			this._style = copy._style;
			this._alternate = copy._alternate;
			this._random = copy._random;
			this._active = copy._active;
			this._size = copy._size;
			this._coordinates = copy._coordinates;
			this._objectStart = copy._objectStart;
			this._percentValid = copy._percentValid;
			if (this._data == null)
			{
				this._data = new int[(int)copy._dataSize.X, (int)copy._dataSize.Y];
				this._dataSize = copy._dataSize;
			}
			else
			{
				Array.Clear(this._data, 0, this._data.Length);
			}
			if (this._dataSize.X < copy._dataSize.X || this._dataSize.Y < copy._dataSize.Y)
			{
				int num = (int)((copy._dataSize.X > this._dataSize.X) ? copy._dataSize.X : this._dataSize.X);
				int num2 = (int)((copy._dataSize.Y > this._dataSize.Y) ? copy._dataSize.Y : this._dataSize.Y);
				this._data = new int[num, num2];
				this._dataSize = new Point16(num, num2);
			}
			for (int i = 0; i < (int)copy._dataSize.X; i++)
			{
				for (int j = 0; j < (int)copy._dataSize.Y; j++)
				{
					this._data[i, j] = copy._data[i, j];
				}
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06005140 RID: 20800 RVA: 0x006F8D8D File Offset: 0x006F6F8D
		// (set) Token: 0x06005141 RID: 20801 RVA: 0x006F8D95 File Offset: 0x006F6F95
		public bool Active
		{
			get
			{
				return this._active;
			}
			set
			{
				this._active = value;
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06005142 RID: 20802 RVA: 0x006F8D9E File Offset: 0x006F6F9E
		// (set) Token: 0x06005143 RID: 20803 RVA: 0x006F8DA6 File Offset: 0x006F6FA6
		public ushort Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06005144 RID: 20804 RVA: 0x006F8DAF File Offset: 0x006F6FAF
		// (set) Token: 0x06005145 RID: 20805 RVA: 0x006F8DB7 File Offset: 0x006F6FB7
		public short Style
		{
			get
			{
				return this._style;
			}
			set
			{
				this._style = value;
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06005146 RID: 20806 RVA: 0x006F8DC0 File Offset: 0x006F6FC0
		// (set) Token: 0x06005147 RID: 20807 RVA: 0x006F8DC8 File Offset: 0x006F6FC8
		public int Alternate
		{
			get
			{
				return this._alternate;
			}
			set
			{
				this._alternate = value;
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06005148 RID: 20808 RVA: 0x006F8DD1 File Offset: 0x006F6FD1
		// (set) Token: 0x06005149 RID: 20809 RVA: 0x006F8DD9 File Offset: 0x006F6FD9
		public int Random
		{
			get
			{
				return this._random;
			}
			set
			{
				this._random = value;
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x0600514A RID: 20810 RVA: 0x006F8DE2 File Offset: 0x006F6FE2
		// (set) Token: 0x0600514B RID: 20811 RVA: 0x006F8DEC File Offset: 0x006F6FEC
		public Point16 Size
		{
			get
			{
				return this._size;
			}
			set
			{
				if (value.X <= 0 || value.Y <= 0)
				{
					throw new FormatException("PlacementData.Size was set to a negative value.");
				}
				if (value.X > this._dataSize.X || value.Y > this._dataSize.Y)
				{
					int num = (int)((value.X > this._dataSize.X) ? value.X : this._dataSize.X);
					int num2 = (int)((value.Y > this._dataSize.Y) ? value.Y : this._dataSize.Y);
					int[,] array = new int[num, num2];
					if (this._data != null)
					{
						for (int i = 0; i < (int)this._dataSize.X; i++)
						{
							for (int j = 0; j < (int)this._dataSize.Y; j++)
							{
								array[i, j] = this._data[i, j];
							}
						}
					}
					this._data = array;
					this._dataSize = new Point16(num, num2);
				}
				this._size = value;
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x0600514C RID: 20812 RVA: 0x006F8EFF File Offset: 0x006F70FF
		// (set) Token: 0x0600514D RID: 20813 RVA: 0x006F8F07 File Offset: 0x006F7107
		public Point16 Coordinates
		{
			get
			{
				return this._coordinates;
			}
			set
			{
				this._coordinates = value;
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x0600514E RID: 20814 RVA: 0x006F8F10 File Offset: 0x006F7110
		// (set) Token: 0x0600514F RID: 20815 RVA: 0x006F8F18 File Offset: 0x006F7118
		public Point16 ObjectStart
		{
			get
			{
				return this._objectStart;
			}
			set
			{
				this._objectStart = value;
			}
		}

		// Token: 0x06005150 RID: 20816 RVA: 0x006F8F24 File Offset: 0x006F7124
		public void AllInvalid()
		{
			for (int i = 0; i < (int)this._size.X; i++)
			{
				for (int j = 0; j < (int)this._size.Y; j++)
				{
					if (this._data[i, j] != 0)
					{
						this._data[i, j] = 2;
					}
				}
			}
		}

		// Token: 0x170005DC RID: 1500
		public int this[int x, int y]
		{
			get
			{
				if (x < 0 || y < 0 || x >= (int)this._size.X || y >= (int)this._size.Y)
				{
					throw new IndexOutOfRangeException();
				}
				return this._data[x, y];
			}
			set
			{
				if (x < 0 || y < 0 || x >= (int)this._size.X || y >= (int)this._size.Y)
				{
					throw new IndexOutOfRangeException();
				}
				this._data[x, y] = value;
			}
		}

		// Token: 0x0400789E RID: 30878
		private ushort _type;

		// Token: 0x0400789F RID: 30879
		private short _style;

		// Token: 0x040078A0 RID: 30880
		private int _alternate;

		// Token: 0x040078A1 RID: 30881
		private int _random;

		// Token: 0x040078A2 RID: 30882
		private bool _active;

		// Token: 0x040078A3 RID: 30883
		private Point16 _size;

		// Token: 0x040078A4 RID: 30884
		private Point16 _coordinates;

		// Token: 0x040078A5 RID: 30885
		private Point16 _objectStart;

		// Token: 0x040078A6 RID: 30886
		private int[,] _data;

		// Token: 0x040078A7 RID: 30887
		private Point16 _dataSize;

		// Token: 0x040078A8 RID: 30888
		private float _percentValid;

		// Token: 0x040078A9 RID: 30889
		public static TileObjectPreviewData placementCache;

		// Token: 0x040078AA RID: 30890
		public static TileObjectPreviewData randomCache;

		// Token: 0x040078AB RID: 30891
		public const int None = 0;

		// Token: 0x040078AC RID: 30892
		public const int ValidSpot = 1;

		// Token: 0x040078AD RID: 30893
		public const int InvalidSpot = 2;
	}
}
