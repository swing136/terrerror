using System;
using System.Collections.Generic;

namespace Terraria.DataStructures
{
	// Token: 0x02000A75 RID: 2677
	public interface IEntrySortStep<T> : IComparer<T>
	{
		// Token: 0x06004EF4 RID: 20212
		string GetDisplayNameKey();
	}
}
