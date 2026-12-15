using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AB0 RID: 2736
	public class EntitySource_ItemOpen : IEntitySource
	{
		// Token: 0x06004FDB RID: 20443 RVA: 0x006D7296 File Offset: 0x006D5496
		public EntitySource_ItemOpen(IEntitySourceTarget entity, int itemType)
		{
			this.Entity = entity;
			this.ItemType = itemType;
		}

		// Token: 0x0400772C RID: 30508
		public readonly IEntitySourceTarget Entity;

		// Token: 0x0400772D RID: 30509
		public readonly int ItemType;
	}
}
