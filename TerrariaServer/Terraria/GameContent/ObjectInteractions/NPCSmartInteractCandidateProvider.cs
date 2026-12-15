using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria.GameContent.ObjectInteractions
{
	// Token: 0x02000773 RID: 1907
	public class NPCSmartInteractCandidateProvider : ISmartInteractCandidateProvider
	{
		// Token: 0x06003F32 RID: 16178 RVA: 0x0063447D File Offset: 0x0063267D
		public void ClearSelfAndPrepareForCheck()
		{
			Main.SmartInteractNPC = -1;
		}

		// Token: 0x06003F33 RID: 16179 RVA: 0x00634488 File Offset: 0x00632688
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

		// Token: 0x04006CD8 RID: 27864
		private NPCSmartInteractCandidateProvider.ReusableCandidate _candidate = new NPCSmartInteractCandidateProvider.ReusableCandidate();

		// Token: 0x02000774 RID: 1908
		private class ReusableCandidate : ISmartInteractCandidate
		{
			// Token: 0x170004CD RID: 1229
			// (get) Token: 0x06003F35 RID: 16181 RVA: 0x006345A3 File Offset: 0x006327A3
			// (set) Token: 0x06003F36 RID: 16182 RVA: 0x006345AB File Offset: 0x006327AB
			public float DistanceFromCursor { get; private set; }

			// Token: 0x06003F37 RID: 16183 RVA: 0x006345B4 File Offset: 0x006327B4
			public void WinCandidacy()
			{
				Main.SmartInteractNPC = this._npcIndexToTarget;
				Main.SmartInteractShowingGenuine = true;
			}

			// Token: 0x06003F38 RID: 16184 RVA: 0x006345C7 File Offset: 0x006327C7
			public void Reuse(int npcIndex, float npcDistanceFromCursor)
			{
				this._npcIndexToTarget = npcIndex;
				this.DistanceFromCursor = npcDistanceFromCursor;
			}

			// Token: 0x04006CDA RID: 27866
			private int _npcIndexToTarget;
		}
	}
}
