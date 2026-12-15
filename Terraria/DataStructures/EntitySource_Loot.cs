using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AC5 RID: 2757
	public class EntitySource_Loot : IEntitySource
	{
		// Token: 0x06004FF0 RID: 20464 RVA: 0x006D7375 File Offset: 0x006D5575
		public EntitySource_Loot(IEntitySourceTarget entity)
		{
			this.Entity = entity;
		}

		// Token: 0x0400773B RID: 30523
		public readonly IEntitySourceTarget Entity;
	}
}
