using System;

namespace Terraria.GameContent.Animations
{
	// Token: 0x02000A09 RID: 2569
	public interface IAnimationSegment
	{
		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06004CC6 RID: 19654
		float DedicatedTimeNeeded { get; }

		// Token: 0x06004CC7 RID: 19655
		void Draw(ref GameAnimationSegment info);
	}
}
