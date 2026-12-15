using System;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007B6 RID: 1974
	public interface INestedItemDropRule
	{
		// Token: 0x060040A8 RID: 16552
		ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info, ItemDropRuleResolveAction resolveAction);
	}
}
