using System;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007C2 RID: 1986
	public class DropPerPlayerOnThePlayer : CommonDrop
	{
		// Token: 0x060040C3 RID: 16579 RVA: 0x0063FCD4 File Offset: 0x0063DED4
		public DropPerPlayerOnThePlayer(int itemId, int chanceDenominator, int amountDroppedMinimum, int amountDroppedMaximum, IItemDropRuleCondition optionalCondition) : base(itemId, chanceDenominator, amountDroppedMinimum, amountDroppedMaximum, 1)
		{
			this.condition = optionalCondition;
		}

		// Token: 0x060040C4 RID: 16580 RVA: 0x0063FCEA File Offset: 0x0063DEEA
		public override bool CanDrop(DropAttemptInfo info)
		{
			return this.condition == null || this.condition.CanDrop(info);
		}

		// Token: 0x060040C5 RID: 16581 RVA: 0x0063FD04 File Offset: 0x0063DF04
		public override ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			CommonCode.DropItemForEachInteractingPlayerOnThePlayer(info.npc, this.itemId, info.rng, this.chanceNumerator, this.chanceDenominator, info.rng.Next(this.amountDroppedMinimum, this.amountDroppedMaximum + 1), true);
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.Success
			};
		}

		// Token: 0x04006D9E RID: 28062
		public IItemDropRuleCondition condition;
	}
}
