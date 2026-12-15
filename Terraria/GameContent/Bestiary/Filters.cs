using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x0200071A RID: 1818
	public static class Filters
	{
		// Token: 0x0200071B RID: 1819
		public class BySearch : IBestiaryEntryFilter, IEntryFilter<BestiaryEntry>, ISearchFilter<BestiaryEntry>
		{
			// Token: 0x17000487 RID: 1159
			// (get) Token: 0x0600399B RID: 14747 RVA: 0x005FA42C File Offset: 0x005F862C
			public bool? ForcedDisplay
			{
				get
				{
					return new bool?(true);
				}
			}

			// Token: 0x0600399D RID: 14749 RVA: 0x005FA434 File Offset: 0x005F8634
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

			// Token: 0x0600399E RID: 14750 RVA: 0x005FA4A6 File Offset: 0x005F86A6
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.IfSearched";
			}

			// Token: 0x0600399F RID: 14751 RVA: 0x005EDEB9 File Offset: 0x005EC0B9
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Icon_Rank_Light", 1);
				return new UIImageFramed(asset, asset.Frame(1, 1, 0, 0, 0, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}

			// Token: 0x060039A0 RID: 14752 RVA: 0x005FA4AD File Offset: 0x005F86AD
			public void SetSearch(string searchText)
			{
				this._search = searchText;
			}

			// Token: 0x040066D4 RID: 26324
			private string _search;
		}

		// Token: 0x0200071C RID: 1820
		public class ByUnlockState : IBestiaryEntryFilter, IEntryFilter<BestiaryEntry>
		{
			// Token: 0x17000488 RID: 1160
			// (get) Token: 0x060039A1 RID: 14753 RVA: 0x005FA42C File Offset: 0x005F862C
			public bool? ForcedDisplay
			{
				get
				{
					return new bool?(true);
				}
			}

			// Token: 0x060039A2 RID: 14754 RVA: 0x005FA4B8 File Offset: 0x005F86B8
			public bool FitsFilter(BestiaryEntry entry)
			{
				BestiaryUICollectionInfo entryUICollectionInfo = entry.UIInfoProvider.GetEntryUICollectionInfo();
				return entry.Icon.GetUnlockState(entryUICollectionInfo);
			}

			// Token: 0x060039A3 RID: 14755 RVA: 0x005FA4DD File Offset: 0x005F86DD
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.IfUnlocked";
			}

			// Token: 0x060039A4 RID: 14756 RVA: 0x005FA4E4 File Offset: 0x005F86E4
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

		// Token: 0x0200071D RID: 1821
		public class ByRareCreature : IBestiaryEntryFilter, IEntryFilter<BestiaryEntry>
		{
			// Token: 0x17000489 RID: 1161
			// (get) Token: 0x060039A6 RID: 14758 RVA: 0x005FA520 File Offset: 0x005F8720
			public bool? ForcedDisplay
			{
				get
				{
					return null;
				}
			}

			// Token: 0x060039A7 RID: 14759 RVA: 0x005FA538 File Offset: 0x005F8738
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

			// Token: 0x060039A8 RID: 14760 RVA: 0x005FA571 File Offset: 0x005F8771
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.IsRare";
			}

			// Token: 0x060039A9 RID: 14761 RVA: 0x005EDEB9 File Offset: 0x005EC0B9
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

		// Token: 0x0200071E RID: 1822
		public class ByBoss : IBestiaryEntryFilter, IEntryFilter<BestiaryEntry>
		{
			// Token: 0x1700048A RID: 1162
			// (get) Token: 0x060039AB RID: 14763 RVA: 0x005FA578 File Offset: 0x005F8778
			public bool? ForcedDisplay
			{
				get
				{
					return null;
				}
			}

			// Token: 0x060039AC RID: 14764 RVA: 0x005FA590 File Offset: 0x005F8790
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

			// Token: 0x060039AD RID: 14765 RVA: 0x005FA5C9 File Offset: 0x005F87C9
			public string GetDisplayNameKey()
			{
				return "BestiaryInfo.IsBoss";
			}

			// Token: 0x060039AE RID: 14766 RVA: 0x005FA5D0 File Offset: 0x005F87D0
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

		// Token: 0x0200071F RID: 1823
		public class ByInfoElement : IBestiaryEntryFilter, IEntryFilter<BestiaryEntry>
		{
			// Token: 0x1700048B RID: 1163
			// (get) Token: 0x060039B0 RID: 14768 RVA: 0x005FA60C File Offset: 0x005F880C
			public bool? ForcedDisplay
			{
				get
				{
					return null;
				}
			}

			// Token: 0x060039B1 RID: 14769 RVA: 0x005FA622 File Offset: 0x005F8822
			public ByInfoElement(IBestiaryInfoElement element)
			{
				this._element = element;
			}

			// Token: 0x060039B2 RID: 14770 RVA: 0x005FA631 File Offset: 0x005F8831
			public bool FitsFilter(BestiaryEntry entry)
			{
				return entry.Info.Contains(this._element);
			}

			// Token: 0x060039B3 RID: 14771 RVA: 0x005FA644 File Offset: 0x005F8844
			public string GetDisplayNameKey()
			{
				IFilterInfoProvider filterInfoProvider = this._element as IFilterInfoProvider;
				if (filterInfoProvider == null)
				{
					return null;
				}
				return filterInfoProvider.GetDisplayNameKey();
			}

			// Token: 0x060039B4 RID: 14772 RVA: 0x005FA668 File Offset: 0x005F8868
			public UIElement GetImage()
			{
				IFilterInfoProvider filterInfoProvider = this._element as IFilterInfoProvider;
				if (filterInfoProvider == null)
				{
					return null;
				}
				return filterInfoProvider.GetFilterImage();
			}

			// Token: 0x040066D5 RID: 26325
			private IBestiaryInfoElement _element;
		}
	}
}
