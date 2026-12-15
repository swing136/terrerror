using System;
using System.Runtime.InteropServices;

namespace ReLogic.Utilities
{
	// Token: 0x02000022 RID: 34
	public static class ReinterpretCast
	{
		// Token: 0x060000C0 RID: 192 RVA: 0x0000433B File Offset: 0x0000253B
		public static float UIntAsFloat(uint value)
		{
			return new ReinterpretCast.UIntFloat(value).FloatValue;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00004348 File Offset: 0x00002548
		public static float IntAsFloat(int value)
		{
			return new ReinterpretCast.IntFloat(value).FloatValue;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004355 File Offset: 0x00002555
		public static uint FloatAsUInt(float value)
		{
			return new ReinterpretCast.UIntFloat(value).UIntValue;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00004362 File Offset: 0x00002562
		public static int FloatAsInt(float value)
		{
			return new ReinterpretCast.IntFloat(value).IntValue;
		}

		// Token: 0x02000023 RID: 35
		[StructLayout(LayoutKind.Explicit)]
		private struct IntFloat
		{
			// Token: 0x060000C4 RID: 196 RVA: 0x0000436F File Offset: 0x0000256F
			public IntFloat(int value)
			{
				this.FloatValue = 0f;
				this.IntValue = value;
			}

			// Token: 0x060000C5 RID: 197 RVA: 0x00004383 File Offset: 0x00002583
			public IntFloat(float value)
			{
				this.IntValue = 0;
				this.FloatValue = value;
			}

			// Token: 0x0400005A RID: 90
			[FieldOffset(0)]
			public readonly int IntValue;

			// Token: 0x0400005B RID: 91
			[FieldOffset(0)]
			public readonly float FloatValue;
		}

		// Token: 0x02000024 RID: 36
		[StructLayout(LayoutKind.Explicit)]
		private struct UIntFloat
		{
			// Token: 0x060000C6 RID: 198 RVA: 0x00004393 File Offset: 0x00002593
			public UIntFloat(uint value)
			{
				this.FloatValue = 0f;
				this.UIntValue = value;
			}

			// Token: 0x060000C7 RID: 199 RVA: 0x000043A7 File Offset: 0x000025A7
			public UIntFloat(float value)
			{
				this.UIntValue = 0U;
				this.FloatValue = value;
			}

			// Token: 0x0400005C RID: 92
			[FieldOffset(0)]
			public readonly uint UIntValue;

			// Token: 0x0400005D RID: 93
			[FieldOffset(0)]
			public readonly float FloatValue;
		}
	}
}
