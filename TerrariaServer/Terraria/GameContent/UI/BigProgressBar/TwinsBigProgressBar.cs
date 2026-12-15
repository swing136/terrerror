using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020006D5 RID: 1749
	public class TwinsBigProgressBar : IBigProgressBar
	{
		// Token: 0x06003CA5 RID: 15525 RVA: 0x006224EC File Offset: 0x006206EC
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

		// Token: 0x06003CA6 RID: 15526 RVA: 0x006225AC File Offset: 0x006207AC
		public void Draw(ref BigProgressBarInfo info, SpriteBatch spriteBatch)
		{
			Texture2D value = TextureAssets.NpcHeadBoss[this._headIndex].Value;
			Rectangle barIconFrame = value.Frame(1, 1, 0, 0, 0, 0);
			BigProgressBarHelper.DrawFancyBar(spriteBatch, this._cache.LifeCurrent, this._cache.LifeMax, value, barIconFrame);
		}

		// Token: 0x04006B0B RID: 27403
		private BigProgressBarCache _cache;

		// Token: 0x04006B0C RID: 27404
		private int _headIndex;
	}
}
