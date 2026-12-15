using System;

namespace Terraria.Utilities
{
	// Token: 0x02000200 RID: 512
	public struct LCG32Random
	{
		// Token: 0x06001EA1 RID: 7841 RVA: 0x0052CDA1 File Offset: 0x0052AFA1
		public LCG32Random(uint seed)
		{
			this.state = seed;
		}

		// Token: 0x06001EA2 RID: 7842 RVA: 0x0052CDAA File Offset: 0x0052AFAA
		public void Advance()
		{
			this.state = this.state * 2438952949U + 1U;
		}

		// Token: 0x06001EA3 RID: 7843 RVA: 0x0052CDC0 File Offset: 0x0052AFC0
		public uint Next(uint maxValue)
		{
			this.Advance();
			return (uint)((ulong)this.state * (ulong)maxValue >> 32);
		}

		// Token: 0x06001EA4 RID: 7844 RVA: 0x0052CDD6 File Offset: 0x0052AFD6
		public int Next(int maxValue)
		{
			if (maxValue < 0)
			{
				throw new ArgumentOutOfRangeException("maxValue", "maxValue must be positive.");
			}
			return (int)this.Next((uint)maxValue);
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x0052CDF3 File Offset: 0x0052AFF3
		public int Next(int minValue, int maxValue)
		{
			return minValue + (int)this.Next((uint)(maxValue - minValue));
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x0052CE00 File Offset: 0x0052B000
		public double NextDouble()
		{
			this.Advance();
			return this.state / 4294967296.0;
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x0052CE1A File Offset: 0x0052B01A
		public float NextFloat()
		{
			return (float)this.NextDouble();
		}

		// Token: 0x0400191D RID: 6429
		public uint state;
	}
}
