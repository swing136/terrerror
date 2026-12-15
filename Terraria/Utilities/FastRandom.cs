using System;

namespace Terraria.Utilities
{
	// Token: 0x02000204 RID: 516
	public struct FastRandom
	{
		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06001EBE RID: 7870 RVA: 0x0052D21D File Offset: 0x0052B41D
		// (set) Token: 0x06001EBF RID: 7871 RVA: 0x0052D225 File Offset: 0x0052B425
		public ulong Seed { get; private set; }

		// Token: 0x06001EC0 RID: 7872 RVA: 0x0052D22E File Offset: 0x0052B42E
		public FastRandom(ulong seed)
		{
			this = default(FastRandom);
			this.Seed = seed;
		}

		// Token: 0x06001EC1 RID: 7873 RVA: 0x0052D23E File Offset: 0x0052B43E
		public FastRandom(int seed)
		{
			this = default(FastRandom);
			this.Seed = (ulong)((long)seed);
		}

		// Token: 0x06001EC2 RID: 7874 RVA: 0x0052D24F File Offset: 0x0052B44F
		public FastRandom WithModifier(ulong modifier)
		{
			return new FastRandom(FastRandom.NextSeed(modifier) ^ this.Seed);
		}

		// Token: 0x06001EC3 RID: 7875 RVA: 0x0052D263 File Offset: 0x0052B463
		public FastRandom WithModifier(int x, int y)
		{
			return this.WithModifier((ulong)((long)x + (long)((ulong)-1640531527) + ((long)y << 6) + (long)((ulong)((long)y) >> 2)));
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x0052D280 File Offset: 0x0052B480
		public static FastRandom CreateWithRandomSeed()
		{
			return new FastRandom((ulong)((long)Guid.NewGuid().GetHashCode()));
		}

		// Token: 0x06001EC5 RID: 7877 RVA: 0x0052D2A6 File Offset: 0x0052B4A6
		public void NextSeed()
		{
			this.Seed = FastRandom.NextSeed(this.Seed);
		}

		// Token: 0x06001EC6 RID: 7878 RVA: 0x0052D2B9 File Offset: 0x0052B4B9
		private int NextBits(int bits)
		{
			this.Seed = FastRandom.NextSeed(this.Seed);
			return (int)(this.Seed >> 48 - bits);
		}

		// Token: 0x06001EC7 RID: 7879 RVA: 0x0052D2DB File Offset: 0x0052B4DB
		public float NextFloat()
		{
			return (float)this.NextBits(24) * 5.9604645E-08f;
		}

		// Token: 0x06001EC8 RID: 7880 RVA: 0x0052D2EC File Offset: 0x0052B4EC
		public double NextDouble()
		{
			return (double)((float)this.NextBits(32) * 4.656613E-10f);
		}

		// Token: 0x06001EC9 RID: 7881 RVA: 0x0052D300 File Offset: 0x0052B500
		public int Next(int max)
		{
			if ((max & -max) == max)
			{
				return (int)((long)max * (long)this.NextBits(31) >> 31);
			}
			int num;
			int num2;
			do
			{
				num = this.NextBits(31);
				num2 = num % max;
			}
			while (num - num2 + (max - 1) < 0);
			return num2;
		}

		// Token: 0x06001ECA RID: 7882 RVA: 0x0052D33D File Offset: 0x0052B53D
		public int Next(int min, int max)
		{
			return this.Next(max - min) + min;
		}

		// Token: 0x06001ECB RID: 7883 RVA: 0x0042AB81 File Offset: 0x00428D81
		private static ulong NextSeed(ulong seed)
		{
			return seed * 25214903917UL + 11UL & 281474976710655UL;
		}

		// Token: 0x04001926 RID: 6438
		private const ulong RANDOM_MULTIPLIER = 25214903917UL;

		// Token: 0x04001927 RID: 6439
		private const ulong RANDOM_ADD = 11UL;

		// Token: 0x04001928 RID: 6440
		private const ulong RANDOM_MASK = 281474976710655UL;
	}
}
