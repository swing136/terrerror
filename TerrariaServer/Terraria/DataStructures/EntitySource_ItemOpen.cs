using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AA5 RID: 2725
	public class EntitySource_ItemOpen : IEntitySource
	{
		// Token: 0x06004F99 RID: 20377 RVA: 0x006D4D6E File Offset: 0x006D2F6E
		public EntitySource_ItemOpen(IEntitySourceTarget entity, int itemType)
		{
			this.Entity = entity;
			this.ItemType = itemType;
		}

		// Token: 0x04007705 RID: 30469
		public readonly IEntitySourceTarget Entity;

		// Token: 0x04007706 RID: 30470
		public readonly int ItemType;
	}
}
