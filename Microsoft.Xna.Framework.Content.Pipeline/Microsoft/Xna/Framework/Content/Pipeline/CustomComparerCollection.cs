using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020001AE RID: 430
	internal class CustomComparerCollection<T> : ICollection<T>, IEnumerable<!0>, IEnumerable
	{
		// Token: 0x0600093D RID: 2365 RVA: 0x0002D5AC File Offset: 0x0002C9AC
		public CustomComparerCollection(IEqualityComparer<T> comparer)
		{
			this.comparer = comparer;
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0002D5D4 File Offset: 0x0002C9D4
		public void Add(T item)
		{
			this.data.Add(item);
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0002D5F0 File Offset: 0x0002C9F0
		public void Clear()
		{
			this.data.Clear();
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0002D608 File Offset: 0x0002CA08
		public bool Contains(T item)
		{
			foreach (T x in this.data)
			{
				if (this.comparer.Equals(x, item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0002D678 File Offset: 0x0002CA78
		public bool Remove(T item)
		{
			for (int i = 0; i < this.data.Count; i++)
			{
				if (this.comparer.Equals(this.data[i], item))
				{
					this.data.RemoveAt(i);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0002D6C4 File Offset: 0x0002CAC4
		public void CopyTo(T[] array, int arrayIndex)
		{
			this.data.CopyTo(array, arrayIndex);
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000943 RID: 2371 RVA: 0x0002D6E0 File Offset: 0x0002CAE0
		public int Count
		{
			get
			{
				return this.data.Count;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000944 RID: 2372 RVA: 0x0002D6F8 File Offset: 0x0002CAF8
		bool ICollection<!0>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0002D708 File Offset: 0x0002CB08
		public IEnumerator<T> GetEnumerator()
		{
			return this.data.GetEnumerator();
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0002D728 File Offset: 0x0002CB28
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.data.GetEnumerator();
		}

		// Token: 0x040003DB RID: 987
		private List<T> data = new List<T>();

		// Token: 0x040003DC RID: 988
		private IEqualityComparer<T> comparer;
	}
}
