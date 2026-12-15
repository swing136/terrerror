using System;
using System.Runtime.InteropServices;

namespace Terraria
{
	// Token: 0x02000020 RID: 32
	[StructLayout(LayoutKind.Explicit)]
	public struct FloatIntUnion
	{
		// Token: 0x17000019 RID: 25
		public bool this[int bit]
		{
			get
			{
				return (this.Int & 1 << bit) != 0;
			}
			set
			{
				int num = 1 << bit;
				if (value)
				{
					this.Int |= num;
					return;
				}
				this.Int &= ~num;
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000055C4 File Offset: 0x000037C4
		public static implicit operator FloatIntUnion(float value)
		{
			return new FloatIntUnion
			{
				Float = value
			};
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000055E2 File Offset: 0x000037E2
		public static implicit operator float(FloatIntUnion union)
		{
			return union.Float;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000055EC File Offset: 0x000037EC
		public static implicit operator FloatIntUnion(int value)
		{
			return new FloatIntUnion
			{
				Int = value
			};
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000560A File Offset: 0x0000380A
		public static implicit operator int(FloatIntUnion union)
		{
			return union.Int;
		}

		// Token: 0x04000091 RID: 145
		[FieldOffset(0)]
		public float Float;

		// Token: 0x04000092 RID: 146
		[FieldOffset(0)]
		public int Int;
	}
}
