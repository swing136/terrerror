using System;

namespace Terraria.GameContent.FishDropRules
{
	// Token: 0x02000846 RID: 2118
	public abstract class AFishingCondition
	{
		// Token: 0x06004335 RID: 17205
		public abstract bool Matches(FishingContext context);

		// Token: 0x04006E74 RID: 28276
		public bool CanBeSkippedForDisplay;
	}
}
