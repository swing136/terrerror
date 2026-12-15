using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.ID;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020007B0 RID: 1968
	public class MoonLordProgressBar : IBigProgressBar
	{
		// Token: 0x06003C48 RID: 15432 RVA: 0x0060B1D4 File Offset: 0x006093D4
		public MoonLordProgressBar()
		{
			this._referenceDummy = new NPC();
		}

		// Token: 0x06003C49 RID: 15433 RVA: 0x0060B224 File Offset: 0x00609424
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

		// Token: 0x06003C4A RID: 15434 RVA: 0x0060B34C File Offset: 0x0060954C
		private bool IsInBadAI(NPC npc)
		{
			return (npc.type == 398 && (npc.ai[0] == 2f || npc.ai[0] == -1f)) || (npc.type == 398 && npc.localAI[3] == 0f) || (npc.ai[0] == -2f || npc.ai[0] == -3f);
		}

		// Token: 0x06003C4B RID: 15435 RVA: 0x0060B3C8 File Offset: 0x006095C8
		public void Draw(ref BigProgressBarInfo info, SpriteBatch spriteBatch)
		{
			int num = NPCID.Sets.BossHeadTextures[396];
			Texture2D value = TextureAssets.NpcHeadBoss[num].Value;
			Rectangle barIconFrame = value.Frame(1, 1, 0, 0, 0, 0);
			BigProgressBarHelper.DrawFancyBar(spriteBatch, this._cache.LifeCurrent, this._cache.LifeMax, value, barIconFrame);
		}

		// Token: 0x06003C4C RID: 15436 RVA: 0x0060B41C File Offset: 0x0060961C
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

		// Token: 0x04006909 RID: 26889
		private BigProgressBarCache _cache;

		// Token: 0x0400690A RID: 26890
		private NPC _referenceDummy;

		// Token: 0x0400690B RID: 26891
		private HashSet<int> ValidIds = new HashSet<int>
		{
			396,
			397,
			398
		};
	}
}
