using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000ABD RID: 2749
	public class EntitySource_OnHit_ByItemSourceID : AEntitySource_OnHit
	{
		// Token: 0x06004FB1 RID: 20401 RVA: 0x006D4E83 File Offset: 0x006D3083
		public EntitySource_OnHit_ByItemSourceID(IEntitySourceTarget entityStriking, IEntitySourceTarget entityStruck, int itemSourceId) : base(entityStriking, entityStruck)
		{
			this.SourceId = itemSourceId;
		}

		// Token: 0x04007718 RID: 30488
		public readonly int SourceId;
	}
}
