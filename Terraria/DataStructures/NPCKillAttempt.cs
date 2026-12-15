using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A9A RID: 2714
	public struct NPCKillAttempt
	{
		// Token: 0x06004F93 RID: 20371 RVA: 0x006D67DB File Offset: 0x006D49DB
		public NPCKillAttempt(NPC target)
		{
			this.npc = target;
			this.netId = target.netID;
			this.active = target.active;
		}

		// Token: 0x06004F94 RID: 20372 RVA: 0x006D67FC File Offset: 0x006D49FC
		public bool DidNPCDie()
		{
			return !this.npc.active;
		}

		// Token: 0x06004F95 RID: 20373 RVA: 0x006D680C File Offset: 0x006D4A0C
		public bool DidNPCDieOrTransform()
		{
			return this.DidNPCDie() || this.npc.netID != this.netId;
		}

		// Token: 0x040076CB RID: 30411
		public readonly NPC npc;

		// Token: 0x040076CC RID: 30412
		public readonly int netId;

		// Token: 0x040076CD RID: 30413
		public readonly bool active;
	}
}
