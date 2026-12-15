using System;

namespace Terraria.GameContent.ObjectInteractions
{
	// Token: 0x0200076D RID: 1901
	public interface ISmartInteractCandidateProvider
	{
		// Token: 0x06003F22 RID: 16162
		void ClearSelfAndPrepareForCheck();

		// Token: 0x06003F23 RID: 16163
		bool ProvideCandidate(SmartInteractScanSettings settings, out ISmartInteractCandidate candidate);
	}
}
