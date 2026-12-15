using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AC7 RID: 2759
	public class EntitySource_OnHit_ByProjectileSourceID : AEntitySource_OnHit
	{
		// Token: 0x06004FF2 RID: 20466 RVA: 0x006D739A File Offset: 0x006D559A
		public EntitySource_OnHit_ByProjectileSourceID(IEntitySourceTarget entityStriking, IEntitySourceTarget entityStruck, int projectileSourceId) : base(entityStriking, entityStruck)
		{
			this.SourceId = projectileSourceId;
		}

		// Token: 0x0400773E RID: 30526
		public readonly int SourceId;
	}
}
