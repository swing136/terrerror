using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200016A RID: 362
	public class WorldSeedOption_NoTraps : AWorldGenerationOption
	{
		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06001C99 RID: 7321 RVA: 0x00526653 File Offset: 0x00524853
		protected override string KeyName
		{
			get
			{
				return "Seed_NoTraps";
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06001C9A RID: 7322 RVA: 0x0052665A File Offset: 0x0052485A
		public override string ServerConfigName
		{
			get
			{
				return "notraps";
			}
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x00526661 File Offset: 0x00524861
		public WorldSeedOption_NoTraps()
		{
			base.SpecialSeedNames = new string[]
			{
				"notraps"
			};
			base.SpecialSeedValues = new int[0];
		}
	}
}
