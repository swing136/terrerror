using System;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x0200065F RID: 1631
	public class DropPerPlayerOnThePlayer : CommonDrop
	{
		// Token: 0x06003596 RID: 13718 RVA: 0x005E2610 File Offset: 0x005E0810
		public DropPerPlayerOnThePlayer(int itemId, int chanceDenominator, int amountDroppedMinimum, int amountDroppedMaximum, IItemDropRuleCondition optionalCondition) : base(itemId, chanceDenominator, amountDroppedMinimum, amountDroppedMaximum, 1)
		{
			this.condition = optionalCondition;
		}

		// Token: 0x06003597 RID: 13719 RVA: 0x005E2626 File Offset: 0x005E0826
		public override bool CanDrop(DropAttemptInfo info)
		{
			return this.condition == null || this.condition.CanDrop(info);
		}

		// Token: 0x06003598 RID: 13720 RVA: 0x005E2640 File Offset: 0x005E0840
		public override ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			CommonCode.DropItemForEachInteractingPlayerOnThePlayer(info.npc, this.itemId, info.rng, this.chanceNumerator, this.chanceDenominator, info.rng.Next(this.amountDroppedMinimum, this.amountDroppedMaximum + 1), true);
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.Success
			};
		}

		// Token: 0x04006556 RID: 25942
		public IItemDropRuleCondition condition;
	}
}
