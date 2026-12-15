using System;
using Newtonsoft.Json;

namespace Terraria.Utilities
{
	// Token: 0x0200020F RID: 527
	public struct IntRange
	{
		// Token: 0x06001EF4 RID: 7924 RVA: 0x0052DA8A File Offset: 0x0052BC8A
		public IntRange(int minimum, int maximum)
		{
			this.Minimum = minimum;
			this.Maximum = maximum;
		}

		// Token: 0x06001EF5 RID: 7925 RVA: 0x0052DA9A File Offset: 0x0052BC9A
		public static IntRange operator *(IntRange range, float scale)
		{
			return new IntRange((int)((float)range.Minimum * scale), (int)((float)range.Maximum * scale));
		}

		// Token: 0x06001EF6 RID: 7926 RVA: 0x0052DAB5 File Offset: 0x0052BCB5
		public static IntRange operator *(float scale, IntRange range)
		{
			return range * scale;
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x0052DABE File Offset: 0x0052BCBE
		public static IntRange operator /(IntRange range, float scale)
		{
			return new IntRange((int)((float)range.Minimum / scale), (int)((float)range.Maximum / scale));
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x0052DAD9 File Offset: 0x0052BCD9
		public static IntRange operator /(float scale, IntRange range)
		{
			return range / scale;
		}

		// Token: 0x0400193F RID: 6463
		[JsonProperty("Min")]
		public readonly int Minimum;

		// Token: 0x04001940 RID: 6464
		[JsonProperty("Max")]
		public readonly int Maximum;
	}
}
