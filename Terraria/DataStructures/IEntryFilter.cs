using System;
using Terraria.UI;

namespace Terraria.DataStructures
{
	// Token: 0x02000A82 RID: 2690
	public interface IEntryFilter<T>
	{
		// Token: 0x06004F52 RID: 20306
		bool FitsFilter(T entry);

		// Token: 0x06004F53 RID: 20307
		string GetDisplayNameKey();

		// Token: 0x06004F54 RID: 20308
		UIElement GetImage();
	}
}
