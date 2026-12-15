using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.ID;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020006DB RID: 1755
	public class PirateShipBigProgressBar : IBigProgressBar
	{
		// Token: 0x06003CBE RID: 15550 RVA: 0x00622794 File Offset: 0x00620994
		public PirateShipBigProgressBar()
		{
			this._referenceDummy = new NPC();
		}

		// Token: 0x06003CBF RID: 15551 RVA: 0x006227C0 File Offset: 0x006209C0
		public bool ValidateAndCollectNecessaryInfo(ref BigProgressBarInfo info)
		{
			if (info.npcIndexToAimAt < 0 || info.npcIndexToAimAt > Main.maxNPCs)
			{
				return false;
			}
			NPC npc = Main.npc[info.npcIndexToAimAt];
			if (!npc.active || npc.type != 491)
			{
				if (!this.TryFindingAnotherPirateShipPiece(ref info))
				{
					return false;
				}
				npc = Main.npc[info.npcIndexToAimAt];
			}
			int num = 0;
			this._referenceDummy.SetDefaults(492, npc.GetMatchingSpawnParams());
			num += this._referenceDummy.lifeMax * 4;
			float num2 = 0f;
			for (int i = 0; i < 4; i++)
			{
				int num3 = (int)npc.ai[i];
				if (Main.npc.IndexInRange(num3))
				{
					NPC npc2 = Main.npc[num3];
					if (npc2.active && npc2.type == 492)
					{
						num2 += (float)npc2.life;
					}
				}
			}
			this._cache.SetLife(num2, (float)num);
			return true;
		}

		// Token: 0x06003CC0 RID: 15552 RVA: 0x006228B0 File Offset: 0x00620AB0
		public void Draw(ref BigProgressBarInfo info, SpriteBatch spriteBatch)
		{
			int num = NPCID.Sets.BossHeadTextures[491];
			Texture2D value = TextureAssets.NpcHeadBoss[num].Value;
			Rectangle barIconFrame = value.Frame(1, 1, 0, 0, 0, 0);
			BigProgressBarHelper.DrawFancyBar(spriteBatch, this._cache.LifeCurrent, this._cache.LifeMax, value, barIconFrame);
		}

		// Token: 0x06003CC1 RID: 15553 RVA: 0x00622904 File Offset: 0x00620B04
		private bool TryFindingAnotherPirateShipPiece(ref BigProgressBarInfo info)
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc.active && this.ValidIds.Contains(npc.type))
				{
					info.npcIndexToAimAt = i;
					return true;
				}
			}
			return false;
		}

		// Token: 0x04006B0F RID: 27407
		private BigProgressBarCache _cache;

		// Token: 0x04006B10 RID: 27408
		private NPC _referenceDummy;

		// Token: 0x04006B11 RID: 27409
		private HashSet<int> ValidIds = new HashSet<int>
		{
			491
		};
	}
}
