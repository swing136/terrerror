using System;
using System.Collections.Generic;

namespace Terraria.DataStructures
{
	// Token: 0x02000A83 RID: 2691
	public interface IEntrySortStep<T> : IComparer<T>
	{
		// Token: 0x06004F55 RID: 20309
		string GetDisplayNameKey();
	}
}
