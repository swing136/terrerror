using System;

namespace Terraria.GameContent.FishDropRules
{
	// Token: 0x02000956 RID: 2390
	public abstract class FishRarityCondition
	{
		// Token: 0x06004979 RID: 18809
		public abstract bool Matches(FishingContext context);

		// Token: 0x040072AA RID: 29354
		public float FrequencyOfAppearanceForVisuals;

		// Token: 0x040072AB RID: 29355
		public bool HackedIsAny;
	}
}
