using System;
using Terraria.Utilities;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007B2 RID: 1970
	public struct DropAttemptInfo
	{
		// Token: 0x04006D82 RID: 28034
		public NPC npc;

		// Token: 0x04006D83 RID: 28035
		public Player player;

		// Token: 0x04006D84 RID: 28036
		public UnifiedRandom rng;

		// Token: 0x04006D85 RID: 28037
		public bool IsInSimulation;

		// Token: 0x04006D86 RID: 28038
		public bool IsExpertMode;

		// Token: 0x04006D87 RID: 28039
		public bool IsMasterMode;
	}
}
