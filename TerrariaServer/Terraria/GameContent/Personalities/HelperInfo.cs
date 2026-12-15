using System;
using System.Collections.Generic;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x02000766 RID: 1894
	public struct HelperInfo
	{
		// Token: 0x04006CB6 RID: 27830
		public Player player;

		// Token: 0x04006CB7 RID: 27831
		public NPC npc;

		// Token: 0x04006CB8 RID: 27832
		public List<NPC> NearbyNPCs;

		// Token: 0x04006CB9 RID: 27833
		public bool[] nearbyNPCsByType;
	}
}
