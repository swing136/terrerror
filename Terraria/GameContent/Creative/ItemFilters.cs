using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.UI;

namespace Terraria.GameContent.Creative
{
	// Token: 0x020006D2 RID: 1746
	public static class ItemFilters
	{
		// Token: 0x040065EE RID: 26094
		private const int framesPerRow = 11;

		// Token: 0x040065EF RID: 26095
		private const int framesPerColumn = 1;

		// Token: 0x040065F0 RID: 26096
		private const int frameSizeOffsetX = -2;

		// Token: 0x040065F1 RID: 26097
		private const int frameSizeOffsetY = 0;

		// Token: 0x020006D3 RID: 1747
		public class BySearch : IItemEntryFilter, IEntryFilter<Item>, ISearchFilter<Item>
		{
			// Token: 0x060037E8 RID: 14312 RVA: 0x005EDE3C File Offset: 0x005EC03C
			public bool FitsFilter(Item entry)
			{
				if (this._search == null)
				{
					return true;
				}
				int num = 1;
				float knockBack = entry.knockBack;
				int stack = entry.stack;
				entry.stack = 1;
				Main.MouseText_DrawItemTooltip_GetLinesInfo(entry, ref this._unusedYoyoLogo, knockBack, ref num, this._toolTipLines, this._unusedColor);
				entry.stack = stack;
				for (int i = 0; i < num; i++)
				{
					if (this._toolTipLines[i].IndexOf(this._search, StringComparison.OrdinalIgnoreCase) != -1)
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x060037E9 RID: 14313 RVA: 0x005EDEB2 File Offset: 0x005EC0B2
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabSearch";
			}

			// Token: 0x060037EA RID: 14314 RVA: 0x005EDEB9 File Offset: 0x005EC0B9
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Icon_Rank_Light", 1);
				return new UIImageFramed(asset, asset.Frame(1, 1, 0, 0, 0, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}

			// Token: 0x060037EB RID: 14315 RVA: 0x005EDEF2 File Offset: 0x005EC0F2
			public void SetSearch(string searchText)
			{
				this._search = searchText;
			}

			// Token: 0x040065F2 RID: 26098
			private const int _tooltipMaxLines = 30;

			// Token: 0x040065F3 RID: 26099
			private string[] _toolTipLines = new string[30];

			// Token: 0x040065F4 RID: 26100
			private Color[] _unusedColor = new Color[30];

			// Token: 0x040065F5 RID: 26101
			private int _unusedYoyoLogo;

			// Token: 0x040065F6 RID: 26102
			private string _search;
		}

		// Token: 0x020006D4 RID: 1748
		public class BuildingBlock : IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x060037EC RID: 14316 RVA: 0x005EDEFB File Offset: 0x005EC0FB
			public bool FitsFilter(Item entry)
			{
				return entry.createWall != -1 || entry.tileWand != -1 || (entry.createTile != -1 && !Main.tileFrameImportant[entry.createTile]);
			}

			// Token: 0x060037ED RID: 14317 RVA: 0x005EDF2D File Offset: 0x005EC12D
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabBlocks";
			}

			// Token: 0x060037EE RID: 14318 RVA: 0x005EDF34 File Offset: 0x005EC134
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Creative/Infinite_Icons", 1);
				return new UIImageFramed(asset, asset.Frame(11, 1, 4, 0, 0, 0).OffsetSize(-2, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}
		}

		// Token: 0x020006D5 RID: 1749
		public class Furniture : IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x060037F0 RID: 14320 RVA: 0x005EDF84 File Offset: 0x005EC184
			public bool FitsFilter(Item entry)
			{
				int createTile = entry.createTile;
				return createTile != -1 && Main.tileFrameImportant[createTile];
			}

			// Token: 0x060037F1 RID: 14321 RVA: 0x005EDFAB File Offset: 0x005EC1AB
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabFurniture";
			}

