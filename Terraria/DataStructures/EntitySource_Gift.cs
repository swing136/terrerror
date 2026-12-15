using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AC4 RID: 2756
	public class EntitySource_Gift : IEntitySource
	{
		// Token: 0x06004FEF RID: 20463 RVA: 0x006D7366 File Offset: 0x006D5566
		public EntitySource_Gift(Entity entity)
		{
			this.Entity = entity;
		}

		// Token: 0x0400773A RID: 30522
		public readonly IEntitySourceTarget Entity;
	}
}
