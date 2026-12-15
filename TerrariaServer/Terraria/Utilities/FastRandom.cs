using System;

namespace Terraria.Utilities
{
	// Token: 0x020001A0 RID: 416
	public struct FastRandom
	{
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06001A69 RID: 6761 RVA: 0x004F8A71 File Offset: 0x004F6C71
		// (set) Token: 0x06001A6A RID: 6762 RVA: 0x004F8A79 File Offset: 0x004F6C79
		public ulong Seed { get; private set; }

		// Token: 0x06001A6B RID: 6763 RVA: 0x004F8A82 File Offset: 0x004F6C82
		public FastRandom(ulong seed)
		{
			this = default(FastRandom);
			this.Seed = seed;
		}

		// Token: 0x06001A6C RID: 6764 RVA: 0x004F8A92 File Offset: 0x004F6C92
		public FastRandom(int seed)
		{
			this = default(FastRandom);
			this.Seed = (ulong)((long)seed);
		}

		// Token: 0x06001A6D RID: 6765 RVA: 0x004F8AA3 File Offset: 0x004F6CA3
		public FastRandom WithModifier(ulong modifier)
		{
			return new FastRandom(FastRandom.NextSeed(modifier) ^ this.Seed);
		}

		// Token: 0x06001A6E RID: 6766 RVA: 0x004F8AB7 File Offset: 0x004F6CB7
		public FastRandom WithModifier(int x, int y)
		{
			return this.WithModifier((ulong)((long)x + (long)((ulong)-1640531527) + ((long)y << 6) + (long)((ulong)((long)y) >> 2)));
		}

		// Token: 0x06001A6F RID: 6767 RVA: 0x004F8AD4 File Offset: 0x004F6CD4
		public static FastRandom CreateWithRandomSeed()
		{
			return new FastRandom((ulong)((long)Guid.NewGuid().GetHashCode()));
		}

		// Token: 0x06001A70 RID: 6768 RVA: 0x004F8AFA File Offset: 0x004F6CFA
		public void NextSeed()
		{
			this.Seed = FastRandom.NextSeed(this.Seed);
		}

		// Token: 0x06001A71 RID: 6769 RVA: 0x004F8B0D File Offset: 0x004F6D0D
		private int NextBits(int bits)
		{
			this.Seed = FastRandom.NextSeed(this.Seed);
			return (int)(this.Seed >> 48 - bits);
		}

		// Token: 0x06001A72 RID: 6770 RVA: 0x004F8B2F File Offset: 0x004F6D2F
		public float NextFloat()
		{
			return (float)this.NextBits(24) * 5.9604645E-08f;
		}

		// Token: 0x06001A73 RID: 6771 RVA: 0x004F8B40 File Offset: 0x004F6D40
		public double NextDouble()
		{
			return (double)((float)this.NextBits(32) * 4.656613E-10f);
		}

		// Token: 0x06001A74 RID: 6772 RVA: 0x004F8B54 File Offset: 0x004F6D54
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

		// Token: 0x06001A75 RID: 6773 RVA: 0x004F8B91 File Offset: 0x004F6D91
		public int Next(int min, int max)
		{
			return this.Next(max - min) + min;
		}

		// Token: 0x06001A76 RID: 6774 RVA: 0x0042BB01 File Offset: 0x00429D01
		private static ulong NextSeed(ulong seed)
		{
			return seed * 25214903917UL + 11UL & 281474976710655UL;
		}

		// Token: 0x0400164F RID: 5711
		private const ulong RANDOM_MULTIPLIER = 25214903917UL;

		// Token: 0x04001650 RID: 5712
		private const ulong RANDOM_ADD = 11UL;

		// Token: 0x04001651 RID: 5713
		private const ulong RANDOM_MASK = 281474976710655UL;
	}
}
