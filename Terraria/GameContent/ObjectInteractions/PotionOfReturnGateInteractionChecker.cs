using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.ObjectInteractions
{
	// Token: 0x02000630 RID: 1584
	public class PotionOfReturnGateInteractionChecker : AHoverInteractionChecker
	{
		// Token: 0x060034D6 RID: 13526 RVA: 0x005E03C8 File Offset: 0x005DE5C8
		internal override bool? AttemptOverridingHoverStatus(Player player, Rectangle rectangle)
		{
			if (Main.SmartInteractPotionOfReturn)
			{
				return new bool?(true);
			}
			return null;
		}

		// Token: 0x060034D7 RID: 13527 RVA: 0x005E03EC File Offset: 0x005DE5EC
		internal override void DoHoverEffect(Player player, Rectangle hitbox)
		{
			player.noThrow = 2;
			player.cursorItemIconEnabled = true;
			player.cursorItemIconID = 4870;
		}

		// Token: 0x060034D8 RID: 13528 RVA: 0x005E0407 File Offset: 0x005DE607
		internal override bool ShouldBlockInteraction(Player player, Rectangle hitbox)
		{
			return Player.BlockInteractionWithProjectiles != 0;
		}

		// Token: 0x060034D9 RID: 13529 RVA: 0x005E0411 File Offset: 0x005DE611
		internal override void PerformInteraction(Player player, Rectangle hitbox)
		{
			player.DoPotionOfReturnReturnToOriginalUsePosition();
		}
	}
}
