using System;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020006DA RID: 1754
	public class StardustPillarBigProgressBar : LunarPillarBigProgessBar
	{
		// Token: 0x06003CBA RID: 15546 RVA: 0x00622780 File Offset: 0x00620980
		internal override float GetCurrentShieldValue()
		{
			return (float)NPC.ShieldStrengthTowerStardust;
		}

		// Token: 0x06003CBB RID: 15547 RVA: 0x0062273C File Offset: 0x0062093C
		internal override float GetMaxShieldValue()
		{
			return (float)NPC.ShieldStrengthTowerMax;
		}

		// Token: 0x06003CBC RID: 15548 RVA: 0x00622788 File Offset: 0x00620988
		internal override bool IsPlayerInCombatArea()
		{
			return Main.LocalPlayer.ZoneTowerStardust;
		}
	}
}
