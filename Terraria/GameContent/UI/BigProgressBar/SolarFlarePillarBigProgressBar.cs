using System;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020007B5 RID: 1973
	public class SolarFlarePillarBigProgressBar : LunarPillarBigProgessBar
	{
		// Token: 0x06003C5B RID: 15451 RVA: 0x0060B6D8 File Offset: 0x006098D8
		internal override float GetCurrentShieldValue()
		{
			return (float)NPC.ShieldStrengthTowerSolar;
		}

		// Token: 0x06003C5C RID: 15452 RVA: 0x0060B6E0 File Offset: 0x006098E0
		internal override float GetMaxShieldValue()
		{
			return (float)NPC.ShieldStrengthTowerMax;
		}

		// Token: 0x06003C5D RID: 15453 RVA: 0x0060B6E8 File Offset: 0x006098E8
		internal override bool IsPlayerInCombatArea()
		{
			return Main.LocalPlayer.ZoneTowerSolar;
		}
	}
}
