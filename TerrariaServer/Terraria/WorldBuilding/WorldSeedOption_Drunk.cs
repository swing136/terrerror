using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200010F RID: 271
	public class WorldSeedOption_Drunk : AWorldGenerationOption
	{
		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06001850 RID: 6224 RVA: 0x004F20BF File Offset: 0x004F02BF
		protected override string KeyName
		{
			get
			{
				return "Seed_Drunk";
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06001851 RID: 6225 RVA: 0x004F20C6 File Offset: 0x004F02C6
		public override string ServerConfigName
		{
			get
			{
				return "drunk";
			}
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x004F20CD File Offset: 0x004F02CD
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
