using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A84 RID: 2692
	public interface ISearchFilter<T> : IEntryFilter<T>
	{
		// Token: 0x06004F56 RID: 20310
		void SetSearch(string searchText);
	}
}
