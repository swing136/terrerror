using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.ID;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020007AE RID: 1966
	public class BrainOfCthuluBigProgressBar : IBigProgressBar
	{
		// Token: 0x06003C41 RID: 15425 RVA: 0x0060AED7 File Offset: 0x006090D7
		public BrainOfCthuluBigProgressBar()
		{
			this._creeperForReference = new NPC();
		}

		// Token: 0x06003C42 RID: 15426 RVA: 0x0060AEEC File Offset: 0x006090EC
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

		// Token: 0x06003C43 RID: 15427 RVA: 0x0060AFC4 File Offset: 0x006091C4
		public void Draw(ref BigProgressBarInfo info, SpriteBatch spriteBatch)
		{
			int num = NPCID.Sets.BossHeadTextures[266];
			Texture2D value = TextureAssets.NpcHeadBoss[num].Value;
			Rectangle barIconFrame = value.Frame(1, 1, 0, 0, 0, 0);
			BigProgressBarHelper.DrawFancyBar(spriteBatch, this._cache.LifeCurrent, this._cache.LifeMax, value, barIconFrame);
		}

		// Token: 0x04006904 RID: 26884
		private BigProgressBarCache _cache;

		// Token: 0x04006905 RID: 26885
		private NPC _creeperForReference;
	}
}
