using System;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;

namespace Terraria.Utilities.Terraria.Utilities
{
	// Token: 0x0200021C RID: 540
	public struct FloatRange
	{
		// Token: 0x06001F5B RID: 8027 RVA: 0x0052F7E3 File Offset: 0x0052D9E3
		public FloatRange(float minimum, float maximum)
		{
			this.Minimum = minimum;
			this.Maximum = maximum;
		}

		// Token: 0x06001F5C RID: 8028 RVA: 0x0052F7F3 File Offset: 0x0052D9F3
		public bool Contains(float f)
		{
			return this.Minimum <= f && f <= this.Maximum;
		}

		// Token: 0x06001F5D RID: 8029 RVA: 0x0052F80C File Offset: 0x0052DA0C
		public float Lerp(float amount)
		{
			return MathHelper.Lerp(this.Minimum, this.Maximum, amount);
		}

		// Token: 0x06001F5E RID: 8030 RVA: 0x0052F820 File Offset: 0x0052DA20
		public static FloatRange operator *(FloatRange range, float scale)
		{
			return new FloatRange(range.Minimum * scale, range.Maximum * scale);
		}

		// Token: 0x06001F5F RID: 8031 RVA: 0x0052F837 File Offset: 0x0052DA37
		public static FloatRange operator *(float scale, FloatRange range)
		{
			return range * scale;
		}

		// Token: 0x06001F60 RID: 8032 RVA: 0x0052F840 File Offset: 0x0052DA40
		public static FloatRange operator /(FloatRange range, float scale)
		{
			return new FloatRange(range.Minimum / scale, range.Maximum / scale);
		}

		// Token: 0x06001F61 RID: 8033 RVA: 0x0052F857 File Offset: 0x0052DA57
		public static FloatRange operator /(float scale, FloatRange range)
		{
			return range / scale;
		}

		// Token: 0x04001984 RID: 6532
		[JsonProperty("Min")]
		public readonly float Minimum;

		// Token: 0x04001985 RID: 6533
		[JsonProperty("Max")]
		public readonly float Maximum;
	}
}
