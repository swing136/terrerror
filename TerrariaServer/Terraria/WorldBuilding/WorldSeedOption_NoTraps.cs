using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000108 RID: 264
	public class WorldSeedOption_NoTraps : AWorldGenerationOption
	{
		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06001837 RID: 6199 RVA: 0x004F1CF7 File Offset: 0x004EFEF7
		protected override string KeyName
		{
			get
			{
				return "Seed_NoTraps";
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06001838 RID: 6200 RVA: 0x004F1CFE File Offset: 0x004EFEFE
		public override string ServerConfigName
		{
			get
			{
				return "notraps";
			}
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x004F1D05 File Offset: 0x004EFF05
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
