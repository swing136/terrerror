using System;
using Terraria.UI;

namespace Terraria.DataStructures
{
	// Token: 0x02000A74 RID: 2676
	public interface IEntryFilter<T>
	{
		// Token: 0x06004EF1 RID: 20209
		bool FitsFilter(T entry);

		// Token: 0x06004EF2 RID: 20210
		string GetDisplayNameKey();

		// Token: 0x06004EF3 RID: 20211
		UIElement GetImage();
	}
}
