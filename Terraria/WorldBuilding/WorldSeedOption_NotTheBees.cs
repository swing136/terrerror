using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000169 RID: 361
	public class WorldSeedOption_NotTheBees : AWorldGenerationOption
	{
		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06001C96 RID: 7318 RVA: 0x0052661D File Offset: 0x0052481D
		protected override string KeyName
		{
			get
			{
				return "Seed_NotTheBees";
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06001C97 RID: 7319 RVA: 0x00526624 File Offset: 0x00524824
		public override string ServerConfigName
		{
			get
			{
				return "notthebees";
			}
		}

		// Token: 0x06001C98 RID: 7320 RVA: 0x0052662B File Offset: 0x0052482B
		public WorldSeedOption_NotTheBees()
		{
			base.SpecialSeedNames = new string[]
			{
				"notthebees"
			};
			base.SpecialSeedValues = new int[0];
		}
	}
}
