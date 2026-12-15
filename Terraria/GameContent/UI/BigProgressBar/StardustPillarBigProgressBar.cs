using System;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020007B8 RID: 1976
	public class StardustPillarBigProgressBar : LunarPillarBigProgessBar
	{
		// Token: 0x06003C67 RID: 15463 RVA: 0x0060B724 File Offset: 0x00609924
		internal override float GetCurrentShieldValue()
		{
			return (float)NPC.ShieldStrengthTowerStardust;
		}

		// Token: 0x06003C68 RID: 15464 RVA: 0x0060B6E0 File Offset: 0x006098E0
		internal override float GetMaxShieldValue()
		{
			return (float)NPC.ShieldStrengthTowerMax;
		}

		// Token: 0x06003C69 RID: 15465 RVA: 0x0060B72C File Offset: 0x0060992C
		internal override bool IsPlayerInCombatArea()
		{
			return Main.LocalPlayer.ZoneTowerStardust;
		}
	}
}
