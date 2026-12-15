using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200010A RID: 266
	public class WorldSeedOption_Remix : AWorldGenerationOption
	{
		// Token: 0x170001FD RID: 509
		// (get) Token: 0x0600183D RID: 6205 RVA: 0x004F1D63 File Offset: 0x004EFF63
		protected override string KeyName
		{
			get
			{
				return "Seed_Remix";
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x0600183E RID: 6206 RVA: 0x004F1D6A File Offset: 0x004EFF6A
		public override string ServerConfigName
		{
			get
			{
				return "remix";
			}
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x004F1D71 File Offset: 0x004EFF71
		public WorldSeedOption_Remix()
		{
			base.SpecialSeedNames = new string[]
			{
				"dontdigup"
			};
			base.SpecialSeedValues = new int[0];
		}
	}
}
