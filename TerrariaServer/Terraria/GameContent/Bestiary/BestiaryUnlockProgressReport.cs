using System;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x0200098E RID: 2446
	public struct BestiaryUnlockProgressReport
	{
		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06004AE8 RID: 19176 RVA: 0x006B178C File Offset: 0x006AF98C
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

		// Token: 0x04007344 RID: 29508
		public int EntriesTotal;

		// Token: 0x04007345 RID: 29509
		public float CompletionAmountTotal;
	}
}
