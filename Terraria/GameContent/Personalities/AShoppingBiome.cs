using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x020008B3 RID: 2227
	public abstract class AShoppingBiome
	{
		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x0600455A RID: 17754 RVA: 0x0065428D File Offset: 0x0065248D
		// (set) Token: 0x0600455B RID: 17755 RVA: 0x00654295 File Offset: 0x00652495
		public string NameKey { get; protected set; }

		// Token: 0x0600455C RID: 17756
		public abstract bool IsInBiome(Player player);
	}
}
