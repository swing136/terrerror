using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria.GameContent.ObjectInteractions
{
	// Token: 0x02000629 RID: 1577
	public class NPCSmartInteractCandidateProvider : ISmartInteractCandidateProvider
	{
		// Token: 0x060034BC RID: 13500 RVA: 0x005DFFF5 File Offset: 0x005DE1F5
		public void ClearSelfAndPrepareForCheck()
		{
			Main.SmartInteractNPC = -1;
		}

		// Token: 0x060034BD RID: 13501 RVA: 0x005E0000 File Offset: 0x005DE200
		public bool ProvideCandidate(SmartInteractScanSettings settings, out ISmartInteractCandidate candidate)
		{
			candidate = null;
			if (!settings.FullInteraction)
			{
				return false;
			}
			Rectangle worldRegion = TileReachCheckSettings.Simple.GetWorldRegion(settings.player, 0);
			Vector2 mousevec = settings.mousevec;
			mousevec.ToPoint();
			bool flag = false;
			int num = -1;
			float npcDistanceFromCursor = -1f;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc.active && npc.townNPC && npc.Hitbox.Intersects(worldRegion) && !flag)
				{
					float num2 = npc.Hitbox.Distance(mousevec);
					if (num == -1 || Main.npc[num].Hitbox.Distance(mousevec) > num2)
					{
						num = i;
						npcDistanceFromCursor = num2;
					}
					if (num2 == 0f)
					{
						flag = true;
						num = i;
						npcDistanceFromCursor = num2;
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
				this._candidate.Reuse(num, npcDistanceFromCursor);
				candidate = this._candidate;
				return true;
			}
			return false;
		}

		// Token: 0x040064F2 RID: 25842
		private NPCSmartInteractCandidateProvider.ReusableCandidate _candidate = new NPCSmartInteractCandidateProvider.ReusableCandidate();

		// Token: 0x0200062A RID: 1578
		private class ReusableCandidate : ISmartInteractCandidate
		{
			// Token: 0x17000449 RID: 1097
			// (get) Token: 0x060034BF RID: 13503 RVA: 0x005E011B File Offset: 0x005DE31B
			// (set) Token: 0x060034C0 RID: 13504 RVA: 0x005E0123 File Offset: 0x005DE323
			public float DistanceFromCursor { get; private set; }

			// Token: 0x060034C1 RID: 13505 RVA: 0x005E012C File Offset: 0x005DE32C
			public void WinCandidacy()
			{
				Main.SmartInteractNPC = this._npcIndexToTarget;
				Main.SmartInteractShowingGenuine = true;
			}

			// Token: 0x060034C2 RID: 13506 RVA: 0x005E013F File Offset: 0x005DE33F
			public void Reuse(int npcIndex, float npcDistanceFromCursor)
			{
				this._npcIndexToTarget = npcIndex;
				this.DistanceFromCursor = npcDistanceFromCursor;
			}

			// Token: 0x040064F4 RID: 25844
			private int _npcIndexToTarget;
		}
	}
}
