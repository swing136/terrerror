using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000105 RID: 261
	public class WorldSeedOption_Anniversary : AWorldGenerationOption
	{
		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600182E RID: 6190 RVA: 0x004F1C2D File Offset: 0x004EFE2D
		protected override string KeyName
		{
			get
			{
				return "Seed_Celebration";
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600182F RID: 6191 RVA: 0x004F1C34 File Offset: 0x004EFE34
		public override string ServerConfigName
		{
			get
			{
				return "celebration";
			}
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x004F1C3B File Offset: 0x004EFE3B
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
