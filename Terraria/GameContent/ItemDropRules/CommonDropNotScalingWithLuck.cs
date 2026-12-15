using System;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x0200065C RID: 1628
	public class CommonDropNotScalingWithLuck : CommonDrop
	{
		// Token: 0x0600358E RID: 13710 RVA: 0x005E2464 File Offset: 0x005E0664
		public CommonDropNotScalingWithLuck(int itemId, int chanceDenominator, int amountDroppedMinimum, int amountDroppedMaximum) : base(itemId, chanceDenominator, amountDroppedMinimum, amountDroppedMaximum, 1)
		{
		}

		// Token: 0x0600358F RID: 13711 RVA: 0x005E2474 File Offset: 0x005E0674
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
