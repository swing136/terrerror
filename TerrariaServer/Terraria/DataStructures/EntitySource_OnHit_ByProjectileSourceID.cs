using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000ABC RID: 2748
	public class EntitySource_OnHit_ByProjectileSourceID : AEntitySource_OnHit
	{
		// Token: 0x06004FB0 RID: 20400 RVA: 0x006D4E72 File Offset: 0x006D3072
		public EntitySource_OnHit_ByProjectileSourceID(IEntitySourceTarget entityStriking, IEntitySourceTarget entityStruck, int projectileSourceId) : base(entityStriking, entityStruck)
		{
			this.SourceId = projectileSourceId;
		}

		// Token: 0x04007717 RID: 30487
		public readonly int SourceId;
	}
}
