using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.ObjectInteractions
{
	// Token: 0x02000777 RID: 1911
	public class PotionOfReturnSmartInteractCandidateProvider : ISmartInteractCandidateProvider
	{
		// Token: 0x06003F42 RID: 16194 RVA: 0x0063470B File Offset: 0x0063290B
		public void ClearSelfAndPrepareForCheck()
		{
			Main.SmartInteractPotionOfReturn = false;
		}

		// Token: 0x06003F43 RID: 16195 RVA: 0x00634714 File Offset: 0x00632914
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

		// Token: 0x04006CDE RID: 27870
		private PotionOfReturnSmartInteractCandidateProvider.ReusableCandidate _candidate = new PotionOfReturnSmartInteractCandidateProvider.ReusableCandidate();

		// Token: 0x02000778 RID: 1912
		private class ReusableCandidate : ISmartInteractCandidate
		{
			// Token: 0x170004CF RID: 1231
			// (get) Token: 0x06003F45 RID: 16197 RVA: 0x006347BE File Offset: 0x006329BE
			// (set) Token: 0x06003F46 RID: 16198 RVA: 0x006347C6 File Offset: 0x006329C6
			public float DistanceFromCursor { get; private set; }

			// Token: 0x06003F47 RID: 16199 RVA: 0x006347CF File Offset: 0x006329CF
			public void WinCandidacy()
			{
				Main.SmartInteractPotionOfReturn = true;
				Main.SmartInteractShowingGenuine = true;
			}

			// Token: 0x06003F48 RID: 16200 RVA: 0x006347DD File Offset: 0x006329DD
			public void Reuse(float distanceFromCursor)
			{
				this.DistanceFromCursor = distanceFromCursor;
			}
		}
	}
}
