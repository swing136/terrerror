using System;
using System.Collections.Generic;
using System.Linq;

namespace Terraria.Utilities
{
	// Token: 0x02000216 RID: 534
	public class WeightedRandom<T>
	{
		// Token: 0x06001F35 RID: 7989 RVA: 0x0052EF69 File Offset: 0x0052D169
		public WeightedRandom()
		{
			this.random = new UnifiedRandom();
		}

		// Token: 0x06001F36 RID: 7990 RVA: 0x0052EF8E File Offset: 0x0052D18E
		public WeightedRandom(int seed)
		{
			this.random = new UnifiedRandom(seed);
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x0052EFB4 File Offset: 0x0052D1B4
		public WeightedRandom(UnifiedRandom random)
		{
			this.random = random;
		}

		// Token: 0x06001F38 RID: 7992 RVA: 0x0052EFD5 File Offset: 0x0052D1D5
		public WeightedRandom(params Tuple<T, double>[] theElements)
		{
			this.random = new UnifiedRandom();
			this.elements = theElements.ToList<Tuple<T, double>>();
		}

		// Token: 0x06001F39 RID: 7993 RVA: 0x0052F006 File Offset: 0x0052D206
		public WeightedRandom(int seed, params Tuple<T, double>[] theElements)
		{
			this.random = new UnifiedRandom(seed);
			this.elements = theElements.ToList<Tuple<T, double>>();
		}

		// Token: 0x06001F3A RID: 7994 RVA: 0x0052F038 File Offset: 0x0052D238
		public WeightedRandom(UnifiedRandom random, params Tuple<T, double>[] theElements)
		{
			this.random = random;
			this.elements = theElements.ToList<Tuple<T, double>>();
		}

		// Token: 0x06001F3B RID: 7995 RVA: 0x0052F065 File Offset: 0x0052D265
		public void Add(T element, double weight = 1.0)
		{
			this.elements.Add(new Tuple<T, double>(element, weight));
			this.needsRefresh = true;
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x0052F080 File Offset: 0x0052D280
		public T Get()
		{
			if (this.needsRefresh)
			{
				this.CalculateTotalWeight();
			}
			double num = this.random.NextDouble();
			num *= this._totalWeight;
			foreach (Tuple<T, double> tuple in this.elements)
			{
				if (num <= tuple.Item2)
				{
					return tuple.Item1;
				}
				num -= tuple.Item2;
			}
			return default(T);
		}

		// Token: 0x06001F3D RID: 7997 RVA: 0x0052F118 File Offset: 0x0052D318
		public void CalculateTotalWeight()
		{
			this._totalWeight = 0.0;
			foreach (Tuple<T, double> tuple in this.elements)
			{
				this._totalWeight += tuple.Item2;
			}
			this.needsRefresh = false;
		}

		// Token: 0x06001F3E RID: 7998 RVA: 0x0052F190 File Offset: 0x0052D390
		public void Clear()
		{
			this.elements.Clear();
		}

		// Token: 0x06001F3F RID: 7999 RVA: 0x0052F19D File Offset: 0x0052D39D
		public static implicit operator T(WeightedRandom<T> weightedRandom)
		{
			return weightedRandom.Get();
		}

		// Token: 0x04001964 RID: 6500
		public readonly List<Tuple<T, double>> elements = new List<Tuple<T, double>>();

		// Token: 0x04001965 RID: 6501
		public readonly UnifiedRandom random;

		// Token: 0x04001966 RID: 6502
		public bool needsRefresh = true;

		// Token: 0x04001967 RID: 6503
		private double _totalWeight;
	}
}
