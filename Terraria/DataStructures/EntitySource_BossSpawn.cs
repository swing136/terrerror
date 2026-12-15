using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AC1 RID: 2753
	public class EntitySource_BossSpawn : IEntitySource
	{
		// Token: 0x06004FEC RID: 20460 RVA: 0x006D7339 File Offset: 0x006D5539
		public EntitySource_BossSpawn(IEntitySourceTarget entity)
		{
			this.Entity = entity;
		}

		// Token: 0x04007737 RID: 30519
		public readonly IEntitySourceTarget Entity;
	}
}
