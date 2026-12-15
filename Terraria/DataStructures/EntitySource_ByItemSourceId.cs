using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000ABB RID: 2747
	public class EntitySource_ByItemSourceId : IEntitySource
	{
		// Token: 0x06004FE6 RID: 20454 RVA: 0x006D7323 File Offset: 0x006D5523
		public EntitySource_ByItemSourceId(IEntitySourceTarget entity, int itemSourceId)
		{
			this.Entity = entity;
			this.SourceId = itemSourceId;
		}

		// Token: 0x04007735 RID: 30517
		public readonly IEntitySourceTarget Entity;

		// Token: 0x04007736 RID: 30518
		public readonly int SourceId;
	}
}
