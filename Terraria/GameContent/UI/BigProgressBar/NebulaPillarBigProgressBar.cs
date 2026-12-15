using System;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020007B7 RID: 1975
	public class NebulaPillarBigProgressBar : LunarPillarBigProgessBar
	{
		// Token: 0x06003C63 RID: 15459 RVA: 0x0060B710 File Offset: 0x00609910
		internal override float GetCurrentShieldValue()
		{
			return (float)NPC.ShieldStrengthTowerNebula;
		}

		// Token: 0x06003C64 RID: 15460 RVA: 0x0060B6E0 File Offset: 0x006098E0
		internal override float GetMaxShieldValue()
		{
			return (float)NPC.ShieldStrengthTowerMax;
		}

		// Token: 0x06003C65 RID: 15461 RVA: 0x0060B718 File Offset: 0x00609918
		internal override bool IsPlayerInCombatArea()
		{
			return Main.LocalPlayer.ZoneTowerNebula;
		}
	}
}
