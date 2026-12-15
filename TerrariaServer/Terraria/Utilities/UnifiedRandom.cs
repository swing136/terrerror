using System;

namespace Terraria.Utilities
{
	// Token: 0x020001B9 RID: 441
	[Serializable]
	public class UnifiedRandom
	{
		// Token: 0x06001AF6 RID: 6902 RVA: 0x004FAB14 File Offset: 0x004F8D14
		public UnifiedRandom() : this(Environment.TickCount)
		{
		}

		// Token: 0x06001AF7 RID: 6903 RVA: 0x004FAB21 File Offset: 0x004F8D21
		public UnifiedRandom(int Seed)
		{
			this.SetSeed(Seed);
		}

		// Token: 0x06001AF8 RID: 6904 RVA: 0x004FAB40 File Offset: 0x004F8D40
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

		// Token: 0x06001AF9 RID: 6905 RVA: 0x004FAC40 File Offset: 0x004F8E40
		protected double Sample()
		{
			return (double)this.InternalSample() * 4.656612875245797E-10;
		}

		// Token: 0x06001AFA RID: 6906 RVA: 0x004FAC54 File Offset: 0x004F8E54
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

		// Token: 0x06001AFB RID: 6907 RVA: 0x004FACB4 File Offset: 0x004F8EB4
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

		// Token: 0x06001AFC RID: 6908 RVA: 0x004FACF1 File Offset: 0x004F8EF1
		public int Next()
		{
			return this.InternalSample();
		}

		// Token: 0x06001AFD RID: 6909 RVA: 0x004FACFC File Offset: 0x004F8EFC
		private double GetSampleForLargeRange()
		{
			int num = this.InternalSample();
			if (this.InternalSample() % 2 == 0)
			{
				num = -num;
			}
			return ((double)num + 2147483646.0) / 4294967293.0;
		}

		// Token: 0x06001AFE RID: 6910 RVA: 0x004FAD3C File Offset: 0x004F8F3C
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

		// Token: 0x06001AFF RID: 6911 RVA: 0x004FAD87 File Offset: 0x004F8F87
		public int Next(int maxValue)
		{
			if (maxValue < 0)
			{
				throw new ArgumentOutOfRangeException("maxValue", "maxValue must be positive.");
			}
			return (int)(this.Sample() * (double)maxValue);
		}

		// Token: 0x06001B00 RID: 6912 RVA: 0x004FADA7 File Offset: 0x004F8FA7
		public double NextDouble()
		{
			return this.Sample();
		}

		// Token: 0x06001B01 RID: 6913 RVA: 0x004FADB0 File Offset: 0x004F8FB0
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

		// Token: 0x0400169F RID: 5791
		private const int MBIG = 2147483647;

		// Token: 0x040016A0 RID: 5792
		private const int MSEED = 161803398;

		// Token: 0x040016A1 RID: 5793
		private const int MZ = 0;

		// Token: 0x040016A2 RID: 5794
		private uint inext;

		// Token: 0x040016A3 RID: 5795
		private int[] SeedArray = new int[56];
	}
}
