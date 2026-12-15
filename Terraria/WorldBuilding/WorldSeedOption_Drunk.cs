using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000171 RID: 369
	public class WorldSeedOption_Drunk : AWorldGenerationOption
	{
		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06001CB2 RID: 7346 RVA: 0x00526A1B File Offset: 0x00524C1B
		protected override string KeyName
		{
			get
			{
				return "Seed_Drunk";
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06001CB3 RID: 7347 RVA: 0x00526A22 File Offset: 0x00524C22
		public override string ServerConfigName
		{
			get
			{
				return "drunk";
			}
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x00526A29 File Offset: 0x00524C29
		public WorldSeedOption_Drunk()
		{
			base.SpecialSeedNames = new string[0];
			base.SpecialSeedValues = new int[]
			{
				5162020
			};
		}
	}
}
