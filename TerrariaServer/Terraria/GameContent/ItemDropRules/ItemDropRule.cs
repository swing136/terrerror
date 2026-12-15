using System;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007B1 RID: 1969
	public class ItemDropRule
	{
		// Token: 0x06004088 RID: 16520 RVA: 0x0063F3BB File Offset: 0x0063D5BB
		public static IItemDropRule Common(int itemId, int chanceDenominator = 1, int minimumDropped = 1, int maximumDropped = 1)
		{
			return new CommonDrop(itemId, chanceDenominator, minimumDropped, maximumDropped, 1);
		}

		// Token: 0x06004089 RID: 16521 RVA: 0x0063F3C7 File Offset: 0x0063D5C7
		public static IItemDropRule BossBag(int itemId)
		{
			return new DropBasedOnExpertMode(ItemDropRule.DropNothing(), new DropLocalPerClientAndResetsNPCMoneyTo0(itemId, 1, 1, 1, null));
		}

		// Token: 0x0600408A RID: 16522 RVA: 0x0063F3DD File Offset: 0x0063D5DD
		public static IItemDropRule BossBagByCondition(IItemDropRuleCondition condition, int itemId)
		{
			return new DropBasedOnExpertMode(ItemDropRule.DropNothing(), new DropLocalPerClientAndResetsNPCMoneyTo0(itemId, 1, 1, 1, condition));
		}

		// Token: 0x0600408B RID: 16523 RVA: 0x0063F3F3 File Offset: 0x0063D5F3
		public static IItemDropRule ExpertGetsRerolls(int itemId, int chanceDenominator, int expertRerolls)
		{
			return new DropBasedOnExpertMode(ItemDropRule.WithRerolls(itemId, 0, chanceDenominator, 1, 1), ItemDropRule.WithRerolls(itemId, expertRerolls, chanceDenominator, 1, 1));
		}

		// Token: 0x0600408C RID: 16524 RVA: 0x0063F40E File Offset: 0x0063D60E
		public static IItemDropRule MasterModeCommonDrop(int itemId)
		{
			return ItemDropRule.ByCondition(new Conditions.IsMasterMode(), itemId, 1, 1, 1, 1);
		}

		// Token: 0x0600408D RID: 16525 RVA: 0x0063F41F File Offset: 0x0063D61F
		public static IItemDropRule MasterModeDropOnAllPlayers(int itemId, int chanceDenominator = 1)
		{
			return new DropBasedOnMasterMode(ItemDropRule.DropNothing(), new DropPerPlayerOnThePlayer(itemId, chanceDenominator, 1, 1, new Conditions.IsMasterMode()));
		}

		// Token: 0x0600408E RID: 16526 RVA: 0x0063F439 File Offset: 0x0063D639
		public static IItemDropRule WithRerolls(int itemId, int rerolls, int chanceDenominator = 1, int minimumDropped = 1, int maximumDropped = 1)
		{
			return new CommonDropWithRerolls(itemId, chanceDenominator, minimumDropped, maximumDropped, rerolls);
		}

		// Token: 0x0600408F RID: 16527 RVA: 0x0063F446 File Offset: 0x0063D646
		public static IItemDropRule ByCondition(IItemDropRuleCondition condition, int itemId, int chanceDenominator = 1, int minimumDropped = 1, int maximumDropped = 1, int chanceNumerator = 1)
		{
			return new ItemDropWithConditionRule(itemId, chanceDenominator, minimumDropped, maximumDropped, condition, chanceNumerator);
		}

		// Token: 0x06004090 RID: 16528 RVA: 0x0063F455 File Offset: 0x0063D655
		public static IItemDropRule ScalingWithOnlyBadLuck(int itemId, int chanceDenominator = 1, int minimumDropped = 1, int maximumDropped = 1)
		{
			return new CommonDropScalingWithOnlyBadLuck(itemId, chanceDenominator, minimumDropped, maximumDropped);
		}

		// Token: 0x06004091 RID: 16529 RVA: 0x0063F460 File Offset: 0x0063D660
		public static IItemDropRule NotScalingWithLuck(int itemId, int chanceDenominator = 1, int minimumDropped = 1, int maximumDropped = 1)
		{
			return new CommonDropNotScalingWithLuck(itemId, chanceDenominator, minimumDropped, maximumDropped);
		}

		// Token: 0x06004092 RID: 16530 RVA: 0x0063F46B File Offset: 0x0063D66B
		public static IItemDropRule OneFromOptionsNotScalingWithLuck(int chanceDenominator, params int[] options)
		{
			return new OneFromOptionsNotScaledWithLuckDropRule(chanceDenominator, 1, options);
		}

		// Token: 0x06004093 RID: 16531 RVA: 0x0063F475 File Offset: 0x0063D675
		public static IItemDropRule OneFromOptionsNotScalingWithLuckWithX(int chanceDenominator, int chanceNumerator, params int[] options)
		{
			return new OneFromOptionsNotScaledWithLuckDropRule(chanceDenominator, chanceNumerator, options);
		}

		// Token: 0x06004094 RID: 16532 RVA: 0x0063F47F File Offset: 0x0063D67F
		public static IItemDropRule OneFromOptions(int chanceDenominator, params int[] options)
		{
			return new OneFromOptionsDropRule(chanceDenominator, 1, options);
		}

		// Token: 0x06004095 RID: 16533 RVA: 0x0063F489 File Offset: 0x0063D689
		public static IItemDropRule OneFromOptionsWithNumerator(int chanceDenominator, int chanceNumerator, params int[] options)
		{
			return new OneFromOptionsDropRule(chanceDenominator, chanceNumerator, options);
		}

		// Token: 0x06004096 RID: 16534 RVA: 0x0063F493 File Offset: 0x0063D693
		public static IItemDropRule DropNothing()
		{
			return new DropNothing();
		}

		// Token: 0x06004097 RID: 16535 RVA: 0x0063F49C File Offset: 0x0063D69C
		public static IItemDropRule Gel(int chanceDenominator = 1, int minimumDropped = 1, int maximumDropped = 1)
		{
			short itemId = 23;
			int num = 2;
			return new DropBasedOnExtraGel(ItemDropRule.Common((int)itemId, chanceDenominator, minimumDropped, maximumDropped), ItemDropRule.Common((int)itemId, chanceDenominator, minimumDropped * num, maximumDropped * num));
		}

		// Token: 0x06004098 RID: 16536 RVA: 0x0063F4C9 File Offset: 0x0063D6C9
		public static IItemDropRule NormalvsExpert(int itemId, int chanceDenominatorInNormal, int chanceDenominatorInExpert)
		{
			return new DropBasedOnExpertMode(ItemDropRule.Common(itemId, chanceDenominatorInNormal, 1, 1), ItemDropRule.Common(itemId, chanceDenominatorInExpert, 1, 1));
		}

		// Token: 0x06004099 RID: 16537 RVA: 0x0063F4E2 File Offset: 0x0063D6E2
		public static IItemDropRule NormalvsExpertNotScalingWithLuck(int itemId, int chanceDenominatorInNormal, int chanceDenominatorInExpert)
		{
			return new DropBasedOnExpertMode(ItemDropRule.NotScalingWithLuck(itemId, chanceDenominatorInNormal, 1, 1), ItemDropRule.NotScalingWithLuck(itemId, chanceDenominatorInExpert, 1, 1));
		}

		// Token: 0x0600409A RID: 16538 RVA: 0x0063F4FB File Offset: 0x0063D6FB
		public static IItemDropRule NormalvsExpertOneFromOptionsNotScalingWithLuck(int chanceDenominatorInNormal, int chanceDenominatorInExpert, params int[] options)
		{
			return new DropBasedOnExpertMode(ItemDropRule.OneFromOptionsNotScalingWithLuck(chanceDenominatorInNormal, options), ItemDropRule.OneFromOptionsNotScalingWithLuck(chanceDenominatorInExpert, options));
		}

		// Token: 0x0600409B RID: 16539 RVA: 0x0063F510 File Offset: 0x0063D710
		public static IItemDropRule NormalvsExpertOneFromOptions(int chanceDenominatorInNormal, int chanceDenominatorInExpert, params int[] options)
		{
			return new DropBasedOnExpertMode(ItemDropRule.OneFromOptions(chanceDenominatorInNormal, options), ItemDropRule.OneFromOptions(chanceDenominatorInExpert, options));
		}

		// Token: 0x0600409C RID: 16540 RVA: 0x0063F525 File Offset: 0x0063D725
		public static IItemDropRule Food(int itemId, int chanceDenominator, int minimumDropped = 1, int maximumDropped = 1)
		{
			return new ItemDropWithConditionRule(itemId, chanceDenominator, minimumDropped, maximumDropped, new Conditions.NotFromStatue(), 1);
		}

		// Token: 0x0600409D RID: 16541 RVA: 0x0063F536 File Offset: 0x0063D736
		public static IItemDropRule StatusImmunityItem(int itemId, int dropsOutOfX)
		{
			return ItemDropRule.ExpertGetsRerolls(itemId, dropsOutOfX, 1);
		}
	}
}
