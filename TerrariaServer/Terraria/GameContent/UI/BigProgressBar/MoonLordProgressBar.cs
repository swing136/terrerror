using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.ID;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020006D2 RID: 1746
	public class MoonLordProgressBar : IBigProgressBar
	{
		// Token: 0x06003C9B RID: 15515 RVA: 0x00622230 File Offset: 0x00620430
		public MoonLordProgressBar()
		{
			this._referenceDummy = new NPC();
		}

		// Token: 0x06003C9C RID: 15516 RVA: 0x00622280 File Offset: 0x00620480
		public bool ValidateAndCollectNecessaryInfo(ref BigProgressBarInfo info)
		{
			if (info.npcIndexToAimAt < 0 || info.npcIndexToAimAt > Main.maxNPCs)
			{
				return false;
			}
			NPC npc = Main.npc[info.npcIndexToAimAt];
			if ((!npc.active || this.IsInBadAI(npc)) && !this.TryFindingAnotherMoonLordPiece(ref info))
			{
				return false;
			}
			int num = 0;
			NPCSpawnParams matchingSpawnParams = npc.GetMatchingSpawnParams();
			this._referenceDummy.SetDefaults(398, matchingSpawnParams);
			num += this._referenceDummy.lifeMax;
			this._referenceDummy.SetDefaults(396, matchingSpawnParams);
			num += this._referenceDummy.lifeMax;
			this._referenceDummy.SetDefaults(397, matchingSpawnParams);
			num += this._referenceDummy.lifeMax;
			num += this._referenceDummy.lifeMax;
			float num2 = 0f;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc2 = Main.npc[i];
				if (npc2.active && this.ValidIds.Contains(npc2.type) && !this.IsInBadAI(npc2))
				{
					num2 += (float)npc2.life;
				}
			}
			this._cache.SetLife(num2, (float)num);
			return true;
		}

		// Token: 0x06003C9D RID: 15517 RVA: 0x006223A8 File Offset: 0x006205A8
		private bool IsInBadAI(NPC npc)
		{
			return (npc.type == 398 && (npc.ai[0] == 2f || npc.ai[0] == -1f)) || (npc.type == 398 && npc.localAI[3] == 0f) || (npc.ai[0] == -2f || npc.ai[0] == -3f);
		}

		// Token: 0x06003C9E RID: 15518 RVA: 0x00622424 File Offset: 0x00620624
		public void Draw(ref BigProgressBarInfo info, SpriteBatch spriteBatch)
		{
			int num = NPCID.Sets.BossHeadTextures[396];
			Texture2D value = TextureAssets.NpcHeadBoss[num].Value;
			Rectangle barIconFrame = value.Frame(1, 1, 0, 0, 0, 0);
			BigProgressBarHelper.DrawFancyBar(spriteBatch, this._cache.LifeCurrent, this._cache.LifeMax, value, barIconFrame);
		}

		// Token: 0x06003C9F RID: 15519 RVA: 0x00622478 File Offset: 0x00620678
		private bool TryFindingAnotherMoonLordPiece(ref BigProgressBarInfo info)
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc.active && this.ValidIds.Contains(npc.type) && !this.IsInBadAI(npc))
				{
					info.npcIndexToAimAt = i;
					return true;
				}
			}
			return false;
		}

		// Token: 0x04006B04 RID: 27396
		private BigProgressBarCache _cache;

		// Token: 0x04006B05 RID: 27397
		private NPC _referenceDummy;

		// Token: 0x04006B06 RID: 27398
		private HashSet<int> ValidIds = new HashSet<int>
		{
			396,
			397,
			398
		};
	}
}
