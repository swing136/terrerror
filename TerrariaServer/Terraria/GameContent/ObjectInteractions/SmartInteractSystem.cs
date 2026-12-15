using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ObjectInteractions
{
	// Token: 0x0200076F RID: 1903
	public class SmartInteractSystem
	{
		// Token: 0x06003F24 RID: 16164 RVA: 0x00633390 File Offset: 0x00631590
		public SmartInteractSystem()
		{
			this._candidateProvidersByOrderOfPriority.Add(new PotionOfReturnSmartInteractCandidateProvider());
			this._candidateProvidersByOrderOfPriority.Add(new ProjectileSmartInteractCandidateProvider());
			this._candidateProvidersByOrderOfPriority.Add(new NPCSmartInteractCandidateProvider());
			this._candidateProvidersByOrderOfPriority.Add(new TileSmartInteractCandidateProvider());
			this._blockProviders.Add(new BlockBecauseYouAreOverAnImportantTile());
		}

		// Token: 0x06003F25 RID: 16165 RVA: 0x00633414 File Offset: 0x00631614
		public void Clear()
		{
			this._candidates.Clear();
			foreach (ISmartInteractCandidateProvider smartInteractCandidateProvider in this._candidateProvidersByOrderOfPriority)
			{
				smartInteractCandidateProvider.ClearSelfAndPrepareForCheck();
			}
		}

		// Token: 0x06003F26 RID: 16166 RVA: 0x00633470 File Offset: 0x00631670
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

		// Token: 0x04006CCB RID: 27851
		private List<ISmartInteractCandidateProvider> _candidateProvidersByOrderOfPriority = new List<ISmartInteractCandidateProvider>();

		// Token: 0x04006CCC RID: 27852
		private List<ISmartInteractBlockReasonProvider> _blockProviders = new List<ISmartInteractBlockReasonProvider>();

		// Token: 0x04006CCD RID: 27853
		private List<ISmartInteractCandidate> _candidates = new List<ISmartInteractCandidate>();
	}
}
