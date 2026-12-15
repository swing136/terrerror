using System;
using System.Collections.Generic;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x0200098C RID: 2444
	public class BestiaryDatabase
	{
		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06004AD9 RID: 19161 RVA: 0x006B156B File Offset: 0x006AF76B
		public List<BestiaryEntry> Entries
		{
			get
			{
				return this._entries;
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06004ADA RID: 19162 RVA: 0x006B1573 File Offset: 0x006AF773
		public List<IBestiaryEntryFilter> Filters
		{
			get
			{
				return this._filters;
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06004ADB RID: 19163 RVA: 0x006B157B File Offset: 0x006AF77B
		public List<IBestiarySortStep> SortSteps
		{
			get
			{
				return this._sortSteps;
			}
		}

		// Token: 0x06004ADC RID: 19164 RVA: 0x006B1584 File Offset: 0x006AF784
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

		// Token: 0x06004ADD RID: 19165 RVA: 0x006B15DB File Offset: 0x006AF7DB
		public IBestiaryEntryFilter Register(IBestiaryEntryFilter filter)
		{
			this._filters.Add(filter);
			return filter;
		}

		// Token: 0x06004ADE RID: 19166 RVA: 0x006B15EA File Offset: 0x006AF7EA
		public IBestiarySortStep Register(IBestiarySortStep sortStep)
		{
			this._sortSteps.Add(sortStep);
			return sortStep;
		}

		// Token: 0x06004ADF RID: 19167 RVA: 0x006B15FC File Offset: 0x006AF7FC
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

		// Token: 0x06004AE0 RID: 19168 RVA: 0x006B1634 File Offset: 0x006AF834
		public void Merge(ItemDropDatabase dropsDatabase)
		{
			for (int i = -65; i < (int)NPCID.Count; i++)
			{
				this.ExtractDropsForNPC(dropsDatabase, i);
			}
		}

		// Token: 0x06004AE1 RID: 19169 RVA: 0x006B165C File Offset: 0x006AF85C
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

		// Token: 0x06004AE2 RID: 19170 RVA: 0x006B1718 File Offset: 0x006AF918
		public void ApplyPass(BestiaryDatabase.BestiaryEntriesPass pass)
		{
			for (int i = 0; i < this._entries.Count; i++)
			{
				pass(this._entries[i]);
			}
		}

		// Token: 0x0400733F RID: 29503
		private List<BestiaryEntry> _entries = new List<BestiaryEntry>();

		// Token: 0x04007340 RID: 29504
		private List<IBestiaryEntryFilter> _filters = new List<IBestiaryEntryFilter>();

		// Token: 0x04007341 RID: 29505
		private List<IBestiarySortStep> _sortSteps = new List<IBestiarySortStep>();

		// Token: 0x04007342 RID: 29506
		private Dictionary<int, BestiaryEntry> _byNpcId = new Dictionary<int, BestiaryEntry>();

		// Token: 0x04007343 RID: 29507
		private BestiaryEntry _trashEntry = new BestiaryEntry();

		// Token: 0x0200098D RID: 2445
		// (Invoke) Token: 0x06004AE5 RID: 19173
		public delegate void BestiaryEntriesPass(BestiaryEntry entry);
	}
}
