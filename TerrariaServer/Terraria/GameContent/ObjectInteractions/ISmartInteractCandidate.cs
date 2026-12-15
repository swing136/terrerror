using System;

namespace Terraria.GameContent.ObjectInteractions
{
	// Token: 0x0200076B RID: 1899
	public interface ISmartInteractCandidate
	{
		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06003F1F RID: 16159
		float DistanceFromCursor { get; }

		// Token: 0x06003F20 RID: 16160
		void WinCandidacy();
	}
}
