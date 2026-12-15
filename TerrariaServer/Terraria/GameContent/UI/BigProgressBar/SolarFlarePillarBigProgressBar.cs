using System;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020006D7 RID: 1751
	public class SolarFlarePillarBigProgressBar : LunarPillarBigProgessBar
	{
		// Token: 0x06003CAE RID: 15534 RVA: 0x00622734 File Offset: 0x00620934
		internal override float GetCurrentShieldValue()
		{
			return (float)NPC.ShieldStrengthTowerSolar;
		}

		// Token: 0x06003CAF RID: 15535 RVA: 0x0062273C File Offset: 0x0062093C
		internal override float GetMaxShieldValue()
		{
			return (float)NPC.ShieldStrengthTowerMax;
		}

		// Token: 0x06003CB0 RID: 15536 RVA: 0x00622744 File Offset: 0x00620944
		internal override bool IsPlayerInCombatArea()
		{
			return Main.LocalPlayer.ZoneTowerSolar;
		}
	}
}
