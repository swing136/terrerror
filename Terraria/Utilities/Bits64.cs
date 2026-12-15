using System;

namespace Terraria.Utilities
{
	// Token: 0x020001FD RID: 509
	public struct Bits64
	{
		// Token: 0x170002F7 RID: 759
		public bool this[int i]
		{
			get
			{
				return (this.v & 1UL << i) > 0UL;
			}
			set
			{
				if (value)
				{
					this.v |= 1UL << i;
					return;
				}
				this.v &= ~(1UL << i);
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06001E90 RID: 7824 RVA: 0x0052C9D5 File Offset: 0x0052ABD5
		public bool IsEmpty
		{
			get
			{
				return this.v == 0UL;
			}
		}

		// Token: 0x06001E91 RID: 7825 RVA: 0x0052C9E1 File Offset: 0x0052ABE1
		public static implicit operator ulong(Bits64 b)
		{
			return b.v;
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x0052C9EC File Offset: 0x0052ABEC
		public static implicit operator Bits64(ulong v)
		{
			return new Bits64
			{
				v = v
			};
		}

		// Token: 0x04001918 RID: 6424
		private ulong v;
	}
}
