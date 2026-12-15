using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AF9 RID: 2809
	public class TileObjectPreviewData
	{
		// Token: 0x0600514D RID: 20813 RVA: 0x006F7050 File Offset: 0x006F5250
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

		// Token: 0x0600514E RID: 20814 RVA: 0x006F70D8 File Offset: 0x006F52D8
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

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x0600514F RID: 20815 RVA: 0x006F7291 File Offset: 0x006F5491
		// (set) Token: 0x06005150 RID: 20816 RVA: 0x006F7299 File Offset: 0x006F5499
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

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06005151 RID: 20817 RVA: 0x006F72A2 File Offset: 0x006F54A2
		// (set) Token: 0x06005152 RID: 20818 RVA: 0x006F72AA File Offset: 0x006F54AA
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

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06005153 RID: 20819 RVA: 0x006F72B3 File Offset: 0x006F54B3
		// (set) Token: 0x06005154 RID: 20820 RVA: 0x006F72BB File Offset: 0x006F54BB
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

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06005155 RID: 20821 RVA: 0x006F72C4 File Offset: 0x006F54C4
		// (set) Token: 0x06005156 RID: 20822 RVA: 0x006F72CC File Offset: 0x006F54CC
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

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06005157 RID: 20823 RVA: 0x006F72D5 File Offset: 0x006F54D5
		// (set) Token: 0x06005158 RID: 20824 RVA: 0x006F72DD File Offset: 0x006F54DD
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

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06005159 RID: 20825 RVA: 0x006F72E6 File Offset: 0x006F54E6
		// (set) Token: 0x0600515A RID: 20826 RVA: 0x006F72F0 File Offset: 0x006F54F0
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

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x0600515B RID: 20827 RVA: 0x006F7403 File Offset: 0x006F5603
		// (set) Token: 0x0600515C RID: 20828 RVA: 0x006F740B File Offset: 0x006F560B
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

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x0600515D RID: 20829 RVA: 0x006F7414 File Offset: 0x006F5614
		// (set) Token: 0x0600515E RID: 20830 RVA: 0x006F741C File Offset: 0x006F561C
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

		// Token: 0x0600515F RID: 20831 RVA: 0x006F7428 File Offset: 0x006F5628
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

		// Token: 0x170005DD RID: 1501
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

		// Token: 0x0400789A RID: 30874
		private ushort _type;

		// Token: 0x0400789B RID: 30875
		private short _style;

		// Token: 0x0400789C RID: 30876
		private int _alternate;

		// Token: 0x0400789D RID: 30877
		private int _random;

		// Token: 0x0400789E RID: 30878
		private bool _active;

		// Token: 0x0400789F RID: 30879
		private Point16 _size;

		// Token: 0x040078A0 RID: 30880
		private Point16 _coordinates;

		// Token: 0x040078A1 RID: 30881
		private Point16 _objectStart;

		// Token: 0x040078A2 RID: 30882
		private int[,] _data;

		// Token: 0x040078A3 RID: 30883
		private Point16 _dataSize;

		// Token: 0x040078A4 RID: 30884
		private float _percentValid;

		// Token: 0x040078A5 RID: 30885
		public static TileObjectPreviewData placementCache;

		// Token: 0x040078A6 RID: 30886
		public static TileObjectPreviewData randomCache;

		// Token: 0x040078A7 RID: 30887
		public const int None = 0;

		// Token: 0x040078A8 RID: 30888
		public const int ValidSpot = 1;

		// Token: 0x040078A9 RID: 30889
		public const int InvalidSpot = 2;
	}
}
