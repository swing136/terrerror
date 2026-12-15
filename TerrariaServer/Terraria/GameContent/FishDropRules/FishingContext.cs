using System;
using Terraria.DataStructures;
using Terraria.Utilities;

namespace Terraria.GameContent.FishDropRules
{
	// Token: 0x02000844 RID: 2116
	public class FishingContext
	{
		// Token: 0x04006E68 RID: 28264
		public UnifiedRandom Random = new UnifiedRandom();

		// Token: 0x04006E69 RID: 28265
		public FishingAttempt Fisher;

		// Token: 0x04006E6A RID: 28266
		public Player Player;

		// Token: 0x04006E6B RID: 28267
		public bool RolledCorruption;

		// Token: 0x04006E6C RID: 28268
		public bool RolledCrimson;

		// Token: 0x04006E6D RID: 28269
		public bool RolledJungle;

		// Token: 0x04006E6E RID: 28270
		public bool RolledSnow;

		// Token: 0x04006E6F RID: 28271
		public bool RolledDesert;

		// Token: 0x04006E70 RID: 28272
		public bool RolledInfectedDesert;

		// Token: 0x04006E71 RID: 28273
		public bool RolledRemixOcean;
	}
}
