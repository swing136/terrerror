using System;
using System.Text;

namespace Terraria.Utilities
{
	// Token: 0x02000198 RID: 408
	public struct Vertical64BitStrips
	{
		// Token: 0x06001A40 RID: 6720 RVA: 0x004F8186 File Offset: 0x004F6386
		public Vertical64BitStrips(int len)
		{
			this.arr = new Bits64[len];
		}

		// Token: 0x06001A41 RID: 6721 RVA: 0x004F8194 File Offset: 0x004F6394
		public void Clear()
		{
			Array.Clear(this.arr, 0, this.arr.Length);
		}

		// Token: 0x1700023D RID: 573
		public Bits64 this[int x]
		{
			get
			{
				return this.arr[x];
			}
			set
			{
				this.arr[x] = value;
			}
		}

		// Token: 0x06001A44 RID: 6724 RVA: 0x004F81C8 File Offset: 0x004F63C8
		public void Expand3x3()
		{
			for (int i = 0; i < this.arr.Length - 1; i++)
			{
				Bits64[] array = this.arr;
				int num = i;
				array[num] |= this.arr[i + 1];
			}
			for (int j = this.arr.Length - 1; j > 0; j--)
			{
				Bits64[] array2 = this.arr;
				int num2 = j;
				array2[num2] |= this.arr[j - 1];
			}
			for (int k = 0; k < this.arr.Length; k++)
			{
				Bits64 b = this.arr[k];
				this.arr[k] = (b << 1 | b | b >> 1);
			}
		}

		// Token: 0x06001A45 RID: 6725 RVA: 0x004F82B4 File Offset: 0x004F64B4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(this.arr.Length * 65);
			for (int i = 0; i < 64; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append('\n');
				}
				for (int j = 0; j < this.arr.Length; j++)
				{
					stringBuilder.Append(this[j][i] ? 'x' : ' ');
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04001629 RID: 5673
		private Bits64[] arr;
	}
}
