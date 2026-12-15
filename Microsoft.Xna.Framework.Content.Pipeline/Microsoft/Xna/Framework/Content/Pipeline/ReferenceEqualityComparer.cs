using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020001B2 RID: 434
	internal class ReferenceEqualityComparer<T> : IEqualityComparer<T>
	{
		// Token: 0x0600095F RID: 2399 RVA: 0x0002DE14 File Offset: 0x0002D214
		public bool Equals(T x, T y)
		{
			return object.ReferenceEquals(x, y);
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x0002DE34 File Offset: 0x0002D234
		public int GetHashCode(T obj)
		{
			return obj.GetHashCode();
		}
	}
}
