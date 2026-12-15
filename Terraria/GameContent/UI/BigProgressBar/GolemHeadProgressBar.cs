using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.ID;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020007AF RID: 1967
	public class GolemHeadProgressBar : IBigProgressBar
	{
		// Token: 0x06003C44 RID: 15428 RVA: 0x0060B015 File Offset: 0x00609215
		public GolemHeadProgressBar()
		{
			this._referenceDummy = new NPC();
		}

		// Token: 0x06003C45 RID: 15429 RVA: 0x0060B04C File Offset: 0x0060924C
		public bool ValidateAndCollectNecessaryInfo(ref BigProgressBarInfo info)
		{
			if (info.npcIndexToAimAt < 0 || info.npcIndexToAimAt > Main.maxNPCs)
			{
				return false;
			}
			NPC npc = Main.npc[info.npcIndexToAimAt];
			if (!npc.active && !this.TryFindingAnotherGolemPiece(ref info))
			{
				return false;
			}
			int num = 0;
			this._referenceDummy.SetDefaults(245, npc.GetMatchingSpawnParams());
			num += this._referenceDummy.lifeMax;
			this._referenceDummy.SetDefaults(246, npc.GetMatchingSpawnParams());
			num += this._referenceDummy.lifeMax;
			float num2 = 0f;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc2 = Main.npc[i];
				if (npc2.active && this.ValidIds.Contains(npc2.type))
				{
					num2 += (float)npc2.life;
				}
			}
			this._cache.SetLife(num2, (float)num);
			return true;
		}

		// Token: 0x06003C46 RID: 15430 RVA: 0x0060B134 File Offset: 0x00609334
		public void Draw(ref BigProgressBarInfo info, SpriteBatch spriteBatch)
		{
			int num = NPCID.Sets.BossHeadTextures[246];
			Texture2D value = TextureAssets.NpcHeadBoss[num].Value;
			Rectangle barIconFrame = value.Frame(1, 1, 0, 0, 0, 0);
			BigProgressBarHelper.DrawFancyBar(spriteBatch, this._cache.LifeCurrent, this._cache.LifeMax, value, barIconFrame);
		}

		// Token: 0x06003C47 RID: 15431 RVA: 0x0060B188 File Offset: 0x00609388
		private bool TryFindingAnotherGolemPiece(ref BigProgressBarInfo info)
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

		// Token: 0x04006906 RID: 26886
		private BigProgressBarCache _cache;

		// Token: 0x04006907 RID: 26887
		private NPC _referenceDummy;

		// Token: 0x04006908 RID: 26888
		private HashSet<int> ValidIds = new HashSet<int>
		{
			246,
			245
		};
	}
}
