using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000ACD RID: 2765
	public class EntitySource_TileEntity : IEntitySource
	{
		// Token: 0x06004FF8 RID: 20472 RVA: 0x006D73DE File Offset: 0x006D55DE
		public EntitySource_TileEntity(TileEntity tileEntity)
		{
			this.TileEntity = tileEntity;
		}

		// Token: 0x04007742 RID: 30530
		public TileEntity TileEntity;
	}
}
