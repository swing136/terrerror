using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000ABA RID: 2746
	public class EntitySource_ByProjectileSourceId : IEntitySource
	{
		// Token: 0x06004FE5 RID: 20453 RVA: 0x006D7314 File Offset: 0x006D5514
		public EntitySource_ByProjectileSourceId(int projectileSourceId)
		{
			this.SourceId = projectileSourceId;
		}

		// Token: 0x04007734 RID: 30516
		public readonly int SourceId;
	}
}
