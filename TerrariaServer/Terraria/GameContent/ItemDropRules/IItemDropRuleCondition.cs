using System;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007BA RID: 1978
	public interface IItemDropRuleCondition : IProvideItemConditionDescription
	{
		// Token: 0x060040AC RID: 16556
		bool CanDrop(DropAttemptInfo info);

		// Token: 0x060040AD RID: 16557
		bool CanShowItemDropInUI();
	}
}
