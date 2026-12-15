using System;
using Terraria.DataStructures;
using Terraria.Utilities;

namespace Terraria.GameContent.FishDropRules
{
	// Token: 0x02000953 RID: 2387
	public class FishingContext
	{
		// Token: 0x0400729D RID: 29341
		public UnifiedRandom Random = new UnifiedRandom();

		// Token: 0x0400729E RID: 29342
		public FishingAttempt Fisher;

		// Token: 0x0400729F RID: 29343
		public Player Player;

		// Token: 0x040072A0 RID: 29344
		public bool RolledCorruption;

		// Token: 0x040072A1 RID: 29345
		public bool RolledCrimson;

		// Token: 0x040072A2 RID: 29346
		public bool RolledJungle;

		// Token: 0x040072A3 RID: 29347
		public bool RolledSnow;

		// Token: 0x040072A4 RID: 29348
		public bool RolledDesert;

		// Token: 0x040072A5 RID: 29349
		public bool RolledInfectedDesert;

		// Token: 0x040072A6 RID: 29350
		public bool RolledRemixOcean;
	}
}
