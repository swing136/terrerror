using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200010B RID: 267
	public class WorldSeedOption_Skyblock : AWorldGenerationOption
	{
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06001840 RID: 6208 RVA: 0x004F1D99 File Offset: 0x004EFF99
		protected override string KeyName
		{
			get
			{
				return "Seed_Skyblock";
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06001841 RID: 6209 RVA: 0x004F1DA0 File Offset: 0x004EFFA0
		public override string ServerConfigName
		{
			get
			{
				return "skyblock";
			}
		}

		// Token: 0x06001842 RID: 6210 RVA: 0x004F1DA7 File Offset: 0x004EFFA7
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
