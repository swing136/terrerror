using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x0200081F RID: 2079
	public class ItemDropResolver
	{
		// Token: 0x06004255 RID: 16981 RVA: 0x0064207B File Offset: 0x0064027B
		public ItemDropResolver(ItemDropDatabase database)
		{
			this._database = database;
		}

		// Token: 0x06004256 RID: 16982 RVA: 0x0064208C File Offset: 0x0064028C
		public void TryDropping(DropAttemptInfo info)
		{
			List<IItemDropRule> rulesForNPCID = this._database.GetRulesForNPCID(info.npc.netID, true);
			for (int i = 0; i < rulesForNPCID.Count; i++)
			{
				this.ResolveRule(rulesForNPCID[i], info);
			}
		}

		// Token: 0x06004257 RID: 16983 RVA: 0x006420D4 File Offset: 0x006402D4
		private ItemDropAttemptResult ResolveRule(IItemDropRule rule, DropAttemptInfo info)
		{
			if (!rule.CanDrop(info))
			{
				ItemDropAttemptResult itemDropAttemptResult = new ItemDropAttemptResult
				{
					State = ItemDropAttemptResultState.DoesntFillConditions
				};
				this.ResolveRuleChains(rule, info, itemDropAttemptResult);
				return itemDropAttemptResult;
			}
			INestedItemDropRule nestedItemDropRule = rule as INestedItemDropRule;
			ItemDropAttemptResult itemDropAttemptResult2;
			if (nestedItemDropRule != null)
			{
				itemDropAttemptResult2 = nestedItemDropRule.TryDroppingItem(info, new ItemDropRuleResolveAction(this.ResolveRule));
			}
			else
			{
				itemDropAttemptResult2 = rule.TryDroppingItem(info);
			}
			this.ResolveRuleChains(rule, info, itemDropAttemptResult2);
			return itemDropAttemptResult2;
		}

		// Token: 0x06004258 RID: 16984 RVA: 0x00642139 File Offset: 0x00640339
		private void ResolveRuleChains(IItemDropRule rule, DropAttemptInfo info, ItemDropAttemptResult parentResult)
		{
			this.ResolveRuleChains(ref info, ref parentResult, rule.ChainedRules);
		}

		// Token: 0x06004259 RID: 16985 RVA: 0x0064214C File Offset: 0x0064034C
		private void ResolveRuleChains(ref DropAttemptInfo info, ref ItemDropAttemptResult parentResult, List<IItemDropRuleChainAttempt> ruleChains)
		{
			if (ruleChains == null)
			{
				return;
			}
			for (int i = 0; i < ruleChains.Count; i++)
			{
				IItemDropRuleChainAttempt itemDropRuleChainAttempt = ruleChains[i];
				if (itemDropRuleChainAttempt.CanChainIntoRule(parentResult))
				{
					this.ResolveRule(itemDropRuleChainAttempt.RuleToChain, info);
				}
			}
		}

		// Token: 0x04006DDA RID: 28122
		private ItemDropDatabase _database;
	}
}
