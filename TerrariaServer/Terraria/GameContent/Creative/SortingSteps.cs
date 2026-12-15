using System;
using System.Collections.Generic;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.Creative
{
	// Token: 0x0200092D RID: 2349
	public static class SortingSteps
	{
		// Token: 0x0200092E RID: 2350
		public abstract class ACreativeItemSortStep : ICreativeItemSortStep, IEntrySortStep<Item>, IComparer<Item>
		{
			// Token: 0x06004876 RID: 18550
			public abstract string GetDisplayNameKey();

			// Token: 0x06004877 RID: 18551
			public abstract int Compare(Item x, Item y);
		}

		// Token: 0x0200092F RID: 2351
		public abstract class AStepByFittingFilter : SortingSteps.ACreativeItemSortStep
		{
			// Token: 0x06004879 RID: 18553 RVA: 0x0069FF9C File Offset: 0x0069E19C
			public override int Compare(Item x, Item y)
			{
				int num = this.FitsFilter(x).CompareTo(this.FitsFilter(y));
				if (num == 0)
				{
					num = 1;
				}
				return num;
			}

			// Token: 0x0600487A RID: 18554
			public abstract bool FitsFilter(Item item);

			// Token: 0x0600487B RID: 18555 RVA: 0x0069FFC6 File Offset: 0x0069E1C6
			public virtual int CompareWhenBothFit(Item x, Item y)
			{
				return string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
			}
		}

		// Token: 0x02000930 RID: 2352
		public class Blocks : SortingSteps.AStepByFittingFilter
		{
			// Token: 0x0600487D RID: 18557 RVA: 0x0069FFE2 File Offset: 0x0069E1E2
			public override string GetDisplayNameKey()
			{
				return "CreativePowers.Sort_Blocks";
			}

			// Token: 0x0600487E RID: 18558 RVA: 0x0069FFE9 File Offset: 0x0069E1E9
			public override bool FitsFilter(Item item)
			{
				return item.createTile >= 0 && !Main.tileFrameImportant[item.createTile];
			}
		}

		// Token: 0x02000931 RID: 2353
		public class Walls : SortingSteps.AStepByFittingFilter
		{
			// Token: 0x06004880 RID: 18560 RVA: 0x006A000D File Offset: 0x0069E20D
			public override string GetDisplayNameKey()
			{
				return "CreativePowers.Sort_Walls";
			}

			// Token: 0x06004881 RID: 18561 RVA: 0x006A0014 File Offset: 0x0069E214
			public override bool FitsFilter(Item item)
			{
				return item.createWall >= 0;
			}
		}

		// Token: 0x02000932 RID: 2354
		public class PlaceableObjects : SortingSteps.AStepByFittingFilter
		{
			// Token: 0x06004883 RID: 18563 RVA: 0x006A0022 File Offset: 0x0069E222
			public override string GetDisplayNameKey()
			{
				return "CreativePowers.Sort_PlaceableObjects";
			}

			// Token: 0x06004884 RID: 18564 RVA: 0x006A0029 File Offset: 0x0069E229
			public override bool FitsFilter(Item item)
			{
				return item.createTile >= 0 && Main.tileFrameImportant[item.createTile];
			}
		}

		// Token: 0x02000933 RID: 2355
		public class ByUnlockStatus : SortingSteps.ACreativeItemSortStep
		{
			// Token: 0x06004886 RID: 18566 RVA: 0x006A0042 File Offset: 0x0069E242
			public override string GetDisplayNameKey()
			{
				return "CreativePowers.Sort_UnlockedFirst";
			}

			// Token: 0x06004887 RID: 18567 RVA: 0x006A004C File Offset: 0x0069E24C
			public override int Compare(Item x, Item y)
			{
				ItemsSacrificedUnlocksTracker itemSacrifices = Main.LocalPlayerCreativeTracker.ItemSacrifices;
				bool flag = itemSacrifices.IsNewlyResearched(x.type);
				bool flag2 = itemSacrifices.IsNewlyResearched(y.type);
				if (flag != flag2)
				{
					if (!flag)
					{
						return 1;
					}
					return -1;
				}
				else
				{
					bool flag3 = itemSacrifices.IsFullyResearched(x.type);
					bool flag4 = itemSacrifices.IsFullyResearched(y.type);
					if (flag3 == flag4)
					{
						return 0;
					}
					if (!flag3)
					{
						return 1;
					}
					return -1;
				}
			}
		}

		// Token: 0x02000934 RID: 2356
		public class ByCreativeSortingId : SortingSteps.ACreativeItemSortStep
		{
			// Token: 0x06004889 RID: 18569 RVA: 0x006A00B1 File Offset: 0x0069E2B1
			public override string GetDisplayNameKey()
			{
				return "CreativePowers.Sort_SortingID";
			}

			// Token: 0x0600488A RID: 18570 RVA: 0x006A00B8 File Offset: 0x0069E2B8
			public override int Compare(Item x, Item y)
			{
				ContentSamples.CreativeHelper.ItemGroupAndOrderInGroup itemGroupAndOrderInGroup = ContentSamples.ItemCreativeSortingId[x.type];
				ContentSamples.CreativeHelper.ItemGroupAndOrderInGroup itemGroupAndOrderInGroup2 = ContentSamples.ItemCreativeSortingId[y.type];
				int num = itemGroupAndOrderInGroup.Group.CompareTo(itemGroupAndOrderInGroup2.Group);
				if (num == 0)
				{
					num = itemGroupAndOrderInGroup.OrderInGroup.CompareTo(itemGroupAndOrderInGroup2.OrderInGroup);
				}
				return num;
			}
		}

		// Token: 0x02000935 RID: 2357
		public class Alphabetical : SortingSteps.ACreativeItemSortStep
		{
			// Token: 0x0600488C RID: 18572 RVA: 0x006A011C File Offset: 0x0069E31C
			public override string GetDisplayNameKey()
			{
				return "CreativePowers.Sort_Alphabetical";
			}

			// Token: 0x0600488D RID: 18573 RVA: 0x006A0124 File Offset: 0x0069E324
			public override int Compare(Item x, Item y)
			{
				string name = x.Name;
				string name2 = y.Name;
				return name.CompareTo(name2);
			}
		}
	}
}
