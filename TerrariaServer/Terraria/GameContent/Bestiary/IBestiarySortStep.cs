using System;
using System.Collections.Generic;
using Terraria.DataStructures;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009A1 RID: 2465
	public interface IBestiarySortStep : IEntrySortStep<BestiaryEntry>, IComparer<BestiaryEntry>
	{
		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06004B2F RID: 19247
		bool HiddenFromSortOptions { get; }
	}
}
