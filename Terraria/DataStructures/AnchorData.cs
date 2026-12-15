using System;
using Terraria.Enums;

namespace Terraria.DataStructures
{
	// Token: 0x02000A7A RID: 2682
	public struct AnchorData
	{
		// Token: 0x06004F3A RID: 20282 RVA: 0x006D56CC File Offset: 0x006D38CC
		public AnchorData(AnchorType type, int count, int start)
		{
			this.type = type;
			this.tileCount = count;
			this.checkStart = start;
		}

		// Token: 0x06004F3B RID: 20283 RVA: 0x006D56E3 File Offset: 0x006D38E3
		public static bool operator ==(AnchorData data1, AnchorData data2)
		{
			return data1.type == data2.type && data1.tileCount == data2.tileCount && data1.checkStart == data2.checkStart;
		}

		// Token: 0x06004F3C RID: 20284 RVA: 0x006D5711 File Offset: 0x006D3911
		public static bool operator !=(AnchorData data1, AnchorData data2)
		{
			return data1.type != data2.type || data1.tileCount != data2.tileCount || data1.checkStart != data2.checkStart;
		}

		// Token: 0x06004F3D RID: 20285 RVA: 0x006D5744 File Offset: 0x006D3944
		public override bool Equals(object obj)
		{
			return obj is AnchorData && (this.type == ((AnchorData)obj).type && this.tileCount == ((AnchorData)obj).tileCount) && this.checkStart == ((AnchorData)obj).checkStart;
		}

		// Token: 0x06004F3E RID: 20286 RVA: 0x006D5798 File Offset: 0x006D3998
		public override int GetHashCode()
		{
			byte b = (byte)this.checkStart;
			byte b2 = (byte)this.tileCount;
			return (int)((ushort)this.type) << 16 | (int)b2 << 8 | (int)b;
		}

		// Token: 0x04007687 RID: 30343
		public AnchorType type;

		// Token: 0x04007688 RID: 30344
		public int tileCount;

		// Token: 0x04007689 RID: 30345
		public int checkStart;

		// Token: 0x0400768A RID: 30346
		public static AnchorData Empty;
	}
}
