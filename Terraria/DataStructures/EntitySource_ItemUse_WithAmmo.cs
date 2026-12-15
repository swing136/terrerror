using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AB1 RID: 2737
	public class EntitySource_ItemUse_WithAmmo : EntitySource_ItemUse
	{
		// Token: 0x06004FDC RID: 20444 RVA: 0x006D72AC File Offset: 0x006D54AC
		public EntitySource_ItemUse_WithAmmo(IEntitySourceTarget entity, Item item, int ammoItemIdUsed) : base(entity, item)
		{
			this.AmmoItemIdUsed = ammoItemIdUsed;
		}

		// Token: 0x0400772E RID: 30510
		public readonly int AmmoItemIdUsed;
	}
}
