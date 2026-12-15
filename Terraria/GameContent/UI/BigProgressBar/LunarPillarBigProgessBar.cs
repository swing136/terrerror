using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020007B4 RID: 1972
	public abstract class LunarPillarBigProgessBar : IBigProgressBar
	{
		// Token: 0x06003C55 RID: 15445 RVA: 0x0060B59C File Offset: 0x0060979C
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
			int bossHeadTextureIndex = npc.GetBossHeadTextureIndex();
			if (bossHeadTextureIndex == -1)
			{
				return false;
			}
			if (!this.IsPlayerInCombatArea())
			{
				return false;
			}
			if (npc.ai[2] == 1f)
			{
				return false;
			}
			Utils.Clamp<float>((float)npc.life / (float)npc.lifeMax, 0f, 1f);
			float num = (float)((int)MathHelper.Clamp(this.GetCurrentShieldValue(), 0f, this.GetMaxShieldValue())) / this.GetMaxShieldValue();
			this._cache.SetLife((float)npc.life, (float)npc.lifeMax);
			this._cache.SetShield(this.GetCurrentShieldValue(), this.GetMaxShieldValue());
			this._headIndex = bossHeadTextureIndex;
			return true;
		}

		// Token: 0x06003C56 RID: 15446 RVA: 0x0060B678 File Offset: 0x00609878
		public void Draw(ref BigProgressBarInfo info, SpriteBatch spriteBatch)
		{
			Texture2D value = TextureAssets.NpcHeadBoss[this._headIndex].Value;
			Rectangle barIconFrame = value.Frame(1, 1, 0, 0, 0, 0);
			BigProgressBarHelper.DrawFancyBar(spriteBatch, this._cache.LifeCurrent, this._cache.LifeMax, value, barIconFrame, this._cache.ShieldCurrent, this._cache.ShieldMax);
		}

		// Token: 0x06003C57 RID: 15447
		internal abstract float GetCurrentShieldValue();

		// Token: 0x06003C58 RID: 15448
		internal abstract float GetMaxShieldValue();

		// Token: 0x06003C59 RID: 15449
		internal abstract bool IsPlayerInCombatArea();

		// Token: 0x04006912 RID: 26898
		private BigProgressBarCache _cache;

		// Token: 0x04006913 RID: 26899
		private int _headIndex;
	}
}
