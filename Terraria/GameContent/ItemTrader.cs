using System;
using System.Collections.Generic;

namespace Terraria.GameContent
{
	// Token: 0x02000537 RID: 1335
	public class ItemTrader
	{
		// Token: 0x0600305D RID: 12381 RVA: 0x005BB235 File Offset: 0x005B9435
		public void AddOption_Interchangable(int itemType1, int itemType2)
		{
			this.AddOption_OneWay(itemType1, 1, itemType2, 1);
			this.AddOption_OneWay(itemType2, 1, itemType1, 1);
		}

		// Token: 0x0600305E RID: 12382 RVA: 0x005BB24C File Offset: 0x005B944C
		public void AddOption_CyclicLoop(params int[] typesInOrder)
		{
			for (int i = 0; i < typesInOrder.Length - 1; i++)
			{
				this.AddOption_OneWay(typesInOrder[i], 1, typesInOrder[i + 1], 1);
			}
			this.AddOption_OneWay(typesInOrder[typesInOrder.Length - 1], 1, typesInOrder[0], 1);
		}

		// Token: 0x0600305F RID: 12383 RVA: 0x005BB28C File Offset: 0x005B948C
		public void AddOption_FromAny(int givingItemType, params int[] takingItemTypes)
		{
			for (int i = 0; i < takingItemTypes.Length; i++)
			{
				this.AddOption_OneWay(takingItemTypes[i], 1, givingItemType, 1);
			}
		}

		// Token: 0x06003060 RID: 12384 RVA: 0x005BB2B3 File Offset: 0x005B94B3
		public void AddOption_OneWay(int takingItemType, int takingItemStack, int givingItemType, int givingItemStack)
		{
			this._options.Add(new ItemTrader.TradeOption
			{
				TakingItemType = takingItemType,
				TakingItemStack = takingItemStack,
				GivingItemType = givingItemType,
				GivingItemStack = givingItemStack
			});
		}

		// Token: 0x06003061 RID: 12385 RVA: 0x005BB2E4 File Offset: 0x005B94E4
		public bool TryGetTradeOption(Item item, out ItemTrader.TradeOption option)
		{
			option = null;
			int type = item.type;
			int stack = item.stack;
			for (int i = 0; i < this._options.Count; i++)
			{
				ItemTrader.TradeOption tradeOption = this._options[i];
				if (tradeOption.WillTradeFor(type, stack))
				{
					option = tradeOption;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003062 RID: 12386 RVA: 0x005BB338 File Offset: 0x005B9538
		public static ItemTrader CreateChlorophyteExtractinator()
		{
			ItemTrader itemTrader = new ItemTrader();
			itemTrader.AddOption_Interchangable(12, 699);
			itemTrader.AddOption_Interchangable(11, 700);
			itemTrader.AddOption_Interchangable(14, 701);
			itemTrader.AddOption_Interchangable(13, 702);
			itemTrader.AddOption_Interchangable(56, 880);
			itemTrader.AddOption_Interchangable(364, 1104);
			itemTrader.AddOption_Interchangable(365, 1105);
			itemTrader.AddOption_Interchangable(366, 1106);
			itemTrader.AddOption_CyclicLoop(new int[]
			{
				134,
				137,
				139
			});
			itemTrader.AddOption_Interchangable(20, 703);
			itemTrader.AddOption_Interchangable(22, 704);
			itemTrader.AddOption_Interchangable(21, 705);
			itemTrader.AddOption_Interchangable(19, 706);
			itemTrader.AddOption_Interchangable(57, 1257);
			itemTrader.AddOption_Interchangable(381, 1184);
			itemTrader.AddOption_Interchangable(382, 1191);
			itemTrader.AddOption_Interchangable(391, 1198);
			itemTrader.AddOption_Interchangable(86, 1329);
			itemTrader.AddOption_FromAny(3, new int[]
			{
				61,
				836,
				409
			});
			itemTrader.AddOption_FromAny(169, new int[]
			{
				370,
				1246,
				408
			});
			itemTrader.AddOption_FromAny(664, new int[]
			{
				833,
				835,
				834
			});
			itemTrader.AddOption_FromAny(3271, new int[]
			{
				3276,
				3277,
				3339
			});
			itemTrader.AddOption_FromAny(3272, new int[]
			{
				3274,
				3275,
				3338
			});
			return itemTrader;
		}

		// Token: 0x04006073 RID: 24691
		public static ItemTrader ChlorophyteExtractinator = ItemTrader.CreateChlorophyteExtractinator();

		// Token: 0x04006074 RID: 24692
		private List<ItemTrader.TradeOption> _options = new List<ItemTrader.TradeOption>();

		// Token: 0x02000538 RID: 1336
		public class TradeOption
		{
			// Token: 0x06003065 RID: 12389 RVA: 0x005BB4F9 File Offset: 0x005B96F9
			public bool WillTradeFor(int offeredItemType, int offeredItemStack)
			{
				return offeredItemType == this.TakingItemType && offeredItemStack >= this.TakingItemStack;
			}

			// Token: 0x04006075 RID: 24693
			public int TakingItemType;

			// Token: 0x04006076 RID: 24694
			public int TakingItemStack;

			// Token: 0x04006077 RID: 24695
			public int GivingItemType;

			// Token: 0x04006078 RID: 24696
			public int GivingItemStack;
		}
	}
}
