using System;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x02000657 RID: 1623
	public interface IItemDropRuleCondition : IProvideItemConditionDescription
	{
		// Token: 0x0600357F RID: 13695
		bool CanDrop(DropAttemptInfo info);

		// Token: 0x06003580 RID: 13696
		bool CanShowItemDropInUI();
	}
}
