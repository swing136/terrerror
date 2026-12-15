using System;
using Terraria.ID;

namespace Terraria.DataStructures
{
	// Token: 0x02000A98 RID: 2712
	public class NPCDebuffImmunityData
	{
		// Token: 0x06004F84 RID: 20356 RVA: 0x006D650C File Offset: 0x006D470C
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

		// Token: 0x040076C5 RID: 30405
		public bool ImmuneToWhips;

		// Token: 0x040076C6 RID: 30406
		public bool ImmuneToAllBuffsThatAreNotWhips;

		// Token: 0x040076C7 RID: 30407
		public int[] SpecificallyImmuneTo;
	}
}
