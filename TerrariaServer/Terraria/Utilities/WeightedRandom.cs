using System;
using System.Collections.Generic;
using System.Linq;

namespace Terraria.Utilities
{
	// Token: 0x020001BA RID: 442
	public class WeightedRandom<T>
	{
		// Token: 0x06001B02 RID: 6914 RVA: 0x004FADE9 File Offset: 0x004F8FE9
		public WeightedRandom()
		{
			this.random = new UnifiedRandom();
		}

		// Token: 0x06001B03 RID: 6915 RVA: 0x004FAE0E File Offset: 0x004F900E
		public WeightedRandom(int seed)
		{
			this.random = new UnifiedRandom(seed);
		}

		// Token: 0x06001B04 RID: 6916 RVA: 0x004FAE34 File Offset: 0x004F9034
		public WeightedRandom(UnifiedRandom random)
		{
			this.random = random;
		}

		// Token: 0x06001B05 RID: 6917 RVA: 0x004FAE55 File Offset: 0x004F9055
		public WeightedRandom(params Tuple<T, double>[] theElements)
		{
			this.random = new UnifiedRandom();
			this.elements = theElements.ToList<Tuple<T, double>>();
		}

		// Token: 0x06001B06 RID: 6918 RVA: 0x004FAE86 File Offset: 0x004F9086
		public WeightedRandom(int seed, params Tuple<T, double>[] theElements)
		{
			this.random = new UnifiedRandom(seed);
			this.elements = theElements.ToList<Tuple<T, double>>();
		}

		// Token: 0x06001B07 RID: 6919 RVA: 0x004FAEB8 File Offset: 0x004F90B8
		public WeightedRandom(UnifiedRandom random, params Tuple<T, double>[] theElements)
		{
			this.random = random;
			this.elements = theElements.ToList<Tuple<T, double>>();
		}

		// Token: 0x06001B08 RID: 6920 RVA: 0x004FAEE5 File Offset: 0x004F90E5
		public void Add(T element, double weight = 1.0)
		{
			this.elements.Add(new Tuple<T, double>(element, weight));
			this.needsRefresh = true;
		}

		// Token: 0x06001B09 RID: 6921 RVA: 0x004FAF00 File Offset: 0x004F9100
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

		// Token: 0x06001B0A RID: 6922 RVA: 0x004FAF98 File Offset: 0x004F9198
		public void CalculateTotalWeight()
		{
			this._totalWeight = 0.0;
			foreach (Tuple<T, double> tuple in this.elements)
			{
				this._totalWeight += tuple.Item2;
			}
			this.needsRefresh = false;
		}

		// Token: 0x06001B0B RID: 6923 RVA: 0x004FB010 File Offset: 0x004F9210
		public void Clear()
		{
			this.elements.Clear();
		}

		// Token: 0x06001B0C RID: 6924 RVA: 0x004FB01D File Offset: 0x004F921D
		public static implicit operator T(WeightedRandom<T> weightedRandom)
		{
			return weightedRandom.Get();
		}

		// Token: 0x040016A4 RID: 5796
		public readonly List<Tuple<T, double>> elements = new List<Tuple<T, double>>();

		// Token: 0x040016A5 RID: 5797
		public readonly UnifiedRandom random;

		// Token: 0x040016A6 RID: 5798
		public bool needsRefresh = true;

		// Token: 0x040016A7 RID: 5799
		private double _totalWeight;
	}
}
