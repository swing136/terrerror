using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AAE RID: 2734
	public class EntitySource_Buff : IEntitySource
	{
		// Token: 0x06004FD9 RID: 20441 RVA: 0x006D7263 File Offset: 0x006D5463
		public EntitySource_Buff(IEntitySourceTarget entity, int buffId, int buffIndex)
		{
			this.Entity = entity;
			this.BuffId = buffId;
			this.BuffIndex = buffIndex;
		}

		// Token: 0x04007727 RID: 30503
		public readonly IEntitySourceTarget Entity;

		// Token: 0x04007728 RID: 30504
		public readonly int BuffId;

		// Token: 0x04007729 RID: 30505
		public readonly int BuffIndex;
	}
}
