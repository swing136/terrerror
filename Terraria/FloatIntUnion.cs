using System;
using System.Runtime.InteropServices;

namespace Terraria
{
	// Token: 0x02000068 RID: 104
	[StructLayout(LayoutKind.Explicit)]
	public struct FloatIntUnion
	{
		// Token: 0x170000B8 RID: 184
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

		// Token: 0x06000437 RID: 1079 RVA: 0x00049B24 File Offset: 0x00047D24
		public static implicit operator FloatIntUnion(float value)
		{
			return new FloatIntUnion
			{
				Float = value
			};
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00049B42 File Offset: 0x00047D42
		public static implicit operator float(FloatIntUnion union)
		{
			return union.Float;
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00049B4C File Offset: 0x00047D4C
		public static implicit operator FloatIntUnion(int value)
		{
			return new FloatIntUnion
			{
				Int = value
			};
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00049B6A File Offset: 0x00047D6A
		public static implicit operator int(FloatIntUnion union)
		{
			return union.Int;
		}

		// Token: 0x040003D9 RID: 985
		[FieldOffset(0)]
		public float Float;

		// Token: 0x040003DA RID: 986
		[FieldOffset(0)]
		public int Int;
	}
}
