using System;
using System.Collections.Generic;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x020008C1 RID: 2241
	public struct HelperInfo
	{
		// Token: 0x04006FCA RID: 28618
		public Player player;

		// Token: 0x04006FCB RID: 28619
		public NPC npc;

		// Token: 0x04006FCC RID: 28620
		public List<NPC> NearbyNPCs;

		// Token: 0x04006FCD RID: 28621
		public bool[] nearbyNPCsByType;
	}
}
