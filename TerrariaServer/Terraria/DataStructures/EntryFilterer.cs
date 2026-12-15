using System;
using System.Collections.Generic;
using Terraria.Localization;

namespace Terraria.DataStructures
{
	// Token: 0x02000A77 RID: 2679
	public class EntryFilterer<T, U> where T : new() where U : IEntryFilter<T>
	{
		// Token: 0x06004EF6 RID: 20214 RVA: 0x006D2B69 File Offset: 0x006D0D69
		public EntryFilterer()
		{
			this.AvailableFilters = new List<U>();
			this.ActiveFilters = new List<U>();
			this.AlwaysActiveFilters = new List<U>();
		}

		// Token: 0x06004EF7 RID: 20215 RVA: 0x006D2B92 File Offset: 0x006D0D92
		public void AddFilters(List<U> filters)
		{
			this.AvailableFilters.AddRange(filters);
		}

		// Token: 0x06004EF8 RID: 20216 RVA: 0x006D2BA0 File Offset: 0x006D0DA0
		public bool FitsFilter(T entry)
		{
			if (this._searchFilter != null && !this._searchFilter.FitsFilter(entry))
			{
				return false;
			}
			for (int i = 0; i < this.AlwaysActiveFilters.Count; i++)
			{
				U u = this.AlwaysActiveFilters[i];
				if (!u.FitsFilter(entry))
				{
					return false;
				}
			}
			if (this.ActiveFilters.Count == 0)
			{
				return true;
			}
			for (int j = 0; j < this.ActiveFilters.Count; j++)
			{
				U u = this.ActiveFilters[j];
				if (u.FitsFilter(entry))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06004EF9 RID: 20217 RVA: 0x006D2C40 File Offset: 0x006D0E40
		public void ToggleFilter(int filterIndex)
		{
			U item = this.AvailableFilters[filterIndex];
			if (this.ActiveFilters.Contains(item))
			{
				this.ActiveFilters.Remove(item);
				return;
			}
			this.ActiveFilters.Add(item);
		}

		// Token: 0x06004EFA RID: 20218 RVA: 0x006D2C84 File Offset: 0x006D0E84
		public bool IsFilterActive(int filterIndex)
		{
			if (!this.AvailableFilters.IndexInRange(filterIndex))
			{
				return false;
			}
			U item = this.AvailableFilters[filterIndex];
			return this.ActiveFilters.Contains(item);
		}

		// Token: 0x06004EFB RID: 20219 RVA: 0x006D2CBA File Offset: 0x006D0EBA
		public void SetSearchFilterObject<Z>(Z searchFilter) where Z : ISearchFilter<T>, U
		{
			this._searchFilterFromConstructor = searchFilter;
		}

		// Token: 0x06004EFC RID: 20220 RVA: 0x006D2CC8 File Offset: 0x006D0EC8
		public void SetSearchFilter(string searchFilter)
		{
			if (string.IsNullOrWhiteSpace(searchFilter))
			{
				this._searchFilter = null;
				return;
			}
			this._searchFilter = this._searchFilterFromConstructor;
			this._searchFilter.SetSearch(searchFilter);
		}

		// Token: 0x06004EFD RID: 20221 RVA: 0x006D2CF4 File Offset: 0x006D0EF4
		public string GetDisplayName()
		{
			object obj = new
			{
				this.ActiveFilters.Count
			};
			return Language.GetTextValueWith("BestiaryInfo.Filters", obj);
		}

		// Token: 0x04007666 RID: 30310
		public List<U> AvailableFilters;

		// Token: 0x04007667 RID: 30311
		public List<U> ActiveFilters;

		// Token: 0x04007668 RID: 30312
		public List<U> AlwaysActiveFilters;

		// Token: 0x04007669 RID: 30313
		private ISearchFilter<T> _searchFilter;

		// Token: 0x0400766A RID: 30314
		private ISearchFilter<T> _searchFilterFromConstructor;
	}
}
