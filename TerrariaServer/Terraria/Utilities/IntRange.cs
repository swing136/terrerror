using System;
using Newtonsoft.Json;

namespace Terraria.Utilities
{
	// Token: 0x020001A2 RID: 418
	public struct IntRange
	{
		// Token: 0x06001A8A RID: 6794 RVA: 0x004F9057 File Offset: 0x004F7257
		public IntRange(int minimum, int maximum)
		{
			this.Minimum = minimum;
			this.Maximum = maximum;
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x004F9067 File Offset: 0x004F7267
		public static IntRange operator *(IntRange range, float scale)
		{
			return new IntRange((int)((float)range.Minimum * scale), (int)((float)range.Maximum * scale));
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x004F9082 File Offset: 0x004F7282
		public static IntRange operator *(float scale, IntRange range)
		{
			return range * scale;
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x004F908B File Offset: 0x004F728B
		public static IntRange operator /(IntRange range, float scale)
		{
			return new IntRange((int)((float)range.Minimum / scale), (int)((float)range.Maximum / scale));
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x004F90A6 File Offset: 0x004F72A6
		public static IntRange operator /(float scale, IntRange range)
		{
			return range / scale;
		}

		// Token: 0x04001654 RID: 5716
		[JsonProperty("Min")]
		public readonly int Minimum;

		// Token: 0x04001655 RID: 5717
		[JsonProperty("Max")]
		public readonly int Maximum;
	}
}
