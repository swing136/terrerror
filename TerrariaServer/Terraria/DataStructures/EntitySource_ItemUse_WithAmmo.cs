using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AA6 RID: 2726
	public class EntitySource_ItemUse_WithAmmo : EntitySource_ItemUse
	{
		// Token: 0x06004F9A RID: 20378 RVA: 0x006D4D84 File Offset: 0x006D2F84
		public EntitySource_ItemUse_WithAmmo(IEntitySourceTarget entity, Item item, int ammoItemIdUsed) : base(entity, item)
		{
			this.AmmoItemIdUsed = ammoItemIdUsed;
		}

		// Token: 0x04007707 RID: 30471
		public readonly int AmmoItemIdUsed;
	}
}
