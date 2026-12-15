using System;

namespace Terraria.GameContent.FishDropRules
{
	// Token: 0x02000847 RID: 2119
	public abstract class FishRarityCondition
	{
		// Token: 0x06004337 RID: 17207
		public abstract bool Matches(FishingContext context);

		// Token: 0x04006E75 RID: 28277
		public float FrequencyOfAppearanceForVisuals;

		// Token: 0x04006E76 RID: 28278
		public bool HackedIsAny;
	}
}
