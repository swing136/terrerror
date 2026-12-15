using System;
using Terraria.Enums;

namespace Terraria.DataStructures
{
	// Token: 0x02000A63 RID: 2659
	public struct AnchorData
	{
		// Token: 0x06004E73 RID: 20083 RVA: 0x006D0D4C File Offset: 0x006CEF4C
		public AnchorData(AnchorType type, int count, int start)
		{
			this.type = type;
			this.tileCount = count;
			this.checkStart = start;
		}

		// Token: 0x06004E74 RID: 20084 RVA: 0x006D0D63 File Offset: 0x006CEF63
		public static bool operator ==(AnchorData data1, AnchorData data2)
		{
			return data1.type == data2.type && data1.tileCount == data2.tileCount && data1.checkStart == data2.checkStart;
		}

		// Token: 0x06004E75 RID: 20085 RVA: 0x006D0D91 File Offset: 0x006CEF91
		public static bool operator !=(AnchorData data1, AnchorData data2)
		{
			return data1.type != data2.type || data1.tileCount != data2.tileCount || data1.checkStart != data2.checkStart;
		}

		// Token: 0x06004E76 RID: 20086 RVA: 0x006D0DC4 File Offset: 0x006CEFC4
		public override bool Equals(object obj)
		{
			return obj is AnchorData && (this.type == ((AnchorData)obj).type && this.tileCount == ((AnchorData)obj).tileCount) && this.checkStart == ((AnchorData)obj).checkStart;
		}

		// Token: 0x06004E77 RID: 20087 RVA: 0x006D0E18 File Offset: 0x006CF018
		public override int GetHashCode()
		{
			byte b = (byte)this.checkStart;
			byte b2 = (byte)this.tileCount;
			return (int)((ushort)this.type) << 16 | (int)b2 << 8 | (int)b;
		}

		// Token: 0x04007631 RID: 30257
		public AnchorType type;

		// Token: 0x04007632 RID: 30258
		public int tileCount;

		// Token: 0x04007633 RID: 30259
		public int checkStart;

		// Token: 0x04007634 RID: 30260
		public static AnchorData Empty;
	}
}
