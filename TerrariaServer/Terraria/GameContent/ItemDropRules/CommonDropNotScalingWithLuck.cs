using System;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007BF RID: 1983
	public class CommonDropNotScalingWithLuck : CommonDrop
	{
		// Token: 0x060040BB RID: 16571 RVA: 0x0063FB28 File Offset: 0x0063DD28
		public CommonDropNotScalingWithLuck(int itemId, int chanceDenominator, int amountDroppedMinimum, int amountDroppedMaximum) : base(itemId, chanceDenominator, amountDroppedMinimum, amountDroppedMaximum, 1)
		{
		}

		// Token: 0x060040BC RID: 16572 RVA: 0x0063FB38 File Offset: 0x0063DD38
		public override ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			if (info.rng.Next(this.chanceDenominator) < this.chanceNumerator)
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
