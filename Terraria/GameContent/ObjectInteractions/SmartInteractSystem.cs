using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ObjectInteractions
{
	// Token: 0x02000625 RID: 1573
	public class SmartInteractSystem
	{
		// Token: 0x060034AE RID: 13486 RVA: 0x005DEF08 File Offset: 0x005DD108
		public SmartInteractSystem()
		{
			this._candidateProvidersByOrderOfPriority.Add(new PotionOfReturnSmartInteractCandidateProvider());
			this._candidateProvidersByOrderOfPriority.Add(new ProjectileSmartInteractCandidateProvider());
			this._candidateProvidersByOrderOfPriority.Add(new NPCSmartInteractCandidateProvider());
			this._candidateProvidersByOrderOfPriority.Add(new TileSmartInteractCandidateProvider());
			this._blockProviders.Add(new BlockBecauseYouAreOverAnImportantTile());
		}

		// Token: 0x060034AF RID: 13487 RVA: 0x005DEF8C File Offset: 0x005DD18C
		public void Clear()
		{
			this._candidates.Clear();
			foreach (ISmartInteractCandidateProvider smartInteractCandidateProvider in this._candidateProvidersByOrderOfPriority)
			{
				smartInteractCandidateProvider.ClearSelfAndPrepareForCheck();
			}
		}

		// Token: 0x060034B0 RID: 13488 RVA: 0x005DEFE8 File Offset: 0x005DD1E8
		public void RunQuery(SmartInteractScanSettings settings)
		{
			this.Clear();
			using (List<ISmartInteractBlockReasonProvider>.Enumerator enumerator = this._blockProviders.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.ShouldBlockSmartInteract(settings))
					{
						return;
					}
				}
			}
			using (List<ISmartInteractCandidateProvider>.Enumerator enumerator2 = this._candidateProvidersByOrderOfPriority.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					ISmartInteractCandidate smartInteractCandidate;
					if (enumerator2.Current.ProvideCandidate(settings, out smartInteractCandidate))
					{
						this._candidates.Add(smartInteractCandidate);
						if (smartInteractCandidate.DistanceFromCursor == 0f)
						{
							break;
						}
					}
				}
			}
			ISmartInteractCandidate smartInteractCandidate2 = null;
			foreach (ISmartInteractCandidate smartInteractCandidate3 in this._candidates)
			{
				if (smartInteractCandidate2 == null || smartInteractCandidate2.DistanceFromCursor > smartInteractCandidate3.DistanceFromCursor)
				{
					smartInteractCandidate2 = smartInteractCandidate3;
				}
			}
			if (smartInteractCandidate2 == null)
			{
				return;
			}
			smartInteractCandidate2.WinCandidacy();
		}

		// Token: 0x040064E5 RID: 25829
		private List<ISmartInteractCandidateProvider> _candidateProvidersByOrderOfPriority = new List<ISmartInteractCandidateProvider>();

		// Token: 0x040064E6 RID: 25830
		private List<ISmartInteractBlockReasonProvider> _blockProviders = new List<ISmartInteractBlockReasonProvider>();

		// Token: 0x040064E7 RID: 25831
		private List<ISmartInteractCandidate> _candidates = new List<ISmartInteractCandidate>();
	}
}
