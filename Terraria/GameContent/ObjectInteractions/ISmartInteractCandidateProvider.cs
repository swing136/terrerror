using System;

namespace Terraria.GameContent.ObjectInteractions
{
	// Token: 0x02000623 RID: 1571
	public interface ISmartInteractCandidateProvider
	{
		// Token: 0x060034AC RID: 13484
		void ClearSelfAndPrepareForCheck();

		// Token: 0x060034AD RID: 13485
		bool ProvideCandidate(SmartInteractScanSettings settings, out ISmartInteractCandidate candidate);
	}
}
