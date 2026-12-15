using System;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x0200065D RID: 1629
	public class CommonDropScalingWithOnlyBadLuck : CommonDrop
	{
		// Token: 0x06003590 RID: 13712 RVA: 0x005E24E8 File Offset: 0x005E06E8
		public CommonDropScalingWithOnlyBadLuck(int itemId, int chanceDenominator, int amountDroppedMinimum = 1, int amountDroppedMaximum = 1, int chanceNumerator = 1) : base(itemId, chanceDenominator, amountDroppedMinimum, amountDroppedMaximum, chanceNumerator)
		{
		}

		// Token: 0x06003591 RID: 13713 RVA: 0x005E2464 File Offset: 0x005E0664
		public CommonDropScalingWithOnlyBadLuck(int itemId, int chanceDenominator, int amountDroppedMinimum, int amountDroppedMaximum) : base(itemId, chanceDenominator, amountDroppedMinimum, amountDroppedMaximum, 1)
		{
		}

		// Token: 0x06003592 RID: 13714 RVA: 0x005E24F8 File Offset: 0x005E06F8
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
