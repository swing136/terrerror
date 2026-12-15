using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000ABA RID: 2746
	public class EntitySource_Loot : IEntitySource
	{
		// Token: 0x06004FAE RID: 20398 RVA: 0x006D4E4D File Offset: 0x006D304D
		public EntitySource_Loot(IEntitySourceTarget entity)
		{
			this.Entity = entity;
		}

		// Token: 0x04007714 RID: 30484
		public readonly IEntitySourceTarget Entity;
	}
}
