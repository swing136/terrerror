using System;
using Terraria.GameContent.Items;

namespace Terraria.DataStructures
{
	// Token: 0x02000ABF RID: 2751
	public class EntitySource_OnHit_TagProc : AEntitySource_OnHit
	{
		// Token: 0x06004FB3 RID: 20403 RVA: 0x006D4EA5 File Offset: 0x006D30A5
		public EntitySource_OnHit_TagProc(IEntitySourceTarget entityStriking, IEntitySourceTarget entityStruck, UniqueTagEffect tagEffect) : base(entityStriking, entityStruck)
		{
			this.TagEffect = tagEffect;
		}

		// Token: 0x0400771A RID: 30490
		public readonly UniqueTagEffect TagEffect;
	}
}
