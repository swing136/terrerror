using System;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x0200070D RID: 1805
	public struct BestiaryUnlockProgressReport
	{
		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x0600396E RID: 14702 RVA: 0x005F16FC File Offset: 0x005EF8FC
		public float CompletionPercent
		{
			get
			{
				if (this.EntriesTotal == 0)
				{
					return 1f;
				}
				return this.CompletionAmountTotal / (float)this.EntriesTotal;
			}
		}

		// Token: 0x04006642 RID: 26178
		public int EntriesTotal;

		// Token: 0x04006643 RID: 26179
		public float CompletionAmountTotal;
	}
}
