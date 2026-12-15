using System;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020006D9 RID: 1753
	public class NebulaPillarBigProgressBar : LunarPillarBigProgessBar
	{
		// Token: 0x06003CB6 RID: 15542 RVA: 0x0062276C File Offset: 0x0062096C
		internal override float GetCurrentShieldValue()
		{
			return (float)NPC.ShieldStrengthTowerNebula;
		}

		// Token: 0x06003CB7 RID: 15543 RVA: 0x0062273C File Offset: 0x0062093C
		internal override float GetMaxShieldValue()
		{
			return (float)NPC.ShieldStrengthTowerMax;
		}

		// Token: 0x06003CB8 RID: 15544 RVA: 0x00622774 File Offset: 0x00620974
		internal override bool IsPlayerInCombatArea()
		{
			return Main.LocalPlayer.ZoneTowerNebula;
		}
	}
}
