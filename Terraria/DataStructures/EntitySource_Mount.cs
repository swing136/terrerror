using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AB2 RID: 2738
	public class EntitySource_Mount : IEntitySource
	{
		// Token: 0x06004FDD RID: 20445 RVA: 0x006D72BD File Offset: 0x006D54BD
		public EntitySource_Mount(IEntitySourceTarget entity, int mountId)
		{
			this.Entity = entity;
			this.MountId = mountId;
		}

		// Token: 0x0400772F RID: 30511
		public readonly IEntitySourceTarget Entity;

		// Token: 0x04007730 RID: 30512
		public readonly int MountId;
	}
}
