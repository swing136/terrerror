using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000721 RID: 1825
	public static class SortingSteps
	{
		// Token: 0x02000722 RID: 1826
		public class ByNetId : IBestiarySortStep, IEntrySortStep<BestiaryEntry>, IComparer<BestiaryEntry>
		{
			// Token: 0x1700048D RID: 1165
			// (get) Token: 0x060039B6 RID: 14774 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool HiddenFromSortOptions
			{
				get
				{
					return true;
				}
			}

			// Token: 0x060039B7 RID: 14775 RVA: 0x005FA68C File Offset: 0x005F888C
			public int Compare(BestiaryEntry x, BestiaryEntry y)
			{
				NPCNetIdBestiaryInfoElement npcnetIdBestiaryInfoElement = x.Info.FirstOrDefault((IBestiaryInfoElement element) => element is NPCNetIdBestiaryInfoElement) as NPCNetIdBestiaryInfoElement;
				NPCNetIdBestiaryInfoElement npcnetIdBestiaryInfoElement2 = y.Info.FirstOrDefault((IBestiaryInfoElement element) => element is NPCNetIdBestiaryInfoElement) as NPCNetIdBestiaryInfoElement;
				if (npcnetIdBestiaryInfoElement == null && npcnetIdBestiaryInfoElement2 != null)
				{
					return 1;
				}
				if (npcnetIdBestiaryInfoElement2 == null && npcnetIdBestiaryInfoElement != null)
				{
					return -1;
				}
				if (npcnetIdBestiaryInfoElement == null || npcnetIdBestiaryInfoElement2 == null)
				{
					return 0;
				}
				return npcnetIdBestiaryInfoElement.NetId.CompareTo(npcnetIdBestiaryInfoElement2.NetId);
			}

			// Token: 0x060039B8 RID: 14776 RVA: 0x005FA725 File Offset: 0x005F8925
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_ID";
			}
		}

		// Token: 0x02000724 RID: 1828
		public class ByUnlockState : IBestiarySortStep, IEntrySortStep<BestiaryEntry>, IComparer<BestiaryEntry>
		{
			// Token: 0x1700048E RID: 1166
			// (get) Token: 0x060039BE RID: 14782 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool HiddenFromSortOptions
			{
				get
				{
					return true;
				}
			}

			// Token: 0x060039BF RID: 14783 RVA: 0x005FA744 File Offset: 0x005F8944
			public int Compare(BestiaryEntry x, BestiaryEntry y)
			{
				BestiaryUICollectionInfo entryUICollectionInfo = x.UIInfoProvider.GetEntryUICollectionInfo();
				BestiaryUICollectionInfo entryUICollectionInfo2 = y.UIInfoProvider.GetEntryUICollectionInfo();
				return y.Icon.GetUnlockState(entryUICollectionInfo2).CompareTo(x.Icon.GetUnlockState(entryUICollectionInfo));
			}

			// Token: 0x060039C0 RID: 14784 RVA: 0x005FA789 File Offset: 0x005F8989
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_Unlocks";
			}
		}

		// Token: 0x02000725 RID: 1829
		public class ByBestiarySortingId : IBestiarySortStep, IEntrySortStep<BestiaryEntry>, IComparer<BestiaryEntry>
		{
			// Token: 0x1700048F RID: 1167
			// (get) Token: 0x060039C2 RID: 14786 RVA: 0x001EA4A7 File Offset: 0x001E86A7
			public bool HiddenFromSortOptions
			{
				get
				{
					return false;
				}
			}

			// Token: 0x060039C3 RID: 14787 RVA: 0x005FA790 File Offset: 0x005F8990
			public int Compare(BestiaryEntry x, BestiaryEntry y)
			{
				NPCNetIdBestiaryInfoElement npcnetIdBestiaryInfoElement = x.Info.FirstOrDefault((IBestiaryInfoElement element) => element is NPCNetIdBestiaryInfoElement) as NPCNetIdBestiaryInfoElement;
				NPCNetIdBestiaryInfoElement npcnetIdBestiaryInfoElement2 = y.Info.FirstOrDefault((IBestiaryInfoElement element) => element is NPCNetIdBestiaryInfoElement) as NPCNetIdBestiaryInfoElement;
				if (npcnetIdBestiaryInfoElement == null && npcnetIdBestiaryInfoElement2 != null)
				{
					return 1;
				}
				if (npcnetIdBestiaryInfoElement2 == null && npcnetIdBestiaryInfoElement != null)
				{
					return -1;
				}
				if (npcnetIdBestiaryInfoElement == null || npcnetIdBestiaryInfoElement2 == null)
				{
					return 0;
				}
				int num = ContentSamples.NpcBestiarySortingId[npcnetIdBestiaryInfoElement.NetId];
				int value = ContentSamples.NpcBestiarySortingId[npcnetIdBestiaryInfoElement2.NetId];
				return num.CompareTo(value);
			}

			// Token: 0x060039C4 RID: 14788 RVA: 0x005FA83F File Offset: 0x005F8A3F
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_BestiaryID";
			}
		}

		// Token: 0x02000727 RID: 1831
		public class ByBestiaryRarity : IBestiarySortStep, IEntrySortStep<BestiaryEntry>, IComparer<BestiaryEntry>
		{
			// Token: 0x17000490 RID: 1168
			// (get) Token: 0x060039CA RID: 14794 RVA: 0x001EA4A7 File Offset: 0x001E86A7
			public bool HiddenFromSortOptions
			{
				get
				{
					return false;
				}
			}

			// Token: 0x060039CB RID: 14795 RVA: 0x005FA854 File Offset: 0x005F8A54
			public int Compare(BestiaryEntry x, BestiaryEntry y)
			{
				NPCNetIdBestiaryInfoElement npcnetIdBestiaryInfoElement = x.Info.FirstOrDefault((IBestiaryInfoElement element) => element is NPCNetIdBestiaryInfoElement) as NPCNetIdBestiaryInfoElement;
				NPCNetIdBestiaryInfoElement npcnetIdBestiaryInfoElement2 = y.Info.FirstOrDefault((IBestiaryInfoElement element) => element is NPCNetIdBestiaryInfoElement) as NPCNetIdBestiaryInfoElement;
				if (npcnetIdBestiaryInfoElement == null && npcnetIdBestiaryInfoElement2 != null)
				{
					return 1;
				}
				if (npcnetIdBestiaryInfoElement2 == null && npcnetIdBestiaryInfoElement != null)
				{
					return -1;
				}
				if (npcnetIdBestiaryInfoElement == null || npcnetIdBestiaryInfoElement2 == null)
				{
					return 0;
				}
				int value = ContentSamples.NpcBestiaryRarityStars[npcnetIdBestiaryInfoElement.NetId];
				return ContentSamples.NpcBestiaryRarityStars[npcnetIdBestiaryInfoElement2.NetId].CompareTo(value);
			}

			// Token: 0x060039CC RID: 14796 RVA: 0x005FA903 File Offset: 0x005F8B03
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_Rarity";
			}
		}

		// Token: 0x02000729 RID: 1833
		public class Alphabetical : IBestiarySortStep, IEntrySortStep<BestiaryEntry>, IComparer<BestiaryEntry>
		{
			// Token: 0x17000491 RID: 1169
			// (get) Token: 0x060039D2 RID: 14802 RVA: 0x001EA4A7 File Offset: 0x001E86A7
			public bool HiddenFromSortOptions
			{
				get
				{
					return false;
				}
			}

			// Token: 0x060039D3 RID: 14803 RVA: 0x005FA918 File Offset: 0x005F8B18
			public int Compare(BestiaryEntry x, BestiaryEntry y)
			{
				NPCNetIdBestiaryInfoElement npcnetIdBestiaryInfoElement = x.Info.FirstOrDefault((IBestiaryInfoElement element) => element is NPCNetIdBestiaryInfoElement) as NPCNetIdBestiaryInfoElement;
				NPCNetIdBestiaryInfoElement npcnetIdBestiaryInfoElement2 = y.Info.FirstOrDefault((IBestiaryInfoElement element) => element is NPCNetIdBestiaryInfoElement) as NPCNetIdBestiaryInfoElement;
				if (npcnetIdBestiaryInfoElement == null && npcnetIdBestiaryInfoElement2 != null)
				{
					return 1;
				}
				if (npcnetIdBestiaryInfoElement2 == null && npcnetIdBestiaryInfoElement != null)
				{
					return -1;
				}
				if (npcnetIdBestiaryInfoElement == null || npcnetIdBestiaryInfoElement2 == null)
				{
					return 0;
				}
				string textValue = Language.GetTextValue(ContentSamples.NpcsByNetId[npcnetIdBestiaryInfoElement.NetId].TypeName);
				string textValue2 = Language.GetTextValue(ContentSamples.NpcsByNetId[npcnetIdBestiaryInfoElement2.NetId].TypeName);
				return textValue.CompareTo(textValue2);
			}

			// Token: 0x060039D4 RID: 14804 RVA: 0x005FA9D8 File Offset: 0x005F8BD8
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_Alphabetical";
			}
		}

		// Token: 0x0200072B RID: 1835
		public abstract class ByStat : IBestiarySortStep, IEntrySortStep<BestiaryEntry>, IComparer<BestiaryEntry>
		{
			// Token: 0x17000492 RID: 1170
			// (get) Token: 0x060039DA RID: 14810 RVA: 0x001EA4A7 File Offset: 0x001E86A7
			public bool HiddenFromSortOptions
			{
				get
				{
					return false;
				}
			}

			// Token: 0x060039DB RID: 14811 RVA: 0x005FA9EC File Offset: 0x005F8BEC
			public int Compare(BestiaryEntry x, BestiaryEntry y)
			{
				NPCStatsReportInfoElement npcstatsReportInfoElement = x.Info.FirstOrDefault((IBestiaryInfoElement element) => this.IsAStatsCardINeed(element)) as NPCStatsReportInfoElement;
				NPCStatsReportInfoElement npcstatsReportInfoElement2 = y.Info.FirstOrDefault((IBestiaryInfoElement element) => this.IsAStatsCardINeed(element)) as NPCStatsReportInfoElement;
				if (npcstatsReportInfoElement == null && npcstatsReportInfoElement2 != null)
				{
					return 1;
				}
				if (npcstatsReportInfoElement2 == null && npcstatsReportInfoElement != null)
				{
					return -1;
				}
				if (npcstatsReportInfoElement == null || npcstatsReportInfoElement2 == null)
				{
					return 0;
				}
				return this.Compare(npcstatsReportInfoElement, npcstatsReportInfoElement2);
			}

			// Token: 0x060039DC RID: 14812
			public abstract int Compare(NPCStatsReportInfoElement cardX, NPCStatsReportInfoElement cardY);

			// Token: 0x060039DD RID: 14813
			public abstract string GetDisplayNameKey();

			// Token: 0x060039DE RID: 14814 RVA: 0x005FAA53 File Offset: 0x005F8C53
			private bool IsAStatsCardINeed(IBestiaryInfoElement element)
			{
				return element is NPCStatsReportInfoElement;
			}
		}

		// Token: 0x0200072C RID: 1836
		public class ByAttack : SortingSteps.ByStat
		{
			// Token: 0x060039E2 RID: 14818 RVA: 0x005FAA69 File Offset: 0x005F8C69
			public override int Compare(NPCStatsReportInfoElement cardX, NPCStatsReportInfoElement cardY)
			{
				return cardY.Damage.CompareTo(cardX.Damage);
			}

			// Token: 0x060039E3 RID: 14819 RVA: 0x005FAA7C File Offset: 0x005F8C7C
			public override string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_Attack";
			}
		}

		// Token: 0x0200072D RID: 1837
		public class ByDefense : SortingSteps.ByStat
		{
			// Token: 0x060039E5 RID: 14821 RVA: 0x005FAA8B File Offset: 0x005F8C8B
			public override int Compare(NPCStatsReportInfoElement cardX, NPCStatsReportInfoElement cardY)
			{
				return cardY.Defense.CompareTo(cardX.Defense);
			}

			// Token: 0x060039E6 RID: 14822 RVA: 0x005FAA9E File Offset: 0x005F8C9E
			public override string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_Defense";
			}
		}

		// Token: 0x0200072E RID: 1838
		public class ByCoins : SortingSteps.ByStat
		{
			// Token: 0x060039E8 RID: 14824 RVA: 0x005FAAA5 File Offset: 0x005F8CA5
			public override int Compare(NPCStatsReportInfoElement cardX, NPCStatsReportInfoElement cardY)
			{
				return cardY.MonetaryValue.CompareTo(cardX.MonetaryValue);
			}

			// Token: 0x060039E9 RID: 14825 RVA: 0x005FAAB8 File Offset: 0x005F8CB8
			public override string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_Coins";
			}
		}

		// Token: 0x0200072F RID: 1839
		public class ByHP : SortingSteps.ByStat
		{
			// Token: 0x060039EB RID: 14827 RVA: 0x005FAABF File Offset: 0x005F8CBF
			public override int Compare(NPCStatsReportInfoElement cardX, NPCStatsReportInfoElement cardY)
			{
				return cardY.LifeMax.CompareTo(cardX.LifeMax);
			}

			// Token: 0x060039EC RID: 14828 RVA: 0x005FAAD2 File Offset: 0x005F8CD2
			public override string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_HitPoints";
			}
		}
	}
}
