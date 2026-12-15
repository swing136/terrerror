using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009A2 RID: 2466
	public static class SortingSteps
	{
		// Token: 0x020009A3 RID: 2467
		public class ByNetId : IBestiarySortStep, IEntrySortStep<BestiaryEntry>, IComparer<BestiaryEntry>
		{
			// Token: 0x17000574 RID: 1396
			// (get) Token: 0x06004B30 RID: 19248 RVA: 0x0012871C File Offset: 0x0012691C
			public bool HiddenFromSortOptions
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06004B31 RID: 19249 RVA: 0x006BA71C File Offset: 0x006B891C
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

			// Token: 0x06004B32 RID: 19250 RVA: 0x006BA7B5 File Offset: 0x006B89B5
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_ID";
			}
		}

		// Token: 0x020009A5 RID: 2469
		public class ByUnlockState : IBestiarySortStep, IEntrySortStep<BestiaryEntry>, IComparer<BestiaryEntry>
		{
			// Token: 0x17000575 RID: 1397
			// (get) Token: 0x06004B38 RID: 19256 RVA: 0x0012871C File Offset: 0x0012691C
			public bool HiddenFromSortOptions
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06004B39 RID: 19257 RVA: 0x006BA7D4 File Offset: 0x006B89D4
			public int Compare(BestiaryEntry x, BestiaryEntry y)
			{
				BestiaryUICollectionInfo entryUICollectionInfo = x.UIInfoProvider.GetEntryUICollectionInfo();
				BestiaryUICollectionInfo entryUICollectionInfo2 = y.UIInfoProvider.GetEntryUICollectionInfo();
				return y.Icon.GetUnlockState(entryUICollectionInfo2).CompareTo(x.Icon.GetUnlockState(entryUICollectionInfo));
			}

			// Token: 0x06004B3A RID: 19258 RVA: 0x006BA819 File Offset: 0x006B8A19
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_Unlocks";
			}
		}

		// Token: 0x020009A6 RID: 2470
		public class ByBestiarySortingId : IBestiarySortStep, IEntrySortStep<BestiaryEntry>, IComparer<BestiaryEntry>
		{
			// Token: 0x17000576 RID: 1398
			// (get) Token: 0x06004B3C RID: 19260 RVA: 0x001D13AB File Offset: 0x001CF5AB
			public bool HiddenFromSortOptions
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06004B3D RID: 19261 RVA: 0x006BA820 File Offset: 0x006B8A20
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

			// Token: 0x06004B3E RID: 19262 RVA: 0x006BA8CF File Offset: 0x006B8ACF
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_BestiaryID";
			}
		}

		// Token: 0x020009A8 RID: 2472
		public class ByBestiaryRarity : IBestiarySortStep, IEntrySortStep<BestiaryEntry>, IComparer<BestiaryEntry>
		{
			// Token: 0x17000577 RID: 1399
			// (get) Token: 0x06004B44 RID: 19268 RVA: 0x001D13AB File Offset: 0x001CF5AB
			public bool HiddenFromSortOptions
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06004B45 RID: 19269 RVA: 0x006BA8E4 File Offset: 0x006B8AE4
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

			// Token: 0x06004B46 RID: 19270 RVA: 0x006BA993 File Offset: 0x006B8B93
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_Rarity";
			}
		}

		// Token: 0x020009AA RID: 2474
		public class Alphabetical : IBestiarySortStep, IEntrySortStep<BestiaryEntry>, IComparer<BestiaryEntry>
		{
			// Token: 0x17000578 RID: 1400
			// (get) Token: 0x06004B4C RID: 19276 RVA: 0x001D13AB File Offset: 0x001CF5AB
			public bool HiddenFromSortOptions
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06004B4D RID: 19277 RVA: 0x006BA9A8 File Offset: 0x006B8BA8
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

			// Token: 0x06004B4E RID: 19278 RVA: 0x006BAA68 File Offset: 0x006B8C68
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_Alphabetical";
			}
		}

		// Token: 0x020009AC RID: 2476
		public abstract class ByStat : IBestiarySortStep, IEntrySortStep<BestiaryEntry>, IComparer<BestiaryEntry>
		{
			// Token: 0x17000579 RID: 1401
			// (get) Token: 0x06004B54 RID: 19284 RVA: 0x001D13AB File Offset: 0x001CF5AB
			public bool HiddenFromSortOptions
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06004B55 RID: 19285 RVA: 0x006BAA7C File Offset: 0x006B8C7C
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

			// Token: 0x06004B56 RID: 19286
			public abstract int Compare(NPCStatsReportInfoElement cardX, NPCStatsReportInfoElement cardY);

			// Token: 0x06004B57 RID: 19287
			public abstract string GetDisplayNameKey();

			// Token: 0x06004B58 RID: 19288 RVA: 0x006BAAE3 File Offset: 0x006B8CE3
			private bool IsAStatsCardINeed(IBestiaryInfoElement element)
			{
				return element is NPCStatsReportInfoElement;
			}
		}

		// Token: 0x020009AD RID: 2477
		public class ByAttack : SortingSteps.ByStat
		{
			// Token: 0x06004B5C RID: 19292 RVA: 0x006BAAF9 File Offset: 0x006B8CF9
			public override int Compare(NPCStatsReportInfoElement cardX, NPCStatsReportInfoElement cardY)
			{
				return cardY.Damage.CompareTo(cardX.Damage);
			}

			// Token: 0x06004B5D RID: 19293 RVA: 0x006BAB0C File Offset: 0x006B8D0C
			public override string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_Attack";
			}
		}

		// Token: 0x020009AE RID: 2478
		public class ByDefense : SortingSteps.ByStat
		{
			// Token: 0x06004B5F RID: 19295 RVA: 0x006BAB1B File Offset: 0x006B8D1B
			public override int Compare(NPCStatsReportInfoElement cardX, NPCStatsReportInfoElement cardY)
			{
				return cardY.Defense.CompareTo(cardX.Defense);
			}

			// Token: 0x06004B60 RID: 19296 RVA: 0x006BAB2E File Offset: 0x006B8D2E
			public override string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_Defense";
			}
		}

		// Token: 0x020009AF RID: 2479
		public class ByCoins : SortingSteps.ByStat
		{
			// Token: 0x06004B62 RID: 19298 RVA: 0x006BAB35 File Offset: 0x006B8D35
			public override int Compare(NPCStatsReportInfoElement cardX, NPCStatsReportInfoElement cardY)
			{
				return cardY.MonetaryValue.CompareTo(cardX.MonetaryValue);
			}

			// Token: 0x06004B63 RID: 19299 RVA: 0x006BAB48 File Offset: 0x006B8D48
			public override string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_Coins";
			}
		}

		// Token: 0x020009B0 RID: 2480
		public class ByHP : SortingSteps.ByStat
		{
			// Token: 0x06004B65 RID: 19301 RVA: 0x006BAB4F File Offset: 0x006B8D4F
			public override int Compare(NPCStatsReportInfoElement cardX, NPCStatsReportInfoElement cardY)
			{
				return cardY.LifeMax.CompareTo(cardX.LifeMax);
			}

			// Token: 0x06004B66 RID: 19302 RVA: 0x006BAB62 File Offset: 0x006B8D62
			public override string GetDisplayNameKey()
			{
				return "BestiaryInfo.Sort_HitPoints";
			}
		}
	}
}
