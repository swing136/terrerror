using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.ObjectInteractions
{
	// Token: 0x0200062D RID: 1581
	public class PotionOfReturnSmartInteractCandidateProvider : ISmartInteractCandidateProvider
	{
		// Token: 0x060034CC RID: 13516 RVA: 0x005E0283 File Offset: 0x005DE483
		public void ClearSelfAndPrepareForCheck()
		{
			Main.SmartInteractPotionOfReturn = false;
		}

		// Token: 0x060034CD RID: 13517 RVA: 0x005E028C File Offset: 0x005DE48C
		public bool ProvideCandidate(SmartInteractScanSettings settings, out ISmartInteractCandidate candidate)
		{
			candidate = null;
			Rectangle r;
			if (!PotionOfReturnHelper.TryGetGateHitbox(settings.player, out r))
			{
				return false;
			}
			Vector2 vector = r.ClosestPointInRect(settings.mousevec);
			float distanceFromCursor = vector.Distance(settings.mousevec);
			Point point = vector.ToTileCoordinates();
			if (point.X < settings.LX || point.X > settings.HX || point.Y < settings.LY || point.Y > settings.HY)
			{
				return false;
			}
			this._candidate.Reuse(distanceFromCursor);
			candidate = this._candidate;
			return true;
		}

		// Token: 0x040064F8 RID: 25848
		private PotionOfReturnSmartInteractCandidateProvider.ReusableCandidate _candidate = new PotionOfReturnSmartInteractCandidateProvider.ReusableCandidate();

		// Token: 0x0200062E RID: 1582
		private class ReusableCandidate : ISmartInteractCandidate
		{
			// Token: 0x1700044B RID: 1099
			// (get) Token: 0x060034CF RID: 13519 RVA: 0x005E0336 File Offset: 0x005DE536
			// (set) Token: 0x060034D0 RID: 13520 RVA: 0x005E033E File Offset: 0x005DE53E
			public float DistanceFromCursor { get; private set; }

			// Token: 0x060034D1 RID: 13521 RVA: 0x005E0347 File Offset: 0x005DE547
			public void WinCandidacy()
			{
				Main.SmartInteractPotionOfReturn = true;
				Main.SmartInteractShowingGenuine = true;
			}

			// Token: 0x060034D2 RID: 13522 RVA: 0x005E0355 File Offset: 0x005DE555
			public void Reuse(float distanceFromCursor)
			{
				this.DistanceFromCursor = distanceFromCursor;
			}
		}
	}
}
