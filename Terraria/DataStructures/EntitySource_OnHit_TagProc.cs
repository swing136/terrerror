using System;
using Terraria.GameContent.Items;

namespace Terraria.DataStructures
{
	// Token: 0x02000ACA RID: 2762
	public class EntitySource_OnHit_TagProc : AEntitySource_OnHit
	{
		// Token: 0x06004FF5 RID: 20469 RVA: 0x006D73CD File Offset: 0x006D55CD
		public EntitySource_OnHit_TagProc(IEntitySourceTarget entityStriking, IEntitySourceTarget entityStruck, UniqueTagEffect tagEffect) : base(entityStriking, entityStruck)
		{
			this.TagEffect = tagEffect;
		}

		// Token: 0x04007741 RID: 30529
		public readonly UniqueTagEffect TagEffect;
	}
}
