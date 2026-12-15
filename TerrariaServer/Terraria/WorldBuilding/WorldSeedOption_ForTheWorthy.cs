using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000109 RID: 265
	public class WorldSeedOption_ForTheWorthy : AWorldGenerationOption
	{
		// Token: 0x170001FB RID: 507
		// (get) Token: 0x0600183A RID: 6202 RVA: 0x004F1D2D File Offset: 0x004EFF2D
		protected override string KeyName
		{
			get
			{
				return "Seed_ForTheWorthy";
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x0600183B RID: 6203 RVA: 0x004F1D34 File Offset: 0x004EFF34
		public override string ServerConfigName
		{
			get
			{
				return "fortheworthy";
			}
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x004F1D3B File Offset: 0x004EFF3B
		public WorldSeedOption_ForTheWorthy()
		{
			base.SpecialSeedNames = new string[]
			{
				"fortheworthy"
			};
			base.SpecialSeedValues = new int[0];
		}
	}
}
