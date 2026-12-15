using System;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Graphics.PackedVector
{
	// Token: 0x020000E8 RID: 232
	internal static class HalfTypeHelper
	{
		// Token: 0x06001617 RID: 5655 RVA: 0x000369B8 File Offset: 0x00034BB8
		internal static ushort Convert(float f)
		{
			return HalfTypeHelper.Convert(new HalfTypeHelper.uif
			{
				f = f
			}.i);
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x000369E0 File Offset: 0x00034BE0
		internal static ushort Convert(int i)
		{
			int num = i >> 16 & 32768;
			int num2 = (i >> 23 & 255) - 112;
			int num3 = i & 8388607;
			if (num2 <= 0)
			{
				if (num2 < -10)
				{
					return (ushort)num;
				}
				num3 |= 8388608;
				int num4 = 14 - num2;
				int num5 = (1 << num4 - 1) - 1;
				int num6 = num3 >> num4 & 1;
				num3 = num3 + num5 + num6 >> num4;
				return (ushort)(num | num3);
			}
			else if (num2 == 143)
			{
				if (num3 == 0)
				{
					return (ushort)(num | 31744);
				}
				num3 >>= 13;
				return (ushort)(num | 31744 | num3 | ((num3 == 0) ? 1 : 0));
			}
			else
			{
				num3 = num3 + 4095 + (num3 >> 13 & 1);
				if ((num3 & 8388608) != 0)
				{
					num3 = 0;
					num2++;
				}
				if (num2 > 30)
				{
					return (ushort)(num | 31744);
				}
				return (ushort)(num | num2 << 10 | num3 >> 13);
			}
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x00036AB0 File Offset: 0x00034CB0
		internal static float Convert(ushort value)
		{
			uint num = (uint)(value & 1023);
			uint num2 = 4294967282U;
			uint u;
			if (((int)value & -33792) == 0)
			{
				if (num != 0U)
				{
					while ((num & 1024U) == 0U)
					{
						num2 -= 1U;
						num <<= 1;
					}
					num &= 4294966271U;
					u = (uint)((int)(value & 32768) << 16 | (int)((int)(num2 + 127U) << 23) | (int)((int)num << 13));
				}
				else
				{
					u = (uint)((uint)(value & 32768) << 16);
				}
			}
			else
			{
				u = (uint)((int)(value & 32768) << 16 | (int)((int)(((uint)value >> 10 & 31U) - 15U + 127U) << 23) | (int)((int)num << 13));
			}
			return new HalfTypeHelper.uif
			{
				u = u
			}.f;
		}

		// Token: 0x020003DB RID: 987
		[StructLayout(LayoutKind.Explicit)]
		private struct uif
		{
			// Token: 0x04001DE5 RID: 7653
			[FieldOffset(0)]
			public float f;

			// Token: 0x04001DE6 RID: 7654
			[FieldOffset(0)]
			public int i;

			// Token: 0x04001DE7 RID: 7655
			[FieldOffset(0)]
			public uint u;
		}
	}
}
