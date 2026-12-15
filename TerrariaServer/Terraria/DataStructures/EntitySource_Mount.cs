using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AA7 RID: 2727
	public class EntitySource_Mount : IEntitySource
	{
		// Token: 0x06004F9B RID: 20379 RVA: 0x006D4D95 File Offset: 0x006D2F95
		public EntitySource_Mount(IEntitySourceTarget entity, int mountId)
		{
			this.Entity = entity;
			this.MountId = mountId;
		}

		// Token: 0x04007708 RID: 30472
		public readonly IEntitySourceTarget Entity;

		// Token: 0x04007709 RID: 30473
		public readonly int MountId;
	}
}
