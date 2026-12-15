using System;

namespace Terraria.Utilities
{
	// Token: 0x02000215 RID: 533
	[Serializable]
	public class UnifiedRandom
	{
		// Token: 0x06001F29 RID: 7977 RVA: 0x0052EC94 File Offset: 0x0052CE94
		public UnifiedRandom() : this(Environment.TickCount)
		{
		}

		// Token: 0x06001F2A RID: 7978 RVA: 0x0052ECA1 File Offset: 0x0052CEA1
		public UnifiedRandom(int Seed)
		{
			this.SetSeed(Seed);
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x0052ECC0 File Offset: 0x0052CEC0
		public void SetSeed(int Seed)
		{
			for (int i = 0; i < this.SeedArray.Length; i++)
			{
				this.SeedArray[i] = 0;
			}
			int num = (Seed == int.MinValue) ? int.MaxValue : Math.Abs(Seed);
			int num2 = 161803398 - num;
			this.SeedArray[55] = num2;
			int num3 = 1;
			for (int j = 1; j < 55; j++)
			{
				int num4 = 21 * j % 55;
				this.SeedArray[num4] = num3;
				num3 = num2 - num3;
				if (num3 < 0)
				{
					num3 += int.MaxValue;
				}
				num2 = this.SeedArray[num4];
			}
			for (int k = 1; k < 5; k++)
			{
				for (int l = 1; l < 56; l++)
				{
					this.SeedArray[l] -= this.SeedArray[1 + (l + 30) % 55];
					if (this.SeedArray[l] < 0)
					{
						this.SeedArray[l] += int.MaxValue;
					}
				}
			}
			this.inext = 0U;
		}

		// Token: 0x06001F2C RID: 7980 RVA: 0x0052EDC0 File Offset: 0x0052CFC0
		protected double Sample()
		{
			return (double)this.InternalSample() * 4.656612875245797E-10;
		}

		// Token: 0x06001F2D RID: 7981 RVA: 0x0052EDD4 File Offset: 0x0052CFD4
		private int InternalSample()
		{
			uint num = this.inext + 1U;
			if (num > 55U)
			{
				num = 1U;
			}
			uint num2 = num + 21U;
			if (num2 > 55U)
			{
				num2 -= 55U;
			}
			int[] seedArray = this.SeedArray;
			int num3 = seedArray[(int)num] - seedArray[(int)num2];
			if (num3 == 2147483647)
			{
				num3--;
			}
			num3 += (num3 >> 31 & int.MaxValue);
			seedArray[(int)num] = num3;
			this.inext = num;
			return num3;
		}

		// Token: 0x06001F2E RID: 7982 RVA: 0x0052EE34 File Offset: 0x0052D034
		public int Peek()
		{
			uint num = this.inext + 1U;
			if (num > 55U)
			{
				num = 1U;
			}
			uint num2 = num + 21U;
			if (num2 > 55U)
			{
				num2 -= 55U;
			}
			return this.SeedArray[(int)num] - this.SeedArray[(int)num2];
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x0052EE71 File Offset: 0x0052D071
		public int Next()
		{
			return this.InternalSample();
		}

		// Token: 0x06001F30 RID: 7984 RVA: 0x0052EE7C File Offset: 0x0052D07C
		private double GetSampleForLargeRange()
		{
			int num = this.InternalSample();
			if (this.InternalSample() % 2 == 0)
			{
				num = -num;
			}
			return ((double)num + 2147483646.0) / 4294967293.0;
		}

		// Token: 0x06001F31 RID: 7985 RVA: 0x0052EEBC File Offset: 0x0052D0BC
		public int Next(int minValue, int maxValue)
		{
			if (minValue > maxValue)
			{
				throw new ArgumentOutOfRangeException("minValue", "minValue must be less than maxValue");
			}
			long num = (long)maxValue - (long)minValue;
			if (num <= 2147483647L)
			{
				return (int)(this.Sample() * (double)num) + minValue;
			}
			return (int)((long)(this.GetSampleForLargeRange() * (double)num) + (long)minValue);
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x0052EF07 File Offset: 0x0052D107
		public int Next(int maxValue)
		{
			if (maxValue < 0)
			{
				throw new ArgumentOutOfRangeException("maxValue", "maxValue must be positive.");
			}
			return (int)(this.Sample() * (double)maxValue);
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x0052EF27 File Offset: 0x0052D127
		public double NextDouble()
		{
			return this.Sample();
		}

		// Token: 0x06001F34 RID: 7988 RVA: 0x0052EF30 File Offset: 0x0052D130
		public void NextBytes(byte[] buffer)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			for (int i = 0; i < buffer.Length; i++)
			{
				buffer[i] = (byte)(this.InternalSample() % 256);
			}
		}

		// Token: 0x0400195F RID: 6495
		private const int MBIG = 2147483647;

		// Token: 0x04001960 RID: 6496
		private const int MSEED = 161803398;

		// Token: 0x04001961 RID: 6497
		private const int MZ = 0;

		// Token: 0x04001962 RID: 6498
		private uint inext;

		// Token: 0x04001963 RID: 6499
		private int[] SeedArray = new int[56];
	}
}
