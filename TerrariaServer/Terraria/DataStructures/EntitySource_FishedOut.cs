using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AB8 RID: 2744
	public class EntitySource_FishedOut : IEntitySource
	{
		// Token: 0x06004FAC RID: 20396 RVA: 0x006D4E2F File Offset: 0x006D302F
		public EntitySource_FishedOut(IEntitySourceTarget entity)
		{
			this.Entity = entity;
		}

		// Token: 0x04007712 RID: 30482
		public readonly IEntitySourceTarget Entity;
	}
}
