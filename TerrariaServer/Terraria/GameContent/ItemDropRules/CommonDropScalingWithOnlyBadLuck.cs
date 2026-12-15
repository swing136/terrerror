using System;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007C0 RID: 1984
	public class CommonDropScalingWithOnlyBadLuck : CommonDrop
	{
		// Token: 0x060040BD RID: 16573 RVA: 0x0063FBAC File Offset: 0x0063DDAC
		public CommonDropScalingWithOnlyBadLuck(int itemId, int chanceDenominator, int amountDroppedMinimum = 1, int amountDroppedMaximum = 1, int chanceNumerator = 1) : base(itemId, chanceDenominator, amountDroppedMinimum, amountDroppedMaximum, chanceNumerator)
		{
		}

		// Token: 0x060040BE RID: 16574 RVA: 0x0063FB28 File Offset: 0x0063DD28
		public CommonDropScalingWithOnlyBadLuck(int itemId, int chanceDenominator, int amountDroppedMinimum, int amountDroppedMaximum) : base(itemId, chanceDenominator, amountDroppedMinimum, amountDroppedMaximum, 1)
		{
		}

		// Token: 0x060040BF RID: 16575 RVA: 0x0063FBBC File Offset: 0x0063DDBC
		public override ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			if (info.player.RollOnlyBadLuck(this.chanceDenominator) < this.chanceNumerator)
			{
				CommonCode.DropItemFromNPC(info.npc, this.itemId, info.rng.Next(this.amountDroppedMinimum, this.amountDroppedMaximum + 1), false);
				return new ItemDropAttemptResult
				{
					State = ItemDropAttemptResultState.Success
				};
			}
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.FailedRandomRoll
			};
		}
	}
}
