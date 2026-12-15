using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200016C RID: 364
	public class WorldSeedOption_Remix : AWorldGenerationOption
	{
		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06001C9F RID: 7327 RVA: 0x005266BF File Offset: 0x005248BF
		protected override string KeyName
		{
			get
			{
				return "Seed_Remix";
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06001CA0 RID: 7328 RVA: 0x005266C6 File Offset: 0x005248C6
		public override string ServerConfigName
		{
			get
			{
				return "remix";
			}
		}

		// Token: 0x06001CA1 RID: 7329 RVA: 0x005266CD File Offset: 0x005248CD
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
