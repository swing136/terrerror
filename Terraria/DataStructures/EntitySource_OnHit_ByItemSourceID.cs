using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AC8 RID: 2760
	public class EntitySource_OnHit_ByItemSourceID : AEntitySource_OnHit
	{
		// Token: 0x06004FF3 RID: 20467 RVA: 0x006D73AB File Offset: 0x006D55AB
		public EntitySource_OnHit_ByItemSourceID(IEntitySourceTarget entityStriking, IEntitySourceTarget entityStruck, int itemSourceId) : base(entityStriking, entityStruck)
		{
			this.SourceId = itemSourceId;
		}

		// Token: 0x0400773F RID: 30527
		public readonly int SourceId;
	}
}
