using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x02000758 RID: 1880
	public abstract class AShoppingBiome
	{
		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06003EFA RID: 16122 RVA: 0x006327C9 File Offset: 0x006309C9
		// (set) Token: 0x06003EFB RID: 16123 RVA: 0x006327D1 File Offset: 0x006309D1
		public string NameKey { get; protected set; }

		// Token: 0x06003EFC RID: 16124
		public abstract bool IsInBiome(Player player);
	}
}
