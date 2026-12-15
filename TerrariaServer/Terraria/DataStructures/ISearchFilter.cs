using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A76 RID: 2678
	public interface ISearchFilter<T> : IEntryFilter<T>
	{
		// Token: 0x06004EF5 RID: 20213
		void SetSearch(string searchText);
	}
}
