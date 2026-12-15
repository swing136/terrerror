using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000107 RID: 263
	public class WorldSeedOption_NotTheBees : AWorldGenerationOption
	{
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06001834 RID: 6196 RVA: 0x004F1CC1 File Offset: 0x004EFEC1
		protected override string KeyName
		{
			get
			{
				return "Seed_NotTheBees";
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06001835 RID: 6197 RVA: 0x004F1CC8 File Offset: 0x004EFEC8
		public override string ServerConfigName
		{
			get
			{
				return "notthebees";
			}
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x004F1CCF File Offset: 0x004EFECF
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
