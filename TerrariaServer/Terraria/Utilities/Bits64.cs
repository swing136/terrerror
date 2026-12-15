using System;

namespace Terraria.Utilities
{
	// Token: 0x02000197 RID: 407
	public struct Bits64
	{
		// Token: 0x1700023B RID: 571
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

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06001A3D RID: 6717 RVA: 0x004F8152 File Offset: 0x004F6352
		public bool IsEmpty
		{
			get
			{
				return this.v == 0UL;
			}
		}

		// Token: 0x06001A3E RID: 6718 RVA: 0x004F815E File Offset: 0x004F635E
		public static implicit operator ulong(Bits64 b)
		{
			return b.v;
		}

		// Token: 0x06001A3F RID: 6719 RVA: 0x004F8168 File Offset: 0x004F6368
		public static implicit operator Bits64(ulong v)
		{
			return new Bits64
			{
				v = v
			};
		}

		// Token: 0x04001628 RID: 5672
		private ulong v;
	}
}