			// Token: 0x060037F2 RID: 14322 RVA: 0x005EDFB4 File Offset: 0x005EC1B4
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Creative/Infinite_Icons", 1);
				return new UIImageFramed(asset, asset.Frame(11, 1, 7, 0, 0, 0).OffsetSize(-2, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}
		}

		// Token: 0x020006D6 RID: 1750
		public class Tools : IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x060037F4 RID: 14324 RVA: 0x005EE004 File Offset: 0x005EC204
			public bool FitsFilter(Item entry)
			{
				return entry.pick > 0 || entry.axe > 0 || entry.hammer > 0 || entry.fishingPole > 0 || entry.tileWand != -1 || this._itemIdsThatAreAccepted.Contains(entry.type);
			}

			// Token: 0x060037F5 RID: 14325 RVA: 0x005EE05E File Offset: 0x005EC25E
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabTools";
			}

			// Token: 0x060037F6 RID: 14326 RVA: 0x005EE068 File Offset: 0x005EC268
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Creative/Infinite_Icons", 1);
				return new UIImageFramed(asset, asset.Frame(11, 1, 6, 0, 0, 0).OffsetSize(-2, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}

			// Token: 0x040065F7 RID: 26103
			private HashSet<int> _itemIdsThatAreAccepted = new HashSet<int>
			{
				213,
				5295,
				509,
				850,
				851,
				3612,
				3625,
				3611,
				510,
				849,
				3620,
				1071,
				1543,
				1072,
				1544,
				1100,
				1545,
				50,
				3199,
				3124,
				5358,
				5359,
				5360,
				5361,
				5437,
				1326,
				5335,
				3384,
				4263,
				4819,
				4262,
				946,
				4707,
				205,
				206,
				207,
				1128,
				3031,
				4820,
				5302,
				5364,
				4460,
				4608,
				4872,
				3032,
				5303,
				5304,
				1991,
				4821,
				3183,
				779,
				5134,
				1299,
				4711,
				4049,
				114,
				5667,
				6174
			};
		}

		// Token: 0x020006D7 RID: 1751
		public class Weapon : IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x060037F8 RID: 14328 RVA: 0x005EE388 File Offset: 0x005EC588
			public bool FitsFilter(Item entry)
			{
				return entry.damage > 0;
			}

