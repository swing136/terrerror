using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AC2 RID: 2754
	public class EntitySource_DropAsItem : IEntitySource
	{
		// Token: 0x06004FED RID: 20461 RVA: 0x006D7348 File Offset: 0x006D5548
		public EntitySource_DropAsItem(IEntitySourceTarget entity)
		{
			this.Entity = entity;
		}

		// Token: 0x04007738 RID: 30520
		public readonly IEntitySourceTarget Entity;
	}
}
