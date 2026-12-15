using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020007B3 RID: 1971
	public class TwinsBigProgressBar : IBigProgressBar
	{
		// Token: 0x06003C52 RID: 15442 RVA: 0x0060B490 File Offset: 0x00609690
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
			int num = (npc.type == 126) ? 125 : 126;
			int num2 = npc.lifeMax;
			int num3 = npc.life;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc2 = Main.npc[i];
				if (npc2.active && npc2.type == num)
				{
					num2 += npc2.lifeMax;
					num3 += npc2.life;
					break;
				}
			}
			this._cache.SetLife((float)num3, (float)num2);
			this._headIndex = npc.GetBossHeadTextureIndex();
			return true;
		}

		// Token: 0x06003C53 RID: 15443 RVA: 0x0060B550 File Offset: 0x00609750
		public void Draw(ref BigProgressBarInfo info, SpriteBatch spriteBatch)
		{
			Texture2D value = TextureAssets.NpcHeadBoss[this._headIndex].Value;
			Rectangle barIconFrame = value.Frame(1, 1, 0, 0, 0, 0);
			BigProgressBarHelper.DrawFancyBar(spriteBatch, this._cache.LifeCurrent, this._cache.LifeMax, value, barIconFrame);
		}

		// Token: 0x04006910 RID: 26896
		private BigProgressBarCache _cache;

		// Token: 0x04006911 RID: 26897
		private int _headIndex;
	}
}
