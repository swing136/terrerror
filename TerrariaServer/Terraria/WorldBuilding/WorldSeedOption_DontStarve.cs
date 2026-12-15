using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000106 RID: 262
	public class WorldSeedOption_DontStarve : AWorldGenerationOption
	{
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06001831 RID: 6193 RVA: 0x004F1C73 File Offset: 0x004EFE73
		protected override string KeyName
		{
			get
			{
				return "Seed_TheConstant";
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06001832 RID: 6194 RVA: 0x004F1C7A File Offset: 0x004EFE7A
		public override string ServerConfigName
		{
			get
			{
				return "theconstant";
			}
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x004F1C81 File Offset: 0x004EFE81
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
