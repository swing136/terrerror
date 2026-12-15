using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.ID;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020006CF RID: 1743
	public class EaterOfWorldsProgressBar : IBigProgressBar
	{
		// Token: 0x06003C90 RID: 15504 RVA: 0x00621DAE File Offset: 0x0061FFAE
		public EaterOfWorldsProgressBar()
		{
			this._segmentForReference = new NPC();
		}

		// Token: 0x06003C91 RID: 15505 RVA: 0x00621DC4 File Offset: 0x0061FFC4
		public bool ValidateAndCollectNecessaryInfo(ref BigProgressBarInfo info)
		{
			if (info.npcIndexToAimAt < 0 || info.npcIndexToAimAt > Main.maxNPCs)
			{
				return false;
			}
			NPC npc = Main.npc[info.npcIndexToAimAt];
			if (!npc.active && !this.TryFindingAnotherEOWPiece(ref info))
			{
				return false;
			}
			int num = 2;
			int num2 = NPC.GetEaterOfWorldsSegmentsCount() + num;
			this._segmentForReference.SetDefaults(14, npc.GetMatchingSpawnParams());
			int num3 = 0;
			int num4 = this._segmentForReference.lifeMax * num2;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc2 = Main.npc[i];
				if (npc2.active && npc2.type >= 13 && npc2.type <= 15)
				{
					num3 += npc2.life;
				}
			}
			int num5 = num3;
			int num6 = num4;
			this._cache.SetLife((float)num5, (float)num6);
			return true;
		}

		// Token: 0x06003C92 RID: 15506 RVA: 0x00621E98 File Offset: 0x00620098
		public void Draw(ref BigProgressBarInfo info, SpriteBatch spriteBatch)
		{
			int num = NPCID.Sets.BossHeadTextures[13];
			Texture2D value = TextureAssets.NpcHeadBoss[num].Value;
			Rectangle barIconFrame = value.Frame(1, 1, 0, 0, 0, 0);
			BigProgressBarHelper.DrawFancyBar(spriteBatch, this._cache.LifeCurrent, this._cache.LifeMax, value, barIconFrame);
		}

		// Token: 0x06003C93 RID: 15507 RVA: 0x00621EE8 File Offset: 0x006200E8
		private bool TryFindingAnotherEOWPiece(ref BigProgressBarInfo info)
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc.active && npc.type >= 13 && npc.type <= 15)
				{
					info.npcIndexToAimAt = i;
					return true;
				}
			}
			return false;
		}

		// Token: 0x04006AFD RID: 27389
		private BigProgressBarCache _cache;

		// Token: 0x04006AFE RID: 27390
		private NPC _segmentForReference;
	}
}
