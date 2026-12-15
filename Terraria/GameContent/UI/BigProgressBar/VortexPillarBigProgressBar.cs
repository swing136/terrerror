using System;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020007B6 RID: 1974
	public class VortexPillarBigProgressBar : LunarPillarBigProgessBar
	{
		// Token: 0x06003C5F RID: 15455 RVA: 0x0060B6FC File Offset: 0x006098FC
		internal override float GetCurrentShieldValue()
		{
			return (float)NPC.ShieldStrengthTowerVortex;
		}

		// Token: 0x06003C60 RID: 15456 RVA: 0x0060B6E0 File Offset: 0x006098E0
		internal override float GetMaxShieldValue()
		{
			return (float)NPC.ShieldStrengthTowerMax;
		}

		// Token: 0x06003C61 RID: 15457 RVA: 0x0060B704 File Offset: 0x00609904
		internal override bool IsPlayerInCombatArea()
		{
			return Main.LocalPlayer.ZoneTowerVortex;
		}
	}
}
