using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AAF RID: 2735
	public class EntitySource_ByProjectileSourceId : IEntitySource
	{
		// Token: 0x06004FA3 RID: 20387 RVA: 0x006D4DEC File Offset: 0x006D2FEC
		public EntitySource_ByProjectileSourceId(int projectileSourceId)
		{
			this.SourceId = projectileSourceId;
		}

		// Token: 0x0400770D RID: 30477
		public readonly int SourceId;
	}
}
