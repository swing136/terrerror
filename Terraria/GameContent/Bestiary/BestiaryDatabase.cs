using System;
using System.Collections.Generic;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x0200070B RID: 1803
	public class BestiaryDatabase
	{
		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x0600395F RID: 14687 RVA: 0x005F14D9 File Offset: 0x005EF6D9
		public List<BestiaryEntry> Entries
		{
			get
			{
				return this._entries;
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06003960 RID: 14688 RVA: 0x005F14E1 File Offset: 0x005EF6E1
		public List<IBestiaryEntryFilter> Filters
		{
			get
			{
				return this._filters;
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06003961 RID: 14689 RVA: 0x005F14E9 File Offset: 0x005EF6E9
		public List<IBestiarySortStep> SortSteps
		{
			get
			{
				return this._sortSteps;
			}
		}

		// Token: 0x06003962 RID: 14690 RVA: 0x005F14F4 File Offset: 0x005EF6F4
		public BestiaryEntry Register(BestiaryEntry entry)
		{
			this._entries.Add(entry);
			for (int i = 0; i < entry.Info.Count; i++)
			{
				NPCNetIdBestiaryInfoElement npcnetIdBestiaryInfoElement = entry.Info[i] as NPCNetIdBestiaryInfoElement;
				if (npcnetIdBestiaryInfoElement != null)
				{
					this._byNpcId[npcnetIdBestiaryInfoElement.NetId] = entry;
				}
			}
			return entry;
		}

		// Token: 0x06003963 RID: 14691 RVA: 0x005F154B File Offset: 0x005EF74B
		public IBestiaryEntryFilter Register(IBestiaryEntryFilter filter)
		{
			this._filters.Add(filter);
			return filter;
		}

		// Token: 0x06003964 RID: 14692 RVA: 0x005F155A File Offset: 0x005EF75A
		public IBestiarySortStep Register(IBestiarySortStep sortStep)
		{
			this._sortSteps.Add(sortStep);
			return sortStep;
		}

		// Token: 0x06003965 RID: 14693 RVA: 0x005F156C File Offset: 0x005EF76C
		public BestiaryEntry FindEntryByNPCID(int npcNetId)
		{
			BestiaryEntry result;
			if (this._byNpcId.TryGetValue(npcNetId, out result))
			{
				return result;
			}
			this._trashEntry.Info.Clear();
			return this._trashEntry;
		}

		// Token: 0x06003966 RID: 14694 RVA: 0x005F15A4 File Offset: 0x005EF7A4
		public void Merge(ItemDropDatabase dropsDatabase)
		{
			for (int i = -65; i < (int)NPCID.Count; i++)
			{
				this.ExtractDropsForNPC(dropsDatabase, i);
			}
		}

		// Token: 0x06003967 RID: 14695 RVA: 0x005F15CC File Offset: 0x005EF7CC
		private void ExtractDropsForNPC(ItemDropDatabase dropsDatabase, int npcId)
		{
			BestiaryEntry bestiaryEntry = this.FindEntryByNPCID(npcId);
			if (bestiaryEntry == null)
			{
				return;
			}
			List<IItemDropRule> rulesForNPCID = dropsDatabase.GetRulesForNPCID(npcId, false);
			List<DropRateInfo> list = new List<DropRateInfo>();
			DropRateInfoChainFeed ratesInfo = new DropRateInfoChainFeed(1f);
			foreach (IItemDropRule itemDropRule in rulesForNPCID)
			{
				itemDropRule.ReportDroprates(list, ratesInfo);
			}
			foreach (DropRateInfo info in list)
			{
				bestiaryEntry.Info.Add(new ItemDropBestiaryInfoElement(info));
			}
		}

		// Token: 0x06003968 RID: 14696 RVA: 0x005F1688 File Offset: 0x005EF888
		public void ApplyPass(BestiaryDatabase.BestiaryEntriesPass pass)
		{
			for (int i = 0; i < this._entries.Count; i++)
			{
				pass(this._entries[i]);
			}
		}

		// Token: 0x0400663D RID: 26173
		private List<BestiaryEntry> _entries = new List<BestiaryEntry>();

		// Token: 0x0400663E RID: 26174
		private List<IBestiaryEntryFilter> _filters = new List<IBestiaryEntryFilter>();

		// Token: 0x0400663F RID: 26175
		private List<IBestiarySortStep> _sortSteps = new List<IBestiarySortStep>();

		// Token: 0x04006640 RID: 26176
		private Dictionary<int, BestiaryEntry> _byNpcId = new Dictionary<int, BestiaryEntry>();

		// Token: 0x04006641 RID: 26177
		private BestiaryEntry _trashEntry = new BestiaryEntry();

		// Token: 0x0200070C RID: 1804
		// (Invoke) Token: 0x0600396B RID: 14699
		public delegate void BestiaryEntriesPass(BestiaryEntry entry);
	}
}
