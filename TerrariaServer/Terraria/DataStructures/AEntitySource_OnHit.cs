using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000ABB RID: 2747
	public abstract class AEntitySource_OnHit : IEntitySource
	{
		// Token: 0x06004FAF RID: 20399 RVA: 0x006D4E5C File Offset: 0x006D305C
		public AEntitySource_OnHit(IEntitySourceTarget entityStriking, IEntitySourceTarget entityStruck)
		{
			this.EntityStriking = entityStriking;
			this.EntityStruck = entityStruck;
		}

		// Token: 0x04007715 RID: 30485
		public readonly IEntitySourceTarget EntityStriking;

		// Token: 0x04007716 RID: 30486
		public readonly IEntitySourceTarget EntityStruck;
	}
}
