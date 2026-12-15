using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AB0 RID: 2736
	public class EntitySource_ByItemSourceId : IEntitySource
	{
		// Token: 0x06004FA4 RID: 20388 RVA: 0x006D4DFB File Offset: 0x006D2FFB
		public EntitySource_ByItemSourceId(IEntitySourceTarget entity, int itemSourceId)
		{
			this.Entity = entity;
			this.SourceId = itemSourceId;
		}

		// Token: 0x0400770E RID: 30478
		public readonly IEntitySourceTarget Entity;

		// Token: 0x0400770F RID: 30479
		public readonly int SourceId;
	}
}
