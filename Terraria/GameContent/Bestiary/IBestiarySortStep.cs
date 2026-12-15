using System;
using System.Collections.Generic;
using Terraria.DataStructures;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000720 RID: 1824
	public interface IBestiarySortStep : IEntrySortStep<BestiaryEntry>, IComparer<BestiaryEntry>
	{
		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x060039B5 RID: 14773
		bool HiddenFromSortOptions { get; }
	}
}
