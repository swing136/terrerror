using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AAD RID: 2733
	public class EntitySource_Parent : IEntitySource
	{
		// Token: 0x06004FD8 RID: 20440 RVA: 0x006D7254 File Offset: 0x006D5454
		public EntitySource_Parent(IEntitySourceTarget entity)
		{
			this.Entity = entity;
		}

		// Token: 0x04007726 RID: 30502
		public readonly IEntitySourceTarget Entity;
	}
}
