using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000ABE RID: 2750
	public class EntitySource_OnHit_AccessoryProc : AEntitySource_OnHit
	{
		// Token: 0x06004FB2 RID: 20402 RVA: 0x006D4E94 File Offset: 0x006D3094
		public EntitySource_OnHit_AccessoryProc(IEntitySourceTarget entityStriking, IEntitySourceTarget entityStruck, int itemType) : base(entityStriking, entityStruck)
		{
			this.ItemType = itemType;
		}

		// Token: 0x04007719 RID: 30489
		public readonly int ItemType;
	}
}
