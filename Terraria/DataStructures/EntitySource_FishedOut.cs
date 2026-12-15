using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AC3 RID: 2755
	public class EntitySource_FishedOut : IEntitySource
	{
		// Token: 0x06004FEE RID: 20462 RVA: 0x006D7357 File Offset: 0x006D5557
		public EntitySource_FishedOut(IEntitySourceTarget entity)
		{
			this.Entity = entity;
		}

		// Token: 0x04007739 RID: 30521
		public readonly IEntitySourceTarget Entity;
	}
}
