using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AA4 RID: 2724
	public class EntitySource_ItemUse : IEntitySource
	{
		// Token: 0x06004F98 RID: 20376 RVA: 0x006D4D58 File Offset: 0x006D2F58
		public EntitySource_ItemUse(IEntitySourceTarget entity, Item item)
		{
			this.Entity = entity;
			this.Item = item;
		}

		// Token: 0x04007703 RID: 30467
		public readonly IEntitySourceTarget Entity;

		// Token: 0x04007704 RID: 30468
		public readonly Item Item;
	}
}
