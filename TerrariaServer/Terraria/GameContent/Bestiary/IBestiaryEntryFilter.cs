using System;
using Terraria.DataStructures;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x0200099A RID: 2458
	public interface IBestiaryEntryFilter : IEntryFilter<BestiaryEntry>
	{
		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06004B14 RID: 19220
		bool? ForcedDisplay { get; }
	}
}
