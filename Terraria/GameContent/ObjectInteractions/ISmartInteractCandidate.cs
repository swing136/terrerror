using System;

namespace Terraria.GameContent.ObjectInteractions
{
	// Token: 0x02000621 RID: 1569
	public interface ISmartInteractCandidate
	{
		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x060034A9 RID: 13481
		float DistanceFromCursor { get; }

		// Token: 0x060034AA RID: 13482
		void WinCandidacy();
	}
}
