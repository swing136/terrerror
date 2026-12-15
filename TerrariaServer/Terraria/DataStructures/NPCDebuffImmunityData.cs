using System;
using Terraria.ID;

namespace Terraria.DataStructures
{
	// Token: 0x02000A94 RID: 2708
	public class NPCDebuffImmunityData
	{
		// Token: 0x06004F63 RID: 20323 RVA: 0x006D4334 File Offset: 0x006D2534
		public void ApplyToNPC(NPC npc)
		{
			if (this.ImmuneToWhips || this.ImmuneToAllBuffsThatAreNotWhips)
			{
				for (int i = 1; i < BuffID.Count; i++)
				{
					bool flag = BuffID.Sets.IsAnNPCWhipDebuff[i];
					bool flag2 = false;
					flag2 |= (flag && this.ImmuneToWhips);
					flag2 |= (!flag && this.ImmuneToAllBuffsThatAreNotWhips);
					npc.buffImmune[i] = flag2;
				}
			}
			if (this.SpecificallyImmuneTo != null)
			{
				for (int j = 0; j < this.SpecificallyImmuneTo.Length; j++)
				{
					int num = this.SpecificallyImmuneTo[j];
					npc.buffImmune[num] = true;
				}
			}
		}

		// Token: 0x040076AD RID: 30381
		public bool ImmuneToWhips;

		// Token: 0x040076AE RID: 30382
		public bool ImmuneToAllBuffsThatAreNotWhips;

		// Token: 0x040076AF RID: 30383
		public int[] SpecificallyImmuneTo;
	}
}