			// Token: 0x060037F9 RID: 14329 RVA: 0x005EE393 File Offset: 0x005EC593
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabWeapons";
			}

			// Token: 0x060037FA RID: 14330 RVA: 0x005EE39C File Offset: 0x005EC59C
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Creative/Infinite_Icons", 1);
				return new UIImageFramed(asset, asset.Frame(11, 1, 0, 0, 0, 0).OffsetSize(-2, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}
		}

		// Token: 0x020006D8 RID: 1752
		public abstract class AArmor
		{
			// Token: 0x060037FC RID: 14332 RVA: 0x005EE3E9 File Offset: 0x005EC5E9
			public bool IsAnArmorThatMatchesSocialState(Item entry, bool shouldBeSocial)
			{
				return (entry.bodySlot != -1 || entry.headSlot != -1 || entry.legSlot != -1) && entry.vanity == shouldBeSocial;
			}
		}

		// Token: 0x020006D9 RID: 1753
		public class Armor : ItemFilters.AArmor, IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x060037FE RID: 14334 RVA: 0x005EE419 File Offset: 0x005EC619
			public bool FitsFilter(Item entry)
			{
				return base.IsAnArmorThatMatchesSocialState(entry, false);
			}

			// Token: 0x060037FF RID: 14335 RVA: 0x005EE423 File Offset: 0x005EC623
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabArmor";
			}

			// Token: 0x06003800 RID: 14336 RVA: 0x005EE42C File Offset: 0x005EC62C
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Creative/Infinite_Icons", 1);
				return new UIImageFramed(asset, asset.Frame(11, 1, 2, 0, 0, 0).OffsetSize(-2, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}
		}

		// Token: 0x020006DA RID: 1754
		public class Vanity : ItemFilters.AArmor, IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x06003802 RID: 14338 RVA: 0x005EE481 File Offset: 0x005EC681
			public bool FitsFilter(Item entry)
			{
				return base.IsAnArmorThatMatchesSocialState(entry, true);
			}

			// Token: 0x06003803 RID: 14339 RVA: 0x005EE48B File Offset: 0x005EC68B
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabVanity";
			}

			// Token: 0x06003804 RID: 14340 RVA: 0x005EE494 File Offset: 0x005EC694
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Creative/Infinite_Icons", 1);
				return new UIImageFramed(asset, asset.Frame(11, 1, 8, 0, 0, 0).OffsetSize(-2, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}
		}

		// Token: 0x020006DB RID: 1755
		public abstract class AAccessories
		{
			// Token: 0x06003806 RID: 14342 RVA: 0x005EE4E4 File Offset: 0x005EC6E4
			public bool IsAnAccessoryOfType(Item entry, ItemFilters.AAccessories.AccessoriesCategory categoryType)
			{
				bool flag = ItemFilters.AAccessories.IsMiscEquipment(entry);
				return (flag && categoryType == ItemFilters.AAccessories.AccessoriesCategory.Misc) || (!flag && categoryType == ItemFilters.AAccessories.AccessoriesCategory.NonMisc && entry.accessory);
			}

			// Token: 0x06003807 RID: 14343 RVA: 0x005EE514 File Offset: 0x005EC714
			public static bool IsMiscEquipment(Item item)
			{
				return item.mountType != -1 || (item.buffType > 0 && Main.lightPet[item.buffType]) || (item.buffType > 0 && Main.vanityPet[item.buffType]) || Main.projHook[item.shoot];
			}

			// Token: 0x020006DC RID: 1756
			public enum AccessoriesCategory
			{
				// Token: 0x040065F9 RID: 26105
				Misc,
				// Token: 0x040065FA RID: 26106
				NonMisc
			}
		}

		// Token: 0x020006DD RID: 1757
		public class Accessories : ItemFilters.AAccessories, IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x06003809 RID: 14345 RVA: 0x005EE566 File Offset: 0x005EC766
			public bool FitsFilter(Item entry)
			{
				return base.IsAnAccessoryOfType(entry, ItemFilters.AAccessories.AccessoriesCategory.NonMisc);
			}

			// Token: 0x0600380A RID: 14346 RVA: 0x005EE570 File Offset: 0x005EC770
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabAccessories";
			}

			// Token: 0x0600380B RID: 14347 RVA: 0x005EE578 File Offset: 0x005EC778
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Creative/Infinite_Icons", 1);
				return new UIImageFramed(asset, asset.Frame(11, 1, 1, 0, 0, 0).OffsetSize(-2, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}
		}

		// Token: 0x020006DE RID: 1758
		public class MiscAccessories : ItemFilters.AAccessories, IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x0600380D RID: 14349 RVA: 0x005EE5CD File Offset: 0x005EC7CD
			public bool FitsFilter(Item entry)
			{
				return base.IsAnAccessoryOfType(entry, ItemFilters.AAccessories.AccessoriesCategory.Misc);
			}

			// Token: 0x0600380E RID: 14350 RVA: 0x005EE5D7 File Offset: 0x005EC7D7
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabAccessoriesMisc";
			}

			// Token: 0x0600380F RID: 14351 RVA: 0x005EE5E0 File Offset: 0x005EC7E0
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Creative/Infinite_Icons", 1);
				return new UIImageFramed(asset, asset.Frame(11, 1, 9, 0, 0, 0).OffsetSize(-2, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}
		}

		// Token: 0x020006DF RID: 1759
		public class Consumables : IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x06003811 RID: 14353 RVA: 0x005EE630 File Offset: 0x005EC830
			public bool FitsFilter(Item entry)
			{
				int type = entry.type;
				if (type == 267 || type == 1307)
				{
					return true;
				}
				bool flag = entry.createTile != -1 || entry.createWall != -1 || entry.tileWand != -1;
				return entry.consumable && !flag;
			}

			// Token: 0x06003812 RID: 14354 RVA: 0x005EE686 File Offset: 0x005EC886
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabConsumables";
			}

			// Token: 0x06003813 RID: 14355 RVA: 0x005EE690 File Offset: 0x005EC890
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Creative/Infinite_Icons", 1);
				return new UIImageFramed(asset, asset.Frame(11, 1, 3, 0, 0, 0).OffsetSize(-2, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}
		}

		// Token: 0x020006E0 RID: 1760
		public class GameplayItems : IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x06003815 RID: 14357 RVA: 0x005EE6DD File Offset: 0x005EC8DD
			public bool FitsFilter(Item entry)
			{
				return ItemID.Sets.SortingPriorityMiscImportants[entry.type] != -1;
			}

			// Token: 0x06003816 RID: 14358 RVA: 0x005EE6F1 File Offset: 0x005EC8F1
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabMisc";
			}

			// Token: 0x06003817 RID: 14359 RVA: 0x005EE6F8 File Offset: 0x005EC8F8
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Creative/Infinite_Icons", 1);
				return new UIImageFramed(asset, asset.Frame(11, 1, 5, 0, 0, 0).OffsetSize(-2, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}
		}

		// Token: 0x020006E1 RID: 1761
		public class MiscFallback : IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x06003819 RID: 14361 RVA: 0x005EE745 File Offset: 0x005EC945
			public MiscFallback(List<IItemEntryFilter> otherFiltersToCheckAgainst)
			{
				this.otherFiltersToCheckAgainst = otherFiltersToCheckAgainst;
			}

			// Token: 0x0600381A RID: 14362 RVA: 0x005EE764 File Offset: 0x005EC964
			public bool FitsFilter(Item entry)
			{
				bool? flag = this._fitsFilterByItemType[entry.type];
				if (flag == null)
				{
					bool?[] fitsFilterByItemType = this._fitsFilterByItemType;
					int type = entry.type;
					flag = new bool?(!this.otherFiltersToCheckAgainst.Any((IItemEntryFilter f) => f.FitsFilter(entry)));
					fitsFilterByItemType[type] = flag;
				}
				return flag.Value;
			}

			// Token: 0x0600381B RID: 14363 RVA: 0x005EE6F1 File Offset: 0x005EC8F1
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabMisc";
			}

			// Token: 0x0600381C RID: 14364 RVA: 0x005EE7E0 File Offset: 0x005EC9E0
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Creative/Infinite_Icons", 1);
				return new UIImageFramed(asset, asset.Frame(11, 1, 5, 0, 0, 0).OffsetSize(-2, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}

			// Token: 0x040065FB RID: 26107
			private readonly List<IItemEntryFilter> otherFiltersToCheckAgainst;

			// Token: 0x040065FC RID: 26108
			private bool?[] _fitsFilterByItemType = new bool?[(int)ItemID.Count];
		}

		// Token: 0x020006E3 RID: 1763
		public class Materials : IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x0600381F RID: 14367 RVA: 0x005EE83B File Offset: 0x005ECA3B
			public bool FitsFilter(Item entry)
			{
				return entry.material;
			}

			// Token: 0x06003820 RID: 14368 RVA: 0x005EE843 File Offset: 0x005ECA43
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabMaterials";
			}

			// Token: 0x06003821 RID: 14369 RVA: 0x005EE84C File Offset: 0x005ECA4C
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Creative/Infinite_Icons", 1);
				return new UIImageFramed(asset, asset.Frame(11, 1, 10, 0, 0, 0).OffsetSize(-2, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}
		}
	}
}
