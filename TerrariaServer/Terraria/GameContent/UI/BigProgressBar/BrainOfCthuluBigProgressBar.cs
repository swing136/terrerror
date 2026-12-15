using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.ID;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020006D0 RID: 1744
	public class BrainOfCthuluBigProgressBar : IBigProgressBar
	{
		// Token: 0x06003C94 RID: 15508 RVA: 0x00621F33 File Offset: 0x00620133
		public BrainOfCthuluBigProgressBar()
		{
			this._creeperForReference = new NPC();
		}

		// Token: 0x06003C95 RID: 15509 RVA: 0x00621F48 File Offset: 0x00620148
		public bool ValidateAndCollectNecessaryInfo(ref BigProgressBarInfo info)
		{
			if (info.npcIndexToAimAt < 0 || info.npcIndexToAimAt > Main.maxNPCs)
			{
				return false;
			}
			NPC npc = Main.npc[info.npcIndexToAimAt];
			if (!npc.active)
			{
				return false;
			}
			int brainOfCthuluCreepersCount = NPC.GetBrainOfCthuluCreepersCount();
			this._creeperForReference.SetDefaults(267, npc.GetMatchingSpawnParams());
			int num = this._creeperForReference.lifeMax * brainOfCthuluCreepersCount;
			float num2 = 0f;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc2 = Main.npc[i];
				if (npc2.active && npc2.type == this._creeperForReference.type)
				{
					num2 += (float)npc2.life;
				}
			}
			float current = (float)npc.life + num2;
			int num3 = npc.lifeMax + num;
			this._cache.SetLife(current, (float)num3);
			return true;
		}

		// Token: 0x06003C96 RID: 15510 RVA: 0x00622020 File Offset: 0x00620220
		public void Draw(ref BigProgressBarInfo info, SpriteBatch spriteBatch)
		{
			int num = NPCID.Sets.BossHeadTextures[266];
			Texture2D value = TextureAssets.NpcHeadBoss[num].Value;
			Rectangle barIconFrame = value.Frame(1, 1, 0, 0, 0, 0);
			BigProgressBarHelper.DrawFancyBar(spriteBatch, this._cache.LifeCurrent, this._cache.LifeMax, value, barIconFrame);
		}

		// Token: 0x04006AFF RID: 27391
		private BigProgressBarCache _cache;

		// Token: 0x04006B00 RID: 27392
		private NPC _creeperForReference;
	}
}
