using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000168 RID: 360
	public class WorldSeedOption_DontStarve : AWorldGenerationOption
	{
		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06001C93 RID: 7315 RVA: 0x005265CF File Offset: 0x005247CF
		protected override string KeyName
		{
			get
			{
				return "Seed_TheConstant";
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06001C94 RID: 7316 RVA: 0x005265D6 File Offset: 0x005247D6
		public override string ServerConfigName
		{
			get
			{
				return "theconstant";
			}
		}

		// Token: 0x06001C95 RID: 7317 RVA: 0x005265DD File Offset: 0x005247DD
		public WorldSeedOption_DontStarve()
		{
			base.SpecialSeedNames = new string[]
			{
				"constant",
				"theconstant",
				"eye4aneye",
				"eyeforaneye"
			};
			base.SpecialSeedValues = new int[0];
		}
	}
}
