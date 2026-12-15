using System;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020006D8 RID: 1752
	public class VortexPillarBigProgressBar : LunarPillarBigProgessBar
	{
		// Token: 0x06003CB2 RID: 15538 RVA: 0x00622758 File Offset: 0x00620958
		internal override float GetCurrentShieldValue()
		{
			return (float)NPC.ShieldStrengthTowerVortex;
		}

		// Token: 0x06003CB3 RID: 15539 RVA: 0x0062273C File Offset: 0x0062093C
		internal override float GetMaxShieldValue()
		{
			return (float)NPC.ShieldStrengthTowerMax;
		}

		// Token: 0x06003CB4 RID: 15540 RVA: 0x00622760 File Offset: 0x00620960
		internal override bool IsPlayerInCombatArea()
		{
			return Main.LocalPlayer.ZoneTowerVortex;
		}
	}
}
