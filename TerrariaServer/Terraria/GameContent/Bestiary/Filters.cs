using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x0200099B RID: 2459
	public static class Filters
	{
		// Token: 0x0200099C RID: 2460
		public class BySearch : IBestiaryEntryFilter, IEntryFilter<BestiaryEntry>, ISearchFilter<BestiaryEntry>
		{
			// Token: 0x1700056E RID: 1390
			// (get) Token: 0x06004B15 RID: 19221 RVA: 0x006BA4BC File Offset: 0x006B86BC
			public bool? ForcedDisplay
			{
				get
				{
					return new bool?(true);
				}
			}

			// Token: 0x06004B17 RID: 19223 RVA: 0x006BA4C4 File Offset: 0x006B86C4
			public bool FitsFilter(BestiaryEntry entry)
			{
				if (this._search == null)
				{
					return true;
				}
				BestiaryUICollectionInfo entryUICollectionInfo = entry.UIInfoProvider.GetEntryUICollectionInfo();
				for (int i = 0; i < entry.Info.Count; i++)
				{
					IProvideSearchFilterString provideSearchFilterString = entry.Info[i] as IProvideSearchFilterString;
					if (provideSearchFilterString != null)
					{
						string searchString = provideSearchFilterString.GetSearchString(ref entryUICollectionInfo);
						if (searchString != null && searchString.ToLower().IndexOf(this._search, StringComparison.OrdinalIgnoreCase) != -1)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06004B18 RID: 19224 RVA: 0x006BA536 File Offset: 0x006B8736
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.IfSearched";
			}

			// Token: 0x06004B19 RID: 19225 RVA: 0x0069F5B9 File Offset: 0x0069D7B9
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Icon_Rank_Light", 1);
				return new UIImageFramed(asset, asset.Frame(1, 1, 0, 0, 0, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}

			// Token: 0x06004B1A RID: 19226 RVA: 0x006BA53D File Offset: 0x006B873D
			public void SetSearch(string searchText)
			{
				this._search = searchText;
			}

			// Token: 0x040073D6 RID: 29654
			private string _search;
		}

		// Token: 0x0200099D RID: 2461
		public class ByUnlockState : IBestiaryEntryFilter, IEntryFilter<BestiaryEntry>
		{
			// Token: 0x1700056F RID: 1391
			// (get) Token: 0x06004B1B RID: 19227 RVA: 0x006BA4BC File Offset: 0x006B86BC
			public bool? ForcedDisplay
			{
				get
				{
					return new bool?(true);
				}
			}

			// Token: 0x06004B1C RID: 19228 RVA: 0x006BA548 File Offset: 0x006B8748
			public bool FitsFilter(BestiaryEntry entry)
			{
				BestiaryUICollectionInfo entryUICollectionInfo = entry.UIInfoProvider.GetEntryUICollectionInfo();
				return entry.Icon.GetUnlockState(entryUICollectionInfo);
			}

			// Token: 0x06004B1D RID: 19229 RVA: 0x006BA56D File Offset: 0x006B876D
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.IfUnlocked";
			}

			// Token: 0x06004B1E RID: 19230 RVA: 0x006BA574 File Offset: 0x006B8774
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Icon_Tags_Shadow", 1);
				return new UIImageFramed(asset, asset.Frame(16, 5, 14, 3, 0, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}
		}

		// Token: 0x0200099E RID: 2462
		public class ByRareCreature : IBestiaryEntryFilter, IEntryFilter<BestiaryEntry>
		{
			// Token: 0x17000570 RID: 1392
			// (get) Token: 0x06004B20 RID: 19232 RVA: 0x006BA5B0 File Offset: 0x006B87B0
			public bool? ForcedDisplay
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06004B21 RID: 19233 RVA: 0x006BA5C8 File Offset: 0x006B87C8
			public bool FitsFilter(BestiaryEntry entry)
			{
				for (int i = 0; i < entry.Info.Count; i++)
				{
					if (entry.Info[i] is RareSpawnBestiaryInfoElement)
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x06004B22 RID: 19234 RVA: 0x006BA601 File Offset: 0x006B8801
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.IsRare";
			}

			// Token: 0x06004B23 RID: 19235 RVA: 0x0069F5B9 File Offset: 0x0069D7B9
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Icon_Rank_Light", 1);
				return new UIImageFramed(asset, asset.Frame(1, 1, 0, 0, 0, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}
		}

		// Token: 0x0200099F RID: 2463
		public class ByBoss : IBestiaryEntryFilter, IEntryFilter<BestiaryEntry>
		{
			// Token: 0x17000571 RID: 1393
			// (get) Token: 0x06004B25 RID: 19237 RVA: 0x006BA608 File Offset: 0x006B8808
			public bool? ForcedDisplay
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06004B26 RID: 19238 RVA: 0x006BA620 File Offset: 0x006B8820
			public bool FitsFilter(BestiaryEntry entry)
			{
				for (int i = 0; i < entry.Info.Count; i++)
				{
					if (entry.Info[i] is BossBestiaryInfoElement)
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x06004B27 RID: 19239 RVA: 0x006BA659 File Offset: 0x006B8859
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.IsBoss";
			}

			// Token: 0x06004B28 RID: 19240 RVA: 0x006BA660 File Offset: 0x006B8860
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Icon_Tags_Shadow", 1);
				return new UIImageFramed(asset, asset.Frame(16, 5, 15, 3, 0, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}
		}

		// Token: 0x020009A0 RID: 2464
		public class ByInfoElement : IBestiaryEntryFilter, IEntryFilter<BestiaryEntry>
		{
			// Token: 0x17000572 RID: 1394
			// (get) Token: 0x06004B2A RID: 19242 RVA: 0x006BA69C File Offset: 0x006B889C
			public bool? ForcedDisplay
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06004B2B RID: 19243 RVA: 0x006BA6B2 File Offset: 0x006B88B2
			public ByInfoElement(IBestiaryInfoElement element)
			{
				this._element = element;
			}

			// Token: 0x06004B2C RID: 19244 RVA: 0x006BA6C1 File Offset: 0x006B88C1
			public bool FitsFilter(BestiaryEntry entry)
			{
				return entry.Info.Contains(this._element);
			}

			// Token: 0x06004B2D RID: 19245 RVA: 0x006BA6D4 File Offset: 0x006B88D4
			public string GetDisplayNameKey()
			{
				IFilterInfoProvider filterInfoProvider = this._element as IFilterInfoProvider;
				if (filterInfoProvider == null)
				{
					return null;
				}
				return filterInfoProvider.GetDisplayNameKey();
			}

			// Token: 0x06004B2E RID: 19246 RVA: 0x006BA6F8 File Offset: 0x006B88F8
			public UIElement GetImage()
			{
				IFilterInfoProvider filterInfoProvider = this._element as IFilterInfoProvider;
				if (filterInfoProvider == null)
				{
					return null;
				}
				return filterInfoProvider.GetFilterImage();
			}

			// Token: 0x040073D7 RID: 29655
			private IBestiaryInfoElement _element;
		}
	}
}
