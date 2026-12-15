using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AB9 RID: 2745
	public class EntitySource_Gift : IEntitySource
	{
		// Token: 0x06004FAD RID: 20397 RVA: 0x006D4E3E File Offset: 0x006D303E
		public EntitySource_Gift(Entity entity)
		{
			this.Entity = entity;
		}

		// Token: 0x04007713 RID: 30483
		public readonly IEntitySourceTarget Entity;
	}
}
