using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AC2 RID: 2754
	public class EntitySource_TileEntity : IEntitySource
	{
		// Token: 0x06004FB6 RID: 20406 RVA: 0x006D4EB6 File Offset: 0x006D30B6
		public EntitySource_TileEntity(TileEntity tileEntity)
		{
			this.TileEntity = tileEntity;
		}

		// Token: 0x0400771B RID: 30491
		public TileEntity TileEntity;
	}
}
