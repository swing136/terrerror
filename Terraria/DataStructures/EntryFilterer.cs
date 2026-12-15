using System;
using System.Collections.Generic;
using Terraria.Localization;

namespace Terraria.DataStructures
{
	// Token: 0x02000A85 RID: 2693
	public class EntryFilterer<T, U> where T : new() where U : IEntryFilter<T>
	{
		// Token: 0x06004F57 RID: 20311 RVA: 0x006D5AFD File Offset: 0x006D3CFD
		public EntryFilterer()
		{
			this.AvailableFilters = new List<U>();
			this.ActiveFilters = new List<U>();
			this.AlwaysActiveFilters = new List<U>();
		}

		// Token: 0x06004F58 RID: 20312 RVA: 0x006D5B26 File Offset: 0x006D3D26
		public void AddFilters(List<U> filters)
		{
			this.AvailableFilters.AddRange(filters);
		}

		// Token: 0x06004F59 RID: 20313 RVA: 0x006D5B34 File Offset: 0x006D3D34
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

		// Token: 0x06004F5A RID: 20314 RVA: 0x006D5BD4 File Offset: 0x006D3DD4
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

		// Token: 0x06004F5B RID: 20315 RVA: 0x006D5C18 File Offset: 0x006D3E18
		public bool IsFilterActive(int filterIndex)
		{
			if (!this.AvailableFilters.IndexInRange(filterIndex))
			{
				return false;
			}
			U item = this.AvailableFilters[filterIndex];
			return this.ActiveFilters.Contains(item);
		}

		// Token: 0x06004F5C RID: 20316 RVA: 0x006D5C4E File Offset: 0x006D3E4E
		public void SetSearchFilterObject<Z>(Z searchFilter) where Z : ISearchFilter<T>, U
		{
			this._searchFilterFromConstructor = searchFilter;
		}

		// Token: 0x06004F5D RID: 20317 RVA: 0x006D5C5C File Offset: 0x006D3E5C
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

		// Token: 0x06004F5E RID: 20318 RVA: 0x006D5C88 File Offset: 0x006D3E88
		public string GetDisplayName()
		{
			object obj = new
			{
				this.ActiveFilters.Count
			};
			return Language.GetTextValueWith("BestiaryInfo.Filters", obj);
		}

		// Token: 0x0400769C RID: 30364
		public List<U> AvailableFilters;

		// Token: 0x0400769D RID: 30365
		public List<U> ActiveFilters;

		// Token: 0x0400769E RID: 30366
		public List<U> AlwaysActiveFilters;

		// Token: 0x0400769F RID: 30367
		private ISearchFilter<T> _searchFilter;

		// Token: 0x040076A0 RID: 30368
		private ISearchFilter<T> _searchFilterFromConstructor;
	}
}
