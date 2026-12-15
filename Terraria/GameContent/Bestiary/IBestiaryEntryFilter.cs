using System;
using Terraria.DataStructures;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000719 RID: 1817
	public interface IBestiaryEntryFilter : IEntryFilter<BestiaryEntry>
	{
		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x0600399A RID: 14746
		bool? ForcedDisplay { get; }
	}
}
