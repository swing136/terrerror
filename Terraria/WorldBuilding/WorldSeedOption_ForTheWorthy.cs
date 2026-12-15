using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200016B RID: 363
	public class WorldSeedOption_ForTheWorthy : AWorldGenerationOption
	{
		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06001C9C RID: 7324 RVA: 0x00526689 File Offset: 0x00524889
		protected override string KeyName
		{
			get
			{
				return "Seed_ForTheWorthy";
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06001C9D RID: 7325 RVA: 0x00526690 File Offset: 0x00524890
		public override string ServerConfigName
		{
			get
			{
				return "fortheworthy";
			}
		}

		// Token: 0x06001C9E RID: 7326 RVA: 0x00526697 File Offset: 0x00524897
		public WorldSeedOption_ForTheWorthy()
		{
			base.SpecialSeedNames = new string[]
			{
				"fortheworthy"
			};
			base.SpecialSeedValues = new int[0];
		}
	}
}
