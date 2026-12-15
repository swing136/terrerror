using System;
using System.Text;

namespace Terraria.Utilities
{
	// Token: 0x020001FE RID: 510
	public struct Vertical64BitStrips
	{
		// Token: 0x06001E93 RID: 7827 RVA: 0x0052CA0A File Offset: 0x0052AC0A
		public Vertical64BitStrips(int len)
		{
			this.arr = new Bits64[len];
		}

		// Token: 0x06001E94 RID: 7828 RVA: 0x0052CA18 File Offset: 0x0052AC18
		public void Clear()
		{
			Array.Clear(this.arr, 0, this.arr.Length);
		}

		// Token: 0x170002F9 RID: 761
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

		// Token: 0x06001E97 RID: 7831 RVA: 0x0052CA4C File Offset: 0x0052AC4C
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

		// Token: 0x06001E98 RID: 7832 RVA: 0x0052CB38 File Offset: 0x0052AD38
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

		// Token: 0x04001919 RID: 6425
		private Bits64[] arr;
	}
}
