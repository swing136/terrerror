using System;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;

namespace Terraria.Utilities.Terraria.Utilities
{
	// Token: 0x020001BC RID: 444
	public struct FloatRange
	{
		// Token: 0x06001B10 RID: 6928 RVA: 0x004FB0DA File Offset: 0x004F92DA
		public FloatRange(float minimum, float maximum)
		{
			this.Minimum = minimum;
			this.Maximum = maximum;
		}

		// Token: 0x06001B11 RID: 6929 RVA: 0x004FB0EA File Offset: 0x004F92EA
		public bool Contains(float f)
		{
			return this.Minimum <= f && f <= this.Maximum;
		}

		// Token: 0x06001B12 RID: 6930 RVA: 0x004FB103 File Offset: 0x004F9303
		public float Lerp(float amount)
		{
			return MathHelper.Lerp(this.Minimum, this.Maximum, amount);
		}

		// Token: 0x06001B13 RID: 6931 RVA: 0x004FB117 File Offset: 0x004F9317
		public static FloatRange operator *(FloatRange range, float scale)
		{
			return new FloatRange(range.Minimum * scale, range.Maximum * scale);
		}

		// Token: 0x06001B14 RID: 6932 RVA: 0x004FB12E File Offset: 0x004F932E
		public static FloatRange operator *(float scale, FloatRange range)
		{
			return range * scale;
		}

		// Token: 0x06001B15 RID: 6933 RVA: 0x004FB137 File Offset: 0x004F9337
		public static FloatRange operator /(FloatRange range, float scale)
		{
			return new FloatRange(range.Minimum / scale, range.Maximum / scale);
		}

		// Token: 0x06001B16 RID: 6934 RVA: 0x004FB14E File Offset: 0x004F934E
		public static FloatRange operator /(float scale, FloatRange range)
		{
			return range / scale;
		}

		// Token: 0x040016A8 RID: 5800
		[JsonProperty("Min")]
		public readonly float Minimum;

		// Token: 0x040016A9 RID: 5801
		[JsonProperty("Max")]
		public readonly float Maximum;
	}
}
