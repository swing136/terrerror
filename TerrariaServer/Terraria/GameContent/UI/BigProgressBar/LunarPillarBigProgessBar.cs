using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020006D6 RID: 1750
	public abstract class LunarPillarBigProgessBar : IBigProgressBar
	{
		// Token: 0x06003CA8 RID: 15528 RVA: 0x006225F8 File Offset: 0x006207F8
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

		// Token: 0x06003CA9 RID: 15529 RVA: 0x006226D4 File Offset: 0x006208D4
		public void Draw(ref BigProgressBarInfo info, SpriteBatch spriteBatch)
		{
			Texture2D value = TextureAssets.NpcHeadBoss[this._headIndex].Value;
			Rectangle barIconFrame = value.Frame(1, 1, 0, 0, 0, 0);
			BigProgressBarHelper.DrawFancyBar(spriteBatch, this._cache.LifeCurrent, this._cache.LifeMax, value, barIconFrame, this._cache.ShieldCurrent, this._cache.ShieldMax);
		}

		// Token: 0x06003CAA RID: 15530
		internal abstract float GetCurrentShieldValue();

		// Token: 0x06003CAB RID: 15531
		internal abstract float GetMaxShieldValue();

		// Token: 0x06003CAC RID: 15532
		internal abstract bool IsPlayerInCombatArea();

		// Token: 0x04006B0D RID: 27405
		private BigProgressBarCache _cache;

		// Token: 0x04006B0E RID: 27406
		private int _headIndex;
	}
}
