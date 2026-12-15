using System;

namespace Terraria.Map
{
	// Token: 0x02000382 RID: 898
	public struct MapTile
	{
		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06002787 RID: 10119 RVA: 0x0054F0DE File Offset: 0x0054D2DE
		// (set) Token: 0x06002788 RID: 10120 RVA: 0x0054F0EF File Offset: 0x0054D2EF
		public bool IsChanged
		{
			get
			{
				return (this._extraData & 128) > 0;
			}
			set
			{
				if (value)
				{
					this._extraData |= 128;
					return;
				}
				this._extraData &= 127;
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06002789 RID: 10121 RVA: 0x0054F118 File Offset: 0x0054D318
		// (set) Token: 0x0600278A RID: 10122 RVA: 0x0054F126 File Offset: 0x0054D326
		public bool UpdateQueued
		{
			get
			{
				return (this._extraData & 64) > 0;
			}
			set
			{
				if (value)
				{
					this._extraData |= 64;
					return;
				}
				this._extraData &= 191;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x0600278B RID: 10123 RVA: 0x0054F14F File Offset: 0x0054D34F
		// (set) Token: 0x0600278C RID: 10124 RVA: 0x0054F15B File Offset: 0x0054D35B
		public byte Color
		{
			get
			{
				return this._extraData & 31;
			}
			set
			{
				this._extraData = (byte)(((int)this._extraData & -32) | (int)(value & 31));
			}
		}

		// Token: 0x0600278D RID: 10125 RVA: 0x0054F172 File Offset: 0x0054D372
		private MapTile(ushort type, byte light, byte extraData)
		{
			this.Type = type;
			this.Light = light;
			this._extraData = extraData;
		}

		// Token: 0x0600278E RID: 10126 RVA: 0x0054F189 File Offset: 0x0054D389
		public bool Equals(MapTile other)
		{
			return this.Light == other.Light && this.Type == other.Type && this.Color == other.Color;
		}

		// Token: 0x0600278F RID: 10127 RVA: 0x0054F1B8 File Offset: 0x0054D3B8
		public bool EqualsWithoutLight(MapTile other)
		{
			return this.Type == other.Type && this.Color == other.Color;
		}

		// Token: 0x06002790 RID: 10128 RVA: 0x0054F1D9 File Offset: 0x0054D3D9
		public void Clear()
		{
			this.Type = 0;
			this.Light = 0;
			this._extraData = 0;
		}

		// Token: 0x06002791 RID: 10129 RVA: 0x0054F1F0 File Offset: 0x0054D3F0
		public MapTile WithLight(byte light)
		{
			return new MapTile(this.Type, light, this._extraData | 128);
		}

		// Token: 0x06002792 RID: 10130 RVA: 0x0054F20B File Offset: 0x0054D40B
		public static MapTile Create(ushort type, byte light, byte color)
		{
			return new MapTile(type, light, color | 128);
		}

		// Token: 0x04001F81 RID: 8065
		public ushort Type;

		// Token: 0x04001F82 RID: 8066
		public byte Light;

		// Token: 0x04001F83 RID: 8067
		private byte _extraData;
	}
}
