using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AB7 RID: 2743
	public class EntitySource_DropAsItem : IEntitySource
	{
		// Token: 0x06004FAB RID: 20395 RVA: 0x006D4E20 File Offset: 0x006D3020
		public EntitySource_DropAsItem(IEntitySourceTarget entity)
		{
			this.Entity = entity;
		}

		// Token: 0x04007711 RID: 30481
		public readonly IEntitySourceTarget Entity;
	}
}
