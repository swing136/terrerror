using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AC6 RID: 2758
	public abstract class AEntitySource_OnHit : IEntitySource
	{
		// Token: 0x06004FF1 RID: 20465 RVA: 0x006D7384 File Offset: 0x006D5584
		public AEntitySource_OnHit(IEntitySourceTarget entityStriking, IEntitySourceTarget entityStruck)
		{
			this.EntityStriking = entityStriking;
			this.EntityStruck = entityStruck;
		}

		// Token: 0x0400773C RID: 30524
		public readonly IEntitySourceTarget EntityStriking;

		// Token: 0x0400773D RID: 30525
		public readonly IEntitySourceTarget EntityStruck;
	}
}
