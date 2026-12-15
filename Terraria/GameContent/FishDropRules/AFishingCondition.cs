using System;

namespace Terraria.GameContent.FishDropRules
{
	// Token: 0x02000955 RID: 2389
	public abstract class AFishingCondition
	{
		// Token: 0x06004977 RID: 18807
		public abstract bool Matches(FishingContext context);

		// Token: 0x040072A9 RID: 29353
		public bool CanBeSkippedForDisplay;
	}
}
