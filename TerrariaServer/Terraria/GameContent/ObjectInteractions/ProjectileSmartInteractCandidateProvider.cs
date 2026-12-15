using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.ObjectInteractions
{
	// Token: 0x02000775 RID: 1909
	public class ProjectileSmartInteractCandidateProvider : ISmartInteractCandidateProvider
	{
		// Token: 0x06003F3A RID: 16186 RVA: 0x006345D7 File Offset: 0x006327D7
		public void ClearSelfAndPrepareForCheck()
		{
			Main.SmartInteractProj = -1;
		}

		// Token: 0x06003F3B RID: 16187 RVA: 0x006345E0 File Offset: 0x006327E0
		public bool ProvideCandidate(SmartInteractScanSettings settings, out ISmartInteractCandidate candidate)
		{
			candidate = null;
			if (!settings.FullInteraction)
			{
				return false;
			}
			List<int> listOfProjectilesToInteractWithHack = settings.player.GetListOfProjectilesToInteractWithHack();
			bool flag = false;
			Vector2 mousevec = settings.mousevec;
			mousevec.ToPoint();
			int num = -1;
			float projectileDistanceFromCursor = -1f;
			for (int i = 0; i < listOfProjectilesToInteractWithHack.Count; i++)
			{
				int num2 = listOfProjectilesToInteractWithHack[i];
				Projectile projectile = Main.projectile[num2];
				if (projectile.active)
				{
					float num3 = projectile.Hitbox.Distance(mousevec);
					if (num == -1 || Main.projectile[num].Hitbox.Distance(mousevec) > num3)
					{
						num = num2;
						projectileDistanceFromCursor = num3;
					}
					if (num3 == 0f)
					{
						flag = true;
						num = num2;
						projectileDistanceFromCursor = num3;
						break;
					}
				}
			}
			if (settings.DemandOnlyZeroDistanceTargets && !flag)
			{
				return false;
			}
			if (num != -1)
			{
				this._candidate.Reuse(num, projectileDistanceFromCursor);
				candidate = this._candidate;
				return true;
			}
			return false;
		}

		// Token: 0x04006CDB RID: 27867
		private ProjectileSmartInteractCandidateProvider.ReusableCandidate _candidate = new ProjectileSmartInteractCandidateProvider.ReusableCandidate();

		// Token: 0x02000776 RID: 1910
		private class ReusableCandidate : ISmartInteractCandidate
		{
			// Token: 0x170004CE RID: 1230
			// (get) Token: 0x06003F3D RID: 16189 RVA: 0x006346D7 File Offset: 0x006328D7
			// (set) Token: 0x06003F3E RID: 16190 RVA: 0x006346DF File Offset: 0x006328DF
			public float DistanceFromCursor { get; private set; }

			// Token: 0x06003F3F RID: 16191 RVA: 0x006346E8 File Offset: 0x006328E8
			public void WinCandidacy()
			{
				Main.SmartInteractProj = this._projectileIndexToTarget;
				Main.SmartInteractShowingGenuine = true;
			}

			// Token: 0x06003F40 RID: 16192 RVA: 0x006346FB File Offset: 0x006328FB
			public void Reuse(int projectileIndex, float projectileDistanceFromCursor)
			{
				this._projectileIndexToTarget = projectileIndex;
				this.DistanceFromCursor = projectileDistanceFromCursor;
			}

			// Token: 0x04006CDD RID: 27869
			private int _projectileIndexToTarget;
		}
	}
}
