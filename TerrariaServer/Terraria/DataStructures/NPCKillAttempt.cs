using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A96 RID: 2710
	public struct NPCKillAttempt
	{
		// Token: 0x06004F72 RID: 20338 RVA: 0x006D4603 File Offset: 0x006D2803
		public NPCKillAttempt(NPC target)
		{
			this.npc = target;
			this.netId = target.netID;
			this.active = target.active;
		}

		// Token: 0x06004F73 RID: 20339 RVA: 0x006D4624 File Offset: 0x006D2824
		public bool DidNPCDie()
		{
			return !this.npc.active;
		}

		// Token: 0x06004F74 RID: 20340 RVA: 0x006D4634 File Offset: 0x006D2834
		public bool DidNPCDieOrTransform()
		{
			return this.DidNPCDie() || this.npc.netID != this.netId;
		}

		// Token: 0x040076B3 RID: 30387
		public readonly NPC npc;

		// Token: 0x040076B4 RID: 30388
		public readonly int netId;

		// Token: 0x040076B5 RID: 30389
		public readonly bool active;
	}
}
