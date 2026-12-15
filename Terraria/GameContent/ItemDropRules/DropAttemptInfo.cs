using System;
using Terraria.Utilities;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x0200064F RID: 1615
	public struct DropAttemptInfo
	{
		// Token: 0x0400653A RID: 25914
		public NPC npc;

		// Token: 0x0400653B RID: 25915
		public Player player;

		// Token: 0x0400653C RID: 25916
		public UnifiedRandom rng;

		// Token: 0x0400653D RID: 25917
		public bool IsInSimulation;

		// Token: 0x0400653E RID: 25918
		public bool IsExpertMode;

		// Token: 0x0400653F RID: 25919
		public bool IsMasterMode;
	}
}
