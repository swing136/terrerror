using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200016D RID: 365
	public class WorldSeedOption_Skyblock : AWorldGenerationOption
	{
		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06001CA2 RID: 7330 RVA: 0x005266F5 File Offset: 0x005248F5
		protected override string KeyName
		{
			get
			{
				return "Seed_Skyblock";
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06001CA3 RID: 7331 RVA: 0x005266FC File Offset: 0x005248FC
		public override string ServerConfigName
		{
			get
			{
				return "skyblock";
			}
		}

		// Token: 0x06001CA4 RID: 7332 RVA: 0x00526703 File Offset: 0x00524903
		public WorldSeedOption_Skyblock()
		{
			base.SpecialSeedNames = new string[]
			{
				"skyblock"
			};
			base.SpecialSeedValues = new int[0];
		}
	}
}
