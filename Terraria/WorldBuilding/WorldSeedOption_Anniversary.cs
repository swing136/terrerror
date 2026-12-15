using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000167 RID: 359
	public class WorldSeedOption_Anniversary : AWorldGenerationOption
	{
		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06001C90 RID: 7312 RVA: 0x00526589 File Offset: 0x00524789
		protected override string KeyName
		{
			get
			{
				return "Seed_Celebration";
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06001C91 RID: 7313 RVA: 0x00526590 File Offset: 0x00524790
		public override string ServerConfigName
		{
			get
			{
				return "celebration";
			}
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x00526597 File Offset: 0x00524797
		public WorldSeedOption_Anniversary()
		{
			base.SpecialSeedNames = new string[]
			{
				"celebrationmk10"
			};
			base.SpecialSeedValues = new int[]
			{
				5162021,
				5162011
			};
		}
	}
}
