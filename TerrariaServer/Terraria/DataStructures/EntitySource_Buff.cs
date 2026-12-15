using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AA3 RID: 2723
	public class EntitySource_Buff : IEntitySource
	{
		// Token: 0x06004F97 RID: 20375 RVA: 0x006D4D3B File Offset: 0x006D2F3B
		public EntitySource_Buff(IEntitySourceTarget entity, int buffId, int buffIndex)
		{
			this.Entity = entity;
			this.BuffId = buffId;
			this.BuffIndex = buffIndex;
		}

		// Token: 0x04007700 RID: 30464
		public readonly IEntitySourceTarget Entity;

		// Token: 0x04007701 RID: 30465
		public readonly int BuffId;

		// Token: 0x04007702 RID: 30466
		public readonly int BuffIndex;
	}
}
