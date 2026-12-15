using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AC9 RID: 2761
	public class EntitySource_OnHit_AccessoryProc : AEntitySource_OnHit
	{
		// Token: 0x06004FF4 RID: 20468 RVA: 0x006D73BC File Offset: 0x006D55BC
		public EntitySource_OnHit_AccessoryProc(IEntitySourceTarget entityStriking, IEntitySourceTarget entityStruck, int itemType) : base(entityStriking, entityStruck)
		{
			this.ItemType = itemType;
		}

		// Token: 0x04007740 RID: 30528
		public readonly int ItemType;
	}
}
