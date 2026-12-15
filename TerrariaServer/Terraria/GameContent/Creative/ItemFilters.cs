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
	// Token: 0x0200091A RID: 2330
	public static class ItemFilters
	{
		// Token: 0x04007262 RID: 29282
		private const int framesPerRow = 11;

		// Token: 0x04007263 RID: 29283
		private const int framesPerColumn = 1;

		// Token: 0x04007264 RID: 29284
		private const int frameSizeOffsetX = -2;

		// Token: 0x04007265 RID: 29285
		private const int frameSizeOffsetY = 0;

		// Token: 0x0200091B RID: 2331
		public class BySearch : IItemEntryFilter, IEntryFilter<Item>, ISearchFilter<Item>
		{
			// Token: 0x0600483B RID: 18491 RVA: 0x0069F53C File Offset: 0x0069D73C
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

			// Token: 0x0600483C RID: 18492 RVA: 0x0069F5B2 File Offset: 0x0069D7B2
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabSearch";
			}

			// Token: 0x0600483D RID: 18493 RVA: 0x0069F5B9 File Offset: 0x0069D7B9
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Icon_Rank_Light", 1);
				return new UIImageFramed(asset, asset.Frame(1, 1, 0, 0, 0, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}

			// Token: 0x0600483E RID: 18494 RVA: 0x0069F5F2 File Offset: 0x0069D7F2
			public void SetSearch(string searchText)
			{
				this._search = searchText;
			}

			// Token: 0x04007266 RID: 29286
			private const int _tooltipMaxLines = 30;

			// Token: 0x04007267 RID: 29287
			private string[] _toolTipLines = new string[30];

			// Token: 0x04007268 RID: 29288
			private Color[] _unusedColor = new Color[30];

			// Token: 0x04007269 RID: 29289
			private int _unusedYoyoLogo;

			// Token: 0x0400726A RID: 29290
			private string _search;
		}

		// Token: 0x0200091C RID: 2332
		public class BuildingBlock : IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x0600483F RID: 18495 RVA: 0x0069F5FB File Offset: 0x0069D7FB
			public bool FitsFilter(Item entry)
			{
				return entry.createWall != -1 || entry.tileWand != -1 || (entry.createTile != -1 && !Main.tileFrameImportant[entry.createTile]);
			}

			// Token: 0x06004840 RID: 18496 RVA: 0x0069F62D File Offset: 0x0069D82D
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabBlocks";
			}

			// Token: 0x06004841 RID: 18497 RVA: 0x0069F634 File Offset: 0x0069D834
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

		// Token: 0x0200091D RID: 2333
		public class Furniture : IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x06004843 RID: 18499 RVA: 0x0069F684 File Offset: 0x0069D884
			public bool FitsFilter(Item entry)
			{
				int createTile = entry.createTile;
				return createTile != -1 && Main.tileFrameImportant[createTile];
			}

			// Token: 0x06004844 RID: 18500 RVA: 0x0069F6AB File Offset: 0x0069D8AB
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabFurniture";
			}

			// Token: 0x06004845 RID: 18501 RVA: 0x0069F6B4 File Offset: 0x0069D8B4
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

		// Token: 0x0200091E RID: 2334
		public class Tools : IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x06004847 RID: 18503 RVA: 0x0069F704 File Offset: 0x0069D904
			public bool FitsFilter(Item entry)
			{
				return entry.pick > 0 || entry.axe > 0 || entry.hammer > 0 || entry.fishingPole > 0 || entry.tileWand != -1 || this._itemIdsThatAreAccepted.Contains(entry.type);
			}

			// Token: 0x06004848 RID: 18504 RVA: 0x0069F75E File Offset: 0x0069D95E
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabTools";
			}

			// Token: 0x06004849 RID: 18505 RVA: 0x0069F768 File Offset: 0x0069D968
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Creative/Infinite_Icons", 1);
				return new UIImageFramed(asset, asset.Frame(11, 1, 6, 0, 0, 0).OffsetSize(-2, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}

			// Token: 0x0400726B RID: 29291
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

		// Token: 0x0200091F RID: 2335
		public class Weapon : IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x0600484B RID: 18507 RVA: 0x0069FA88 File Offset: 0x0069DC88
			public bool FitsFilter(Item entry)
			{
				return entry.damage > 0;
			}

			// Token: 0x0600484C RID: 18508 RVA: 0x0069FA93 File Offset: 0x0069DC93
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabWeapons";
			}

			// Token: 0x0600484D RID: 18509 RVA: 0x0069FA9C File Offset: 0x0069DC9C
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

		// Token: 0x02000920 RID: 2336
		public abstract class AArmor
		{
			// Token: 0x0600484F RID: 18511 RVA: 0x0069FAE9 File Offset: 0x0069DCE9
			public bool IsAnArmorThatMatchesSocialState(Item entry, bool shouldBeSocial)
			{
				return (entry.bodySlot != -1 || entry.headSlot != -1 || entry.legSlot != -1) && entry.vanity == shouldBeSocial;
			}
		}

		// Token: 0x02000921 RID: 2337
		public class Armor : ItemFilters.AArmor, IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x06004851 RID: 18513 RVA: 0x0069FB19 File Offset: 0x0069DD19
			public bool FitsFilter(Item entry)
			{
				return base.IsAnArmorThatMatchesSocialState(entry, false);
			}

			// Token: 0x06004852 RID: 18514 RVA: 0x0069FB23 File Offset: 0x0069DD23
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabArmor";
			}

			// Token: 0x06004853 RID: 18515 RVA: 0x0069FB2C File Offset: 0x0069DD2C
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

		// Token: 0x02000922 RID: 2338
		public class Vanity : ItemFilters.AArmor, IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x06004855 RID: 18517 RVA: 0x0069FB81 File Offset: 0x0069DD81
			public bool FitsFilter(Item entry)
			{
				return base.IsAnArmorThatMatchesSocialState(entry, true);
			}

			// Token: 0x06004856 RID: 18518 RVA: 0x0069FB8B File Offset: 0x0069DD8B
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabVanity";
			}

			// Token: 0x06004857 RID: 18519 RVA: 0x0069FB94 File Offset: 0x0069DD94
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

		// Token: 0x02000923 RID: 2339
		public abstract class AAccessories
		{
			// Token: 0x06004859 RID: 18521 RVA: 0x0069FBE4 File Offset: 0x0069DDE4
			public bool IsAnAccessoryOfType(Item entry, ItemFilters.AAccessories.AccessoriesCategory categoryType)
			{
				bool flag = ItemFilters.AAccessories.IsMiscEquipment(entry);
				return (flag && categoryType == ItemFilters.AAccessories.AccessoriesCategory.Misc) || (!flag && categoryType == ItemFilters.AAccessories.AccessoriesCategory.NonMisc && entry.accessory);
			}

			// Token: 0x0600485A RID: 18522 RVA: 0x0069FC14 File Offset: 0x0069DE14
			public static bool IsMiscEquipment(Item item)
			{
				return item.mountType != -1 || (item.buffType > 0 && Main.lightPet[item.buffType]) || (item.buffType > 0 && Main.vanityPet[item.buffType]) || Main.projHook[item.shoot];
			}

			// Token: 0x02000924 RID: 2340
			public enum AccessoriesCategory
			{
				// Token: 0x0400726D RID: 29293
				Misc,
				// Token: 0x0400726E RID: 29294
				NonMisc
			}
		}

		// Token: 0x02000925 RID: 2341
		public class Accessories : ItemFilters.AAccessories, IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x0600485C RID: 18524 RVA: 0x0069FC66 File Offset: 0x0069DE66
			public bool FitsFilter(Item entry)
			{
				return base.IsAnAccessoryOfType(entry, ItemFilters.AAccessories.AccessoriesCategory.NonMisc);
			}

			// Token: 0x0600485D RID: 18525 RVA: 0x0069FC70 File Offset: 0x0069DE70
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabAccessories";
			}

			// Token: 0x0600485E RID: 18526 RVA: 0x0069FC78 File Offset: 0x0069DE78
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

		// Token: 0x02000926 RID: 2342
		public class MiscAccessories : ItemFilters.AAccessories, IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x06004860 RID: 18528 RVA: 0x0069FCCD File Offset: 0x0069DECD
			public bool FitsFilter(Item entry)
			{
				return base.IsAnAccessoryOfType(entry, ItemFilters.AAccessories.AccessoriesCategory.Misc);
			}

			// Token: 0x06004861 RID: 18529 RVA: 0x0069FCD7 File Offset: 0x0069DED7
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabAccessoriesMisc";
			}

			// Token: 0x06004862 RID: 18530 RVA: 0x0069FCE0 File Offset: 0x0069DEE0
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

		// Token: 0x02000927 RID: 2343
		public class Consumables : IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x06004864 RID: 18532 RVA: 0x0069FD30 File Offset: 0x0069DF30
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

			// Token: 0x06004865 RID: 18533 RVA: 0x0069FD86 File Offset: 0x0069DF86
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabConsumables";
			}

			// Token: 0x06004866 RID: 18534 RVA: 0x0069FD90 File Offset: 0x0069DF90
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

		// Token: 0x02000928 RID: 2344
		public class GameplayItems : IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x06004868 RID: 18536 RVA: 0x0069FDDD File Offset: 0x0069DFDD
			public bool FitsFilter(Item entry)
			{
				return ItemID.Sets.SortingPriorityMiscImportants[entry.type] != -1;
			}

			// Token: 0x06004869 RID: 18537 RVA: 0x0069FDF1 File Offset: 0x0069DFF1
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabMisc";
			}

			// Token: 0x0600486A RID: 18538 RVA: 0x0069FDF8 File Offset: 0x0069DFF8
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

		// Token: 0x02000929 RID: 2345
		public class MiscFallback : IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x0600486C RID: 18540 RVA: 0x0069FE45 File Offset: 0x0069E045
			public MiscFallback(List<IItemEntryFilter> otherFiltersToCheckAgainst)
			{
				this.otherFiltersToCheckAgainst = otherFiltersToCheckAgainst;
			}

			// Token: 0x0600486D RID: 18541 RVA: 0x0069FE64 File Offset: 0x0069E064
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

			// Token: 0x0600486E RID: 18542 RVA: 0x0069FDF1 File Offset: 0x0069DFF1
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabMisc";
			}

			// Token: 0x0600486F RID: 18543 RVA: 0x0069FEE0 File Offset: 0x0069E0E0
			public UIElement GetImage()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Creative/Infinite_Icons", 1);
				return new UIImageFramed(asset, asset.Frame(11, 1, 5, 0, 0, 0).OffsetSize(-2, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
			}

			// Token: 0x0400726F RID: 29295
			private readonly List<IItemEntryFilter> otherFiltersToCheckAgainst;

			// Token: 0x04007270 RID: 29296
			private bool?[] _fitsFilterByItemType = new bool?[(int)ItemID.Count];
		}

		// Token: 0x0200092B RID: 2347
		public class Materials : IItemEntryFilter, IEntryFilter<Item>
		{
			// Token: 0x06004872 RID: 18546 RVA: 0x0069FF3B File Offset: 0x0069E13B
			public bool FitsFilter(Item entry)
			{
				return entry.material;
			}

			// Token: 0x06004873 RID: 18547 RVA: 0x0069FF43 File Offset: 0x0069E143
			public string GetDisplayNameKey()
			{
				return "CreativePowers.TabMaterials";
			}

			// Token: 0x06004874 RID: 18548 RVA: 0x0069FF4C File Offset: 0x0069E14C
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
