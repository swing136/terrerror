using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AA2 RID: 2722
	public class EntitySource_Parent : IEntitySource
	{
		// Token: 0x06004F96 RID: 20374 RVA: 0x006D4D2C File Offset: 0x006D2F2C
		public EntitySource_Parent(IEntitySourceTarget entity)
		{
			this.Entity = entity;
		}

		// Token: 0x040076FF RID: 30463
		public readonly IEntitySourceTarget Entity;
	}
}
