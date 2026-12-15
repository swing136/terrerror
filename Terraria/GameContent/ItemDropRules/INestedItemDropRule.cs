using System;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x02000653 RID: 1619
	public interface INestedItemDropRule
	{
		// Token: 0x0600357B RID: 13691
		ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info, ItemDropRuleResolveAction resolveAction);
	}
}
