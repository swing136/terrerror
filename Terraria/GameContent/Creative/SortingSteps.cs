using System;
using System.Collections.Generic;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.Creative
{
	// Token: 0x020006E5 RID: 1765
	public static class SortingSteps
	{
		// Token: 0x020006E6 RID: 1766
		public abstract class ACreativeItemSortStep : ICreativeItemSortStep, IEntrySortStep<Item>, IComparer<Item>
		{
			// Token: 0x06003823 RID: 14371
			public abstract string GetDisplayNameKey();

			// Token: 0x06003824 RID: 14372
			public abstract int Compare(Item x, Item y);
		}

		// Token: 0x020006E7 RID: 1767
		public abstract class AStepByFittingFilter : SortingSteps.ACreativeItemSortStep
		{
			// Token: 0x06003826 RID: 14374 RVA: 0x005EE89C File Offset: 0x005ECA9C
			public override int Compare(Item x, Item y)
			{
				int num = this.FitsFilter(x).CompareTo(this.FitsFilter(y));
				if (num == 0)
				{
					num = 1;
				}
				return num;
			}

			// Token: 0x06003827 RID: 14375
			public abstract bool FitsFilter(Item item);

			// Token: 0x06003828 RID: 14376 RVA: 0x005EE8C6 File Offset: 0x005ECAC6
			public virtual int CompareWhenBothFit(Item x, Item y)
			{
				return string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
			}
		}

		// Token: 0x020006E8 RID: 1768
		public class Blocks : SortingSteps.AStepByFittingFilter
		{
			// Token: 0x0600382A RID: 14378 RVA: 0x005EE8E2 File Offset: 0x005ECAE2
			public override string GetDisplayNameKey()
			{
				return "CreativePowers.Sort_Blocks";
			}

			// Token: 0x0600382B RID: 14379 RVA: 0x005EE8E9 File Offset: 0x005ECAE9
			public override bool FitsFilter(Item item)
			{
				return item.createTile >= 0 && !Main.tileFrameImportant[item.createTile];
			}
		}

		// Token: 0x020006E9 RID: 1769
		public class Walls : SortingSteps.AStepByFittingFilter
		{
			// Token: 0x0600382D RID: 14381 RVA: 0x005EE90D File Offset: 0x005ECB0D
			public override string GetDisplayNameKey()
			{
				return "CreativePowers.Sort_Walls";
			}

			// Token: 0x0600382E RID: 14382 RVA: 0x005EE914 File Offset: 0x005ECB14
			public override bool FitsFilter(Item item)
			{
				return item.createWall >= 0;
			}
		}

		// Token: 0x020006EA RID: 1770
		public class PlaceableObjects : SortingSteps.AStepByFittingFilter
		{
			// Token: 0x06003830 RID: 14384 RVA: 0x005EE922 File Offset: 0x005ECB22
			public override string GetDisplayNameKey()
			{
				return "CreativePowers.Sort_PlaceableObjects";
			}

			// Token: 0x06003831 RID: 14385 RVA: 0x005EE929 File Offset: 0x005ECB29
			public override bool FitsFilter(Item item)
			{
				return item.createTile >= 0 && Main.tileFrameImportant[item.createTile];
			}
		}

		// Token: 0x020006EB RID: 1771
		public class ByUnlockStatus : SortingSteps.ACreativeItemSortStep
		{
			// Token: 0x06003833 RID: 14387 RVA: 0x005EE942 File Offset: 0x005ECB42
			public override string GetDisplayNameKey()
			{
				return "CreativePowers.Sort_UnlockedFirst";
			}

			// Token: 0x06003834 RID: 14388 RVA: 0x005EE94C File Offset: 0x005ECB4C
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

		// Token: 0x020006EC RID: 1772
		public class ByCreativeSortingId : SortingSteps.ACreativeItemSortStep
		{
			// Token: 0x06003836 RID: 14390 RVA: 0x005EE9B1 File Offset: 0x005ECBB1
			public override string GetDisplayNameKey()
			{
				return "CreativePowers.Sort_SortingID";
			}

			// Token: 0x06003837 RID: 14391 RVA: 0x005EE9B8 File Offset: 0x005ECBB8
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

		// Token: 0x020006ED RID: 1773
		public class Alphabetical : SortingSteps.ACreativeItemSortStep
		{
			// Token: 0x06003839 RID: 14393 RVA: 0x005EEA1C File Offset: 0x005ECC1C
			public override string GetDisplayNameKey()
			{
				return "CreativePowers.Sort_Alphabetical";
			}

			// Token: 0x0600383A RID: 14394 RVA: 0x005EEA24 File Offset: 0x005ECC24
			public override int Compare(Item x, Item y)
			{
				string name = x.Name;
				string name2 = y.Name;
				return name.CompareTo(name2);
			}
		}
	}
}
