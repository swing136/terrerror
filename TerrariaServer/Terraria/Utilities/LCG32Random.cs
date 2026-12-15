using System;

namespace Terraria.Utilities
{
	// Token: 0x020001A3 RID: 419
	public struct LCG32Random
	{
		// Token: 0x06001A8F RID: 6799 RVA: 0x004F90AF File Offset: 0x004F72AF
		public LCG32Random(uint seed)
		{
			this.state = seed;
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x004F90B8 File Offset: 0x004F72B8
		public void Advance()
		{
			this.state = this.state * 2438952949U + 1U;
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x004F90CE File Offset: 0x004F72CE
		public uint Next(uint maxValue)
		{
			this.Advance();
			return (uint)((ulong)this.state * (ulong)maxValue >> 32);
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x004F90E4 File Offset: 0x004F72E4
		public int Next(int maxValue)
		{
			if (maxValue < 0)
			{
				throw new ArgumentOutOfRangeException("maxValue", "maxValue must be positive.");
			}
			return (int)this.Next((uint)maxValue);
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x004F9101 File Offset: 0x004F7301
		public int Next(int minValue, int maxValue)
		{
			return minValue + (int)this.Next((uint)(maxValue - minValue));
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x004F910E File Offset: 0x004F730E
		public double NextDouble()
		{
			this.Advance();
			return this.state / 4294967296.0;
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x004F9128 File Offset: 0x004F7328
		public float NextFloat()
		{
			return (float)this.NextDouble();
		}

		// Token: 0x04001656 RID: 5718
		public uint state;
	}
}
