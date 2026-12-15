using System;

namespace Terraria.Map
{
	// Token: 0x020003A1 RID: 929
	public struct MapTile
	{
		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06002979 RID: 10617 RVA: 0x0056B352 File Offset: 0x00569552
		// (set) Token: 0x0600297A RID: 10618 RVA: 0x0056B363 File Offset: 0x00569563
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

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x0600297B RID: 10619 RVA: 0x0056B38C File Offset: 0x0056958C
		// (set) Token: 0x0600297C RID: 10620 RVA: 0x0056B39A File Offset: 0x0056959A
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

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x0600297D RID: 10621 RVA: 0x0056B3C3 File Offset: 0x005695C3
		// (set) Token: 0x0600297E RID: 10622 RVA: 0x0056B3CF File Offset: 0x005695CF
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

		// Token: 0x0600297F RID: 10623 RVA: 0x0056B3E6 File Offset: 0x005695E6
		private MapTile(ushort type, byte light, byte extraData)
		{
			this.Type = type;
			this.Light = light;
			this._extraData = extraData;
		}

		// Token: 0x06002980 RID: 10624 RVA: 0x0056B3FD File Offset: 0x005695FD
		public bool Equals(MapTile other)
		{
			return this.Light == other.Light && this.Type == other.Type && this.Color == other.Color;
		}

		// Token: 0x06002981 RID: 10625 RVA: 0x0056B42C File Offset: 0x0056962C
		public bool EqualsWithoutLight(MapTile other)
		{
			return this.Type == other.Type && this.Color == other.Color;
		}

		// Token: 0x06002982 RID: 10626 RVA: 0x0056B44D File Offset: 0x0056964D
		public void Clear()
		{
			this.Type = 0;
			this.Light = 0;
			this._extraData = 0;
		}

		// Token: 0x06002983 RID: 10627 RVA: 0x0056B464 File Offset: 0x00569664
		public MapTile WithLight(byte light)
		{
			return new MapTile(this.Type, light, this._extraData | 128);
		}

		// Token: 0x06002984 RID: 10628 RVA: 0x0056B47F File Offset: 0x0056967F
		public static MapTile Create(ushort type, byte light, byte color)
		{
			return new MapTile(type, light, color | 128);
		}

		// Token: 0x040020DA RID: 8410
		public ushort Type;

		// Token: 0x040020DB RID: 8411
		public byte Light;

		// Token: 0x040020DC RID: 8412
		private byte _extraData;
	}
}
