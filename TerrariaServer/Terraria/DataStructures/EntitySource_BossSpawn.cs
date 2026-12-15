using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AB6 RID: 2742
	public class EntitySource_BossSpawn : IEntitySource
	{
		// Token: 0x06004FAA RID: 20394 RVA: 0x006D4E11 File Offset: 0x006D3011
		public EntitySource_BossSpawn(IEntitySourceTarget entity)
		{
			this.Entity = entity;
		}

		// Token: 0x04007710 RID: 30480
		public readonly IEntitySourceTarget Entity;
	}
}
