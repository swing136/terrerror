using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AAF RID: 2735
	public class EntitySource_ItemUse : IEntitySource
	{
		// Token: 0x06004FDA RID: 20442 RVA: 0x006D7280 File Offset: 0x006D5480
		public EntitySource_ItemUse(IEntitySourceTarget entity, Item item)
		{
			this.Entity = entity;
			this.Item = item;
		}

		// Token: 0x0400772A RID: 30506
		public readonly IEntitySourceTarget Entity;

		// Token: 0x0400772B RID: 30507
		public readonly Item Item;
	}
}
