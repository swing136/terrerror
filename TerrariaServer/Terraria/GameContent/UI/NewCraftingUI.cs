using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent.UI.States;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Map;
using Terraria.UI;
using Terraria.UI.Chat;
using Terraria.UI.Gamepad;

namespace Terraria.GameContent.UI
{
	// Token: 0x020005B7 RID: 1463
	public class NewCraftingUI : UIState
	{
		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x0600335C RID: 13148 RVA: 0x005D4864 File Offset: 0x005D2A64
		public static bool Visible
		{
			get
			{
				return NewCraftingUI._ui.CurrentState != null;
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x0600335D RID: 13149 RVA: 0x005D4873 File Offset: 0x005D2A73
		private NewCraftingUI.RecipeEntry SelectedEntry
		{
			get
			{
				if (this._selectedRecipeIndex == null)
				{
					return null;
				}
				return this._recipeListLookup[this._selectedRecipeIndex.Value];
			}
		}

		// Token: 0x0600335E RID: 13150 RVA: 0x005D4898 File Offset: 0x005D2A98
		private int GetNumRecipes()
		{
			int result = Main.numAvailableRecipes;
			if (Main.InGuideCraftMenu && Main.guideItem.IsAir)
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x0600335F RID: 13151 RVA: 0x005D48C4 File Offset: 0x005D2AC4
		public NewCraftingUI()
		{
			UILinkPage page = UILinkPointNavigator.Pages[24];
			page.OnSpecialInteracts += this.GetGamepadInstructions;
			page.UpdateEvent += delegate()
			{
				PlayerInput.GamepadAllowScrolling = true;
			};
			page.EnterEvent += delegate()
			{
				if (this.GetNumRecipes() == 0)
				{
					page.CurrentPoint = 20030;
					return;
				}
				page.CurrentPoint = (Main.InGuideCraftMenu ? 20020 : 20000);
			};
			this._filterer = new EntryFilterer<Item, IItemEntryFilter>();
			List<IItemEntryFilter> list = new List<IItemEntryFilter>
			{
				new ItemFilters.Weapon(),
				new ItemFilters.Armor(),
				new ItemFilters.Vanity(),
				new ItemFilters.BuildingBlock(),
				new ItemFilters.Furniture(),
				new ItemFilters.Accessories(),
				new ItemFilters.MiscAccessories(),
				new ItemFilters.Consumables(),
				new ItemFilters.Tools(),
				new ItemFilters.Materials()
			};
			List<IItemEntryFilter> list2 = new List<IItemEntryFilter>();
			list2.AddRange(list);
			list2.Add(new ItemFilters.MiscFallback(list));
			this._filterer.AddFilters(list2);
			this._filterer.SetSearchFilterObject<ItemFilters.BySearch>(new ItemFilters.BySearch());
			this.HAlign = 0f;
			this.VAlign = 0f;
			this.Left = new StyleDimension(20f, 0f);
			this.Top = new StyleDimension(312f, 0f);
			this.Width = new StyleDimension(490f, 0f);
			this.Height = new StyleDimension(-350f, 1f);
			base.SetPadding(0f);
			UIElement uielement = new UIElement
			{
				Width = StyleDimension.Fill,
				Height = StyleDimension.Fill
			};
			uielement.SetPadding(0f);
			this.BuildInfinitesMenuContents(uielement);
			base.Append(uielement);
		}

		// Token: 0x06003360 RID: 13152 RVA: 0x005D4ACC File Offset: 0x005D2CCC
		private void BuildInfinitesMenuContents(UIElement totalContainer)
		{
			UIPanel uipanel = new UIPanel
			{
				Width = new StyleDimension(0f, 1f),
				Height = new StyleDimension(-38f, 1f),
				Top = new StyleDimension(38f, 0f),
				PaddingRight = 8f
			};
			uipanel.BackgroundColor = Utils.ShiftBlueToCyanTheme(uipanel.BackgroundColor);
			uipanel.BorderColor = Utils.ShiftBlueToCyanTheme(uipanel.BorderColor);
			uipanel.BackgroundColor *= 0.8f;
			uipanel.BorderColor *= 0.8f;
			totalContainer.Append(uipanel);
			UIText uitext = new UIText("", 1f, false)
			{
				Left = new StyleDimension(-1f, 0f),
				Top = new StyleDimension(-2f, 0f)
			};
			uipanel.Append(uitext);
			this._text = uitext;
			UIWrappedSearchBar uiwrappedSearchBar = new UIWrappedSearchBar(new Action(this.GoBackFromVirtualKeyboard), null, UIWrappedSearchBar.ColorTheme.Red)
			{
				Top = new StyleDimension(-4f, 0f),
				HAlign = 1f
			};
			uiwrappedSearchBar.CustomOpenVirtualKeyboard = delegate(UIState state)
			{
				IngameFancyUI.OpenUIState(state, false);
			};
			uiwrappedSearchBar.OnSearchContentsChanged += this.OnSearchContentsChanged;
			uiwrappedSearchBar.SetSearchSnapPoint("NewCraftingUISearch", 0, null, null);
			uiwrappedSearchBar.SetSearchCancelSnapPoint("NewCraftingUISearchCancel", 0, null, null);
			uipanel.Append(uiwrappedSearchBar);
			this._searchBar = uiwrappedSearchBar;
			UIElement uielement = new UIElement
			{
				Width = StyleDimension.Fill,
				Height = StyleDimension.Fill,
				VAlign = 1f
			};
			this._gridContainer = uielement;
			uipanel.Append(uielement);
			UIHorizontalSeparator uihorizontalSeparator = new UIHorizontalSeparator(2, true)
			{
				Width = new StyleDimension(-8f, 1f),
				HAlign = 0.5f,
				Color = new Color(89, 116, 213, 255) * 0.9f
			};
			uihorizontalSeparator.Color = Utils.ShiftBlueToCyanTheme(uihorizontalSeparator.Color);
			uielement.Append(uihorizontalSeparator);
			UIList uilist = new UIList
			{
				Width = new StyleDimension(-20f, 1f),
				Height = new StyleDimension(-7f, 1f),
				VAlign = 1f,
				HAlign = 0f
			};
			uielement.Append(uilist);
			float num = 4f;
			UIScrollbar uiscrollbar = new UIScrollbar(UIScrollbar.ColorTheme.Cyan)
			{
				AutoHide = true,
				Height = new StyleDimension(-num * 2f - 11f, 1f),
				Top = new StyleDimension(-num, 0f),
				VAlign = 1f,
				HAlign = 1f
			};
			uielement.Append(uiscrollbar);
			uilist.SetScrollbar(uiscrollbar);
			uilist.Add(this._itemGrid = new NewCraftingUI.ItemGrid(this));
			UICreativeItemsInfiniteFilteringOptions uicreativeItemsInfiniteFilteringOptions = new UICreativeItemsInfiniteFilteringOptions(this._filterer, "NewCraftingUIFilters", UICreativeItemsInfiniteFilteringOptions.ColorTheme.Cyan)
			{
				HAlign = 0.5f
			};
			uicreativeItemsInfiniteFilteringOptions.OnClickingOption += this.ResetRecipes;
			totalContainer.Append(uicreativeItemsInfiniteFilteringOptions);
		}

		// Token: 0x06003361 RID: 13153 RVA: 0x005D4E2B File Offset: 0x005D302B
		public override void Draw(SpriteBatch spriteBatch)
		{
			if (base.IsMouseHovering)
			{
				Main.LocalPlayer.mouseInterface = true;
			}
			this.UpdateCraftAreaSize();
			this.UpdateText();
			this.UpdateContents();
			base.Draw(spriteBatch);
		}

		// Token: 0x06003362 RID: 13154 RVA: 0x005D4E5C File Offset: 0x005D305C
		private void UpdateCraftAreaSize()
		{
			int num = Main.InGuideCraftMenu ? 130 : 77;
			if (this._gridContainer.Height.Pixels != (float)(-(float)num))
			{
				this._gridContainer.Height.Pixels = (float)(-(float)num);
				this._gridContainer.Recalculate();
			}
		}

		// Token: 0x06003363 RID: 13155 RVA: 0x005D4EB0 File Offset: 0x005D30B0
		private void UpdateText()
		{
			string text = (this._filter != null) ? this._filter.GetWindowDescription() : Lang.inter[25].Value;
			if (text != this._text.Text)
			{
				this._text.SetText(text);
				this._text.Recalculate();
				this._searchBar.Width = new StyleDimension(-this._text.GetOuterDimensions().Width - 10f, 1f);
				this._searchBar.Recalculate();
			}
		}

		// Token: 0x06003364 RID: 13156 RVA: 0x005D4F44 File Offset: 0x005D3144
		protected override void DrawChildren(SpriteBatch spriteBatch)
		{
			this._hoveredEntry = null;
			this._missingRequirementsTooltipText = null;
			base.DrawChildren(spriteBatch);
			if (PlayerInput.UsingGamepad && this._hoveredEntry != null)
			{
				this._selectedRecipeIndex = new int?(this._hoveredEntry.index);
			}
			Vector2 vector = base.GetInnerDimensions().ToRectangle().TopLeft() + new Vector2(24f, 73f);
			if (Main.InGuideCraftMenu)
			{
				if (this.DrawRecipeSlot(spriteBatch, Main.guideItem, 7, vector + new Vector2(0f, 58f), true, 1f))
				{
					ItemSlot.Handle(ref Main.guideItem, 7, true);
				}
				string text = Main.guideItem.IsAir ? Lang.inter[24].Value : (Lang.inter[21].Value + " " + Main.guideItem.Name);
				ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, text, vector + new Vector2(52f, 73f), Color.White, 0f, Vector2.Zero, Vector2.One, -1f, 1f);
			}
			int num = 0;
			NewCraftingUI.RecipeEntry recipeEntry = this._hoveredEntry ?? this.SelectedEntry;
			if (recipeEntry != null)
			{
				Recipe recipe = recipeEntry.Recipe;
				if (Main.InGuideCraftMenu)
				{
					string recipeRequirementsText = Main.GetRecipeRequirementsText(recipe, false);
					ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, recipeRequirementsText, vector + new Vector2(52f, 36f), Color.White, 0f, Vector2.Zero, Vector2.One, -1f, 1f);
				}
				if (this.DrawRecipeSlot(spriteBatch, recipe.createItem, 42, vector, recipeEntry.Available, 1f))
				{
					this.HandleCraftSlot(recipeEntry, 42);
				}
				spriteBatch.Draw(Main.Assets.Request<Texture2D>("Images/UI/Craft", 1).Value, vector + new Vector2(47f, 13f), null, Color.White, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0f);
				while (num < Recipe.maxRequirements && !recipe.requiredItem[num].IsAir)
				{
					num++;
				}
				vector += new Vector2(72f, 22f);
				float num2 = Math.Min(11f / (float)num, 1f);
				for (int i = 0; i < num; i++)
				{
					Item item = recipe.requiredItem[i];
					int availableItemCount = Recipe.GetAvailableItemCount(recipe.requiredItemQuickLookup[i]);
					bool flag = Main.InGuideCraftMenu || availableItemCount >= item.stack;
					Vector2 vector2 = vector + new Vector2((float)(i * 34), -16f) * num2;
					UILinkPointNavigator.Shortcuts.NewCraftingUI_MaterialIndex = i;
					if (this.DrawRecipeSlot(spriteBatch, item, 43, vector2, flag, 0.7f * num2))
					{
						ItemSlot.HoverOverrideClick(item, 43);
						CraftingUI.SetRecipeMaterialDisplayName(recipe, item);
					}
					if (!Main.InGuideCraftMenu)
					{
						this.DrawOwnedItemCount(spriteBatch, availableItemCount, flag, vector2, num2);
					}
				}
			}
			int num3 = 42;
			int num4 = 285;
			if (Main.LocalPlayer.difficulty == 3 && !Main.CreativeMenu.Blocked)
			{
				num3 += 40;
			}
			CraftingUI.DrawGridToggle(spriteBatch, num3, num4, 20030);
			num3 += 40;
			if (!Main.InGuideCraftMenu)
			{
				CraftingUI.DrawCraftFromNearbyChestsToggle(spriteBatch, num3, num4, 20031);
			}
			this.SetupGamepadPoints(recipeEntry != null, num);
		}

		// Token: 0x06003365 RID: 13157 RVA: 0x005D52C8 File Offset: 0x005D34C8
		private void HandleCraftSlot(NewCraftingUI.RecipeEntry entry, int context)
		{
			Recipe recipe = entry.Recipe;
			int? selectedRecipeIndex = this._selectedRecipeIndex;
			int index = entry.index;
			bool flag = !(selectedRecipeIndex.GetValueOrDefault() == index & selectedRecipeIndex != null) || (PlayerInput.UsingGamepad && context == 41);
			if (!entry.Available || flag)
			{
				if (!ItemSlot.HoverOverrideClick(recipe.createItem, context) && flag && ((Main.mouseLeft && Main.mouseLeftRelease) || (Main.mouseRight && Main.mouseRightRelease)))
				{
					this._selectedRecipeIndex = new int?(entry.index);
					if (entry.Available)
					{
						Main.focusRecipe = entry.availableIndex;
					}
					UILinkPointNavigator.ChangePoint(20000);
					this._gamepadReturnToGridEntry = true;
					Main.stackSplit = 15;
					Main._preventCraftingBecauseClickWasUsedToChangeFocusedRecipe = true;
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				}
				ItemSlot.MouseHover(recipe.createItem, context);
			}
			else
			{
				Main.HoverOverCraftingItemButton(Main.focusRecipe);
			}
			if (!entry.Available)
			{
				this._missingRequirementsTooltipText = this.GetReasonForRecipeNotAvailable(recipe);
			}
		}

		// Token: 0x06003366 RID: 13158 RVA: 0x005D53D4 File Offset: 0x005D35D4
		private string GetReasonForRecipeNotAvailable(Recipe recipe)
		{
			NewCraftingUI._missingObjects.Clear();
			recipe.PlayerMeetsEnvironmentConditions(Main.LocalPlayer, NewCraftingUI._missingObjects);
			if (NewCraftingUI._missingObjects.Count > 0)
			{
				return Lang.inter[22].Value + " " + string.Join(", ", NewCraftingUI._missingObjects);
			}
			return Language.GetTextValue("GameUI.NotEnoughMaterials");
		}

		// Token: 0x06003367 RID: 13159 RVA: 0x005D543C File Offset: 0x005D363C
		internal static void AddTooltipLines(Item hoverItem, ref int numLines, string[] lineText, Color[] lineColors)
		{
			if (NewCraftingUI._instance == null || (NewCraftingUI._instance._missingRequirementsTooltipText != null && !hoverItem.IsAir))
			{
				lineText[numLines] = NewCraftingUI._instance._missingRequirementsTooltipText;
				lineColors[numLines] = new Color(255, 140, 160, 255);
				numLines++;
			}
		}

		// Token: 0x06003368 RID: 13160 RVA: 0x005D549C File Offset: 0x005D369C
		private void DrawOwnedItemCount(SpriteBatch spriteBatch, int owned, bool enough, Vector2 mpos, float mscale)
		{
			mpos += new Vector2(3f, 32f) * mscale;
			string text = (owned > 999) ? "999+" : owned.ToString();
			Color baseColor = enough ? new Color(144, 238, 144, 255) : new Color(255, 140, 160, 255);
			ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.ItemStack.Value, text, mpos, baseColor, 0f, Vector2.Zero, Vector2.One * 0.8f * mscale, -1f, 1f);
		}

		// Token: 0x06003369 RID: 13161 RVA: 0x005D5558 File Offset: 0x005D3758
		private bool DrawRecipeSlot(SpriteBatch spriteBatch, Item item, int context, Vector2 pos, bool enabled, float scale)
		{
			Color inventoryBack = Main.inventoryBack;
			Main.inventoryBack = Color.White * 0.7490196f;
			float inventoryScale = Main.inventoryScale;
			Main.inventoryScale *= scale;
			ItemSlot.Draw(spriteBatch, ref item, context, pos, enabled ? Color.White : NewCraftingUI.DisabledSlotColor);
			Main.inventoryScale = inventoryScale;
			Main.inventoryBack = inventoryBack;
			Rectangle rectangle = new Rectangle((int)pos.X, (int)pos.Y, (int)((float)TextureAssets.InventoryBack.Width() * scale), (int)((float)TextureAssets.InventoryBack.Height() * scale));
			return rectangle.Contains(Main.MouseScreen.ToPoint());
		}

		// Token: 0x0600336A RID: 13162 RVA: 0x005D55FC File Offset: 0x005D37FC
		private void ResetRecipes()
		{
			this._resetForGuideItem = (Main.InGuideCraftMenu ? Main.guideItem : null);
			this._gamepadReturnToGridEntry = false;
			this._gamepadMoveToGridEntryHack = false;
			Array.Resize<NewCraftingUI.RecipeEntry>(ref this._recipeListLookup, Recipe.maxRecipes);
			if (this._recipes.Count == 0)
			{
				return;
			}
			this._recipes.Clear();
			this._filteredRecipes.Clear();
			Array.Clear(this._recipeListLookup, 0, this._recipeListLookup.Length);
		}

		// Token: 0x0600336B RID: 13163 RVA: 0x005D5674 File Offset: 0x005D3874
		private void UpdateContents()
		{
			Recipe.UpdateRecipeList();
			if (Main.InGuideCraftMenu && Main.guideItem != this._resetForGuideItem)
			{
				this.ResetRecipes();
			}
			foreach (NewCraftingUI.RecipeEntry recipeEntry in this._recipes)
			{
				recipeEntry.availableIndex = -1;
			}
			int numRecipes = this.GetNumRecipes();
			bool flag = this._filteredRecipes.Count == 0;
			for (int i = 0; i < numRecipes; i++)
			{
				int num = Main.availableRecipe[i];
				NewCraftingUI.RecipeEntry recipeEntry2 = this._recipeListLookup[num];
				if (recipeEntry2 == null)
				{
					recipeEntry2 = (this._recipeListLookup[num] = new NewCraftingUI.RecipeEntry(num));
					this._recipes.Add(recipeEntry2);
					if (this.FitsFilter(recipeEntry2.Recipe))
					{
						recipeEntry2.gridIndex = this._filteredRecipes.Count;
						this._filteredRecipes.Add(recipeEntry2);
					}
				}
				recipeEntry2.availableIndex = i;
			}
			if (this.SelectedEntry == null)
			{
				this._selectedRecipeIndex = null;
			}
			else if (this._filter != null && !this._filter.Accepts(this.SelectedEntry.Recipe))
			{
				this._selectedRecipeIndex = null;
			}
			else if (this.SelectedEntry.Available)
			{
				Main.focusRecipe = this.SelectedEntry.availableIndex;
			}
			if (this._itemGrid.Count != this._filteredRecipes.Count || (flag && this._filteredRecipes.Count > 0))
			{
				this._itemGrid.SetContentsToShow(this._filteredRecipes);
			}
		}

		// Token: 0x0600336C RID: 13164 RVA: 0x005D5810 File Offset: 0x005D3A10
		private bool FitsFilter(Recipe recipe)
		{
			return this._filterer.FitsFilter(recipe.createItem) && (this._filter == null || this._filter.Accepts(recipe));
		}

		// Token: 0x0600336D RID: 13165 RVA: 0x005D583D File Offset: 0x005D3A3D
		private void OnSearchContentsChanged(string contents)
		{
			this._filterer.SetSearchFilter(contents);
			this.ResetRecipes();
		}

		// Token: 0x0600336E RID: 13166 RVA: 0x005D5851 File Offset: 0x005D3A51
		public override void Update(GameTime gameTime)
		{
			if (this._filter != null && !this._filter.CanRemainOpen())
			{
				NewCraftingUI.Close(false, true);
				return;
			}
			base.Update(gameTime);
		}

		// Token: 0x0600336F RID: 13167 RVA: 0x005D5878 File Offset: 0x005D3A78
		private void SetupGamepadPoints(bool craftSlotVisible, int materialCount)
		{
			UILinkPage uilinkPage = UILinkPointNavigator.Pages[24];
			int num = 20050;
			List<SnapPoint> snapPoints = this.GetSnapPoints();
			UILinkPage uilinkPage2 = UILinkPointNavigator.Pages[0];
			UILinkPoint uilinkPoint = uilinkPage2.LinkMap[300];
			UILinkPoint uilinkPoint2 = (!craftSlotVisible) ? null : uilinkPage.LinkMap[20000];
			UILinkPoint uilinkPoint3 = (!Main.InGuideCraftMenu) ? null : uilinkPage.LinkMap[20020];
			UILinkPoint uilinkPoint4 = (Main.LocalPlayer.difficulty != 3 || Main.CreativeMenu.Blocked) ? null : uilinkPage2.LinkMap[311];
			UILinkPoint uilinkPoint5 = uilinkPage.LinkMap[20030];
			UILinkPoint uilinkPoint6 = Main.InGuideCraftMenu ? null : uilinkPage.LinkMap[20031];
			UILinkPoint uilinkPoint7 = this._helper.MakeLinkPointFromSnapPoint(num++, snapPoints.First((SnapPoint pt) => pt.Name == "NewCraftingUISearch"));
			UILinkPoint uilinkPoint8 = this._helper.MakeLinkPointFromSnapPoint(num++, snapPoints.First((SnapPoint pt) => pt.Name == "NewCraftingUISearchCancel"));
			if (this._gamepadMoveToSearchButtonHack)
			{
				this._gamepadMoveToSearchButtonHack = false;
				UILinkPointNavigator.ChangePoint(uilinkPoint7.ID);
			}
			List<SnapPoint> orderedPointsByCategoryName = this._helper.GetOrderedPointsByCategoryName(snapPoints, "NewCraftingUIFilters");
			UILinkPoint[] array = this._helper.CreateUILinkStripHorizontal(ref num, orderedPointsByCategoryName);
			uilinkPoint7.Up = array[0].ID;
			uilinkPoint7.Right = uilinkPoint8.ID;
			for (int i = 0; i < array.Length; i++)
			{
				UILinkPoint upSide = (i == 10) ? uilinkPoint : uilinkPage2.LinkMap[40 + (int)Math.Round((double)((float)(i * 10) / 11f))];
				this._helper.PairUpDown(upSide, array[i]);
				array[i].Down = uilinkPoint7.ID;
			}
			int num2 = 0;
			if (uilinkPoint4 != null)
			{
				this._helper.PairUpDown(uilinkPoint4, array[num2]);
				this._helper.PairUpDown(uilinkPage2.LinkMap[40], uilinkPoint4);
				num2++;
			}
			this._helper.PairLeftRight(uilinkPoint4, uilinkPoint5);
			this._helper.PairUpDown(uilinkPoint5, array[num2]);
			this._helper.PairUpDown(uilinkPage2.LinkMap[40 + num2], uilinkPoint5);
			num2++;
			this._helper.PairLeftRight(uilinkPoint5, uilinkPoint6);
			if (uilinkPoint6 != null)
			{
				this._helper.PairUpDown(uilinkPoint6, array[num2]);
				this._helper.PairUpDown(uilinkPage2.LinkMap[40 + num2], uilinkPoint6);
			}
			this._helper.PairLeftRight(uilinkPoint6 ?? uilinkPoint5, uilinkPoint);
			this._helper.PairUpDown(uilinkPoint2, uilinkPoint3);
			this._helper.PairUpDown(uilinkPoint7, uilinkPoint2 ?? uilinkPoint3);
			uilinkPoint8.Left = uilinkPoint7.ID;
			uilinkPoint8.Up = uilinkPoint7.Up;
			uilinkPoint8.Down = uilinkPoint7.Down;
			UILinkPoint uilinkPoint9;
			if ((uilinkPoint9 = uilinkPoint3) == null)
			{
				uilinkPoint9 = (uilinkPoint2 ?? uilinkPoint7);
			}
			UILinkPoint uilinkPoint10 = uilinkPoint9;
			UILinkPoint uilinkPoint11 = null;
			List<SnapPoint> orderedPointsByCategoryName2 = this._helper.GetOrderedPointsByCategoryName(snapPoints, "DynamicItemCollectionSlot");
			if (orderedPointsByCategoryName2.Count > 0)
			{
				int num3 = 20100;
				int itemsPerLine = this._itemGrid.GetItemsPerLine();
				UILinkPoint[,] array2 = this._helper.CreateUILinkPointGrid(ref num3, orderedPointsByCategoryName2, itemsPerLine, uilinkPoint10, null, null, null);
				this._helper.KeepCurrentPointInRangeAfterGridScroll(array2);
				uilinkPoint11 = array2[0, 0];
				if (this.SelectedEntry != null && this.SelectedEntry.gridIndex >= 0)
				{
					int num4 = this.SelectedEntry.gridIndex - orderedPointsByCategoryName2[0].Id;
					if (num4 >= 0 && num4 < orderedPointsByCategoryName2.Count)
					{
						uilinkPoint11 = array2[num4 % itemsPerLine, num4 / itemsPerLine];
						if (this._gamepadMoveToGridEntryHack)
						{
							UILinkPointNavigator.ChangePoint(uilinkPoint11.ID);
						}
					}
				}
			}
			uilinkPoint10.Down = ((uilinkPoint11 == null) ? -1 : uilinkPoint11.ID);
			this._gamepadMoveToGridEntryHack = false;
			UILinkPoint rightSide = (materialCount == 0) ? null : uilinkPage.LinkMap[20001];
			UILinkPoint uilinkPoint12 = (materialCount == 0) ? null : uilinkPage.LinkMap[20001 + materialCount - 1];
			this._helper.PairLeftRight(uilinkPoint2, rightSide);
			for (int j = 0; j < Recipe.maxRequirements - 1; j++)
			{
				UILinkPoint uilinkPoint13 = uilinkPage.LinkMap[20001 + j];
				this._helper.PairLeftRight(uilinkPoint13, uilinkPage.LinkMap[20001 + j + 1]);
				uilinkPoint13.Down = ((uilinkPoint2 == null) ? -1 : uilinkPoint2.Down);
				uilinkPoint13.Up = ((uilinkPoint2 == null) ? -1 : uilinkPoint2.Up);
			}
			if (uilinkPoint12 != null)
			{
				uilinkPoint12.Right = -1;
			}
		}

		// Token: 0x06003370 RID: 13168 RVA: 0x005D5D5E File Offset: 0x005D3F5E
		private static bool IsGridPoint(int point)
		{
			return point >= 20100 && point < 21000;
		}

		// Token: 0x06003371 RID: 13169 RVA: 0x005D5D72 File Offset: 0x005D3F72
		private static bool IsMaterialPoint(int point)
		{
			return point >= 20001 && point < 20016;
		}

		// Token: 0x06003372 RID: 13170 RVA: 0x005D5D88 File Offset: 0x005D3F88
		private string GetGamepadInstructions()
		{
			if (!NewCraftingUI.Visible)
			{
				return "";
			}
			bool flag = true;
			int num = -1;
			if (UILinkPointNavigator.CurrentPoint == 20000)
			{
				num = 42;
			}
			else if (UILinkPointNavigator.CurrentPoint == 20020)
			{
				num = 7;
			}
			else if (NewCraftingUI.IsMaterialPoint(UILinkPointNavigator.CurrentPoint))
			{
				num = 43;
			}
			else if (this._hoveredEntry != null)
			{
				num = 41;
			}
			else
			{
				flag = false;
			}
			if (num != 42 && num != 43)
			{
				this._gamepadReturnToGridEntry = false;
			}
			string text = "";
			if (this._gamepadReturnToGridEntry)
			{
				text += PlayerInput.BuildCommand(Language.GetTextValue("UI.Back"), new List<string>[]
				{
					PlayerInput.ProfileGamepadUI.KeyStatus["Inventory"]
				});
				Main.LocalPlayer.releaseInventory = false;
				if (PlayerInput.AllowExecutionOfGamepadInstructions && PlayerInput.Triggers.JustPressed.Inventory)
				{
					this._gamepadMoveToGridEntryHack = true;
				}
			}
			else
			{
				text += PlayerInput.BuildCommand(Lang.misc[56].Value, new List<string>[]
				{
					PlayerInput.ProfileGamepadUI.KeyStatus["Inventory"]
				});
			}
			text += PlayerInput.BuildCommand(Lang.misc[64].Value, new List<string>[]
			{
				PlayerInput.ProfileGamepadUI.KeyStatus["HotbarMinus"],
				PlayerInput.ProfileGamepadUI.KeyStatus["HotbarPlus"]
			});
			if (!flag || this._hoveredEntry != null)
			{
				text += PlayerInput.BuildCommand(Lang.misc[53].Value, new List<string>[]
				{
					PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
				});
				if (this._hoveredEntry != null && this._hoveredEntry.Available && !Main.InGuideCraftMenu)
				{
					string quickCraftGamepadInstructions = ItemSlot.GetQuickCraftGamepadInstructions(this._hoveredEntry.Recipe);
					if (quickCraftGamepadInstructions != null)
					{
						if (PlayerInput.AllowExecutionOfGamepadInstructions && PlayerInput.Triggers.Current.Grapple)
						{
							this._selectedRecipeIndex = new int?(this._hoveredEntry.index);
						}
						text += quickCraftGamepadInstructions;
					}
				}
			}
			else if (num == 42)
			{
				NewCraftingUI.RecipeEntry selectedEntry = this.SelectedEntry;
				if (selectedEntry != null && selectedEntry.Available)
				{
					text += ItemSlot.GetCraftSlotGamepadInstructions();
				}
			}
			if (num == 7)
			{
				text += ItemSlot.GetGamepadInstructions(ref Main.guideItem, num);
			}
			else if (!flag)
			{
				text += ItemSlot.GetGamepadInstructions(43);
			}
			else
			{
				text += ItemSlot.GetGamepadInstructions(num);
			}
			return text;
		}

		// Token: 0x06003373 RID: 13171 RVA: 0x005D5FF6 File Offset: 0x005D41F6
		private void GoBackFromVirtualKeyboard()
		{
			IngameFancyUI.Close(true);
			this._gamepadMoveToSearchButtonHack = true;
		}

		// Token: 0x06003374 RID: 13172 RVA: 0x005D6005 File Offset: 0x005D4205
		public static void Close(bool quiet = false, bool returnToInventory = false)
		{
			if (!NewCraftingUI.Visible)
			{
				return;
			}
			NewCraftingUI._ui.SetState(null);
			Main.PipsFastScroll = true;
			if (!returnToInventory)
			{
				Main.playerInventory = false;
			}
			if (!quiet)
			{
				SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			}
		}

		// Token: 0x06003375 RID: 13173 RVA: 0x005D6044 File Offset: 0x005D4244
		public static void Open(bool quiet = false, NewCraftingUI.RecipeFilter filter = null)
		{
			if (NewCraftingUI.Visible)
			{
				return;
			}
			if (!Main.playerInventory || (Main.LocalPlayer.chest == -1 && !Main.InGuideCraftMenu))
			{
				IngameUIWindows.CloseAll(true);
			}
			Main.playerInventory = true;
			Main.PipsCurrentPage = Main.PipPage.Recipes;
			Main._preventCraftingBecauseClickWasUsedToChangeFocusedRecipe = true;
			if (NewCraftingUI._instance == null)
			{
				NewCraftingUI._instance = new NewCraftingUI();
			}
			NewCraftingUI._instance.SetFilter(filter);
			NewCraftingUI._ui.SetState(NewCraftingUI._instance);
			if (!quiet)
			{
				SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			}
		}

		// Token: 0x06003376 RID: 13174 RVA: 0x005D60D0 File Offset: 0x005D42D0
		public override void OnActivate()
		{
			NewCraftingUI._instance._openedWithoutFilter = (this._filter == null);
			this._selectedRecipeIndex = ((Main.numAvailableRecipes < 0) ? null : new int?(Main.availableRecipe[Main.focusRecipe]));
			this.ResetRecipes();
			this._searchBar.SetContents("", false);
			this._filterer.ActiveFilters.Clear();
			UILinkPointNavigator.ChangePage(24);
		}

		// Token: 0x06003377 RID: 13175 RVA: 0x005D6147 File Offset: 0x005D4347
		public override void OnDeactivate()
		{
			this._filter = null;
			this._selectedRecipeIndex = null;
			this._hoveredEntry = null;
			this._missingRequirementsTooltipText = null;
			UILinkPointNavigator.ChangePoint(1500);
		}

		// Token: 0x06003378 RID: 13176 RVA: 0x005D6174 File Offset: 0x005D4374
		public static void ToggleInInventory(bool quiet = false)
		{
			if (NewCraftingUI.Visible)
			{
				NewCraftingUI.Close(quiet, true);
				return;
			}
			NewCraftingUI.Open(quiet, null);
		}

		// Token: 0x06003379 RID: 13177 RVA: 0x005D618C File Offset: 0x005D438C
		public static void OpenCloseFilter(NewCraftingUI.RecipeFilter filter)
		{
			if (!NewCraftingUI.Visible)
			{
				NewCraftingUI.Open(false, filter);
				return;
			}
			if (NewCraftingUI._instance._filter == null || !NewCraftingUI._instance._filter.Matches(filter))
			{
				if (Main.InGuideCraftMenu)
				{
					Main.LocalPlayer.SetTalkNPC(-1);
					Main.InGuideCraftMenu = false;
					Main.LocalPlayer.dropItemCheck();
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				NewCraftingUI._instance.SetFilter(filter);
				return;
			}
			if (NewCraftingUI._instance._openedWithoutFilter)
			{
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				NewCraftingUI._instance.SetFilter(null);
				return;
			}
			NewCraftingUI.Close(false, true);
		}

		// Token: 0x0600337A RID: 13178 RVA: 0x005D623D File Offset: 0x005D443D
		private void SetFilter(NewCraftingUI.RecipeFilter filter)
		{
			this._filter = filter;
			this.ResetRecipes();
		}

		// Token: 0x0600337B RID: 13179 RVA: 0x005D624C File Offset: 0x005D444C
		public static void UpdateUI(GameTime gameTime)
		{
			if (!NewCraftingUI.Visible || Main.inFancyUI)
			{
				return;
			}
			NewCraftingUI._ui.Update(gameTime);
		}

		// Token: 0x0600337C RID: 13180 RVA: 0x005D6268 File Offset: 0x005D4468
		public static void DrawUI(SpriteBatch spriteBatch)
		{
			if (!NewCraftingUI.Visible || Main.inFancyUI)
			{
				return;
			}
			NewCraftingUI._ui.Draw(spriteBatch, Main.gameTimeCache);
		}

		// Token: 0x0600337D RID: 13181 RVA: 0x005D6289 File Offset: 0x005D4489
		public static void RefreshGrid()
		{
			if (NewCraftingUI.Visible)
			{
				NewCraftingUI._instance.ResetRecipes();
			}
		}

		// Token: 0x04006350 RID: 25424
		private static UserInterface _ui = new UserInterface();

		// Token: 0x04006351 RID: 25425
		private static NewCraftingUI _instance;

		// Token: 0x04006352 RID: 25426
		private bool _openedWithoutFilter;

		// Token: 0x04006353 RID: 25427
		private NewCraftingUI.RecipeFilter _filter;

		// Token: 0x04006354 RID: 25428
		private int? _selectedRecipeIndex;

		// Token: 0x04006355 RID: 25429
		private NewCraftingUI.RecipeEntry _hoveredEntry;

		// Token: 0x04006356 RID: 25430
		private string _missingRequirementsTooltipText;

		// Token: 0x04006357 RID: 25431
		private NewCraftingUI.ItemGrid _itemGrid;

		// Token: 0x04006358 RID: 25432
		private UIText _text;

		// Token: 0x04006359 RID: 25433
		private UIWrappedSearchBar _searchBar;

		// Token: 0x0400635A RID: 25434
		private UIElement _gridContainer;

		// Token: 0x0400635B RID: 25435
		private bool _gamepadMoveToSearchButtonHack;

		// Token: 0x0400635C RID: 25436
		private bool _gamepadMoveToGridEntryHack;

		// Token: 0x0400635D RID: 25437
		private bool _gamepadReturnToGridEntry;

		// Token: 0x0400635E RID: 25438
		private EntryFilterer<Item, IItemEntryFilter> _filterer;

		// Token: 0x0400635F RID: 25439
		public const string SnapPointName_Search = "NewCraftingUISearch";

		// Token: 0x04006360 RID: 25440
		public const string SnapPointName_SearchCancel = "NewCraftingUISearchCancel";

		// Token: 0x04006361 RID: 25441
		public const string SnapPointName_Filters = "NewCraftingUIFilters";

		// Token: 0x04006362 RID: 25442
		private static List<string> _missingObjects = new List<string>();

		// Token: 0x04006363 RID: 25443
		private static readonly Color DisabledSlotColor = new Color(160, 160, 160, 255);

		// Token: 0x04006364 RID: 25444
		private List<NewCraftingUI.RecipeEntry> _recipes = new List<NewCraftingUI.RecipeEntry>(Recipe.maxRecipes);

		// Token: 0x04006365 RID: 25445
		private List<NewCraftingUI.RecipeEntry> _filteredRecipes = new List<NewCraftingUI.RecipeEntry>(Recipe.maxRecipes);

		// Token: 0x04006366 RID: 25446
		private NewCraftingUI.RecipeEntry[] _recipeListLookup;

		// Token: 0x04006367 RID: 25447
		private Item _resetForGuideItem;

		// Token: 0x04006368 RID: 25448
		private UIGamepadHelper _helper;

		// Token: 0x020005B8 RID: 1464
		private class RecipeEntry
		{
			// Token: 0x0600337F RID: 13183 RVA: 0x005D62D0 File Offset: 0x005D44D0
			public RecipeEntry(int index)
			{
				this.index = index;
			}

			// Token: 0x17000449 RID: 1097
			// (get) Token: 0x06003380 RID: 13184 RVA: 0x005D62ED File Offset: 0x005D44ED
			public bool Available
			{
				get
				{
					return this.availableIndex >= 0;
				}
			}

			// Token: 0x1700044A RID: 1098
			// (get) Token: 0x06003381 RID: 13185 RVA: 0x005D62FB File Offset: 0x005D44FB
			public Recipe Recipe
			{
				get
				{
					return Main.recipe[this.index];
				}
			}

			// Token: 0x04006369 RID: 25449
			public readonly int index;

			// Token: 0x0400636A RID: 25450
			public int availableIndex = -1;

			// Token: 0x0400636B RID: 25451
			public int gridIndex = -1;
		}

		// Token: 0x020005B9 RID: 1465
		private class ItemGrid : UIDynamicItemCollection<NewCraftingUI.RecipeEntry>
		{
			// Token: 0x06003382 RID: 13186 RVA: 0x005D6309 File Offset: 0x005D4509
			public ItemGrid(NewCraftingUI parent)
			{
				this.parent = parent;
			}

			// Token: 0x06003383 RID: 13187 RVA: 0x005D6318 File Offset: 0x005D4518
			protected override Item GetItem(NewCraftingUI.RecipeEntry entry)
			{
				return entry.Recipe.createItem;
			}

			// Token: 0x06003384 RID: 13188 RVA: 0x005D6328 File Offset: 0x005D4528
			protected override void DrawSlot(SpriteBatch spriteBatch, NewCraftingUI.RecipeEntry entry, Vector2 pos, bool hovering)
			{
				Item createItem = entry.Recipe.createItem;
				int context = 41;
				if (PlayerInput.UsingGamepad && NewCraftingUI.IsGridPoint(UILinkPointNavigator.CurrentPoint))
				{
					ItemSlot.DrawSelectionHighlightForGridSlot = false;
					UILinkPointNavigator.Shortcuts.ItemSlotShouldHighlightAsSelected = hovering;
				}
				else
				{
					int index = entry.index;
					int? selectedRecipeIndex = this.parent._selectedRecipeIndex;
					ItemSlot.DrawSelectionHighlightForGridSlot = (index == selectedRecipeIndex.GetValueOrDefault() & selectedRecipeIndex != null);
					UILinkPointNavigator.Shortcuts.ItemSlotShouldHighlightAsSelected = false;
				}
				if (hovering)
				{
					this.parent._hoveredEntry = entry;
					this.parent.HandleCraftSlot(entry, 41);
				}
				ItemSlot.Draw(spriteBatch, ref createItem, context, pos, entry.Available ? Color.White : NewCraftingUI.DisabledSlotColor);
			}

			// Token: 0x0400636C RID: 25452
			private readonly NewCraftingUI parent;
		}

		// Token: 0x020005BA RID: 1466
		public interface RecipeFilter
		{
			// Token: 0x06003385 RID: 13189
			string GetWindowDescription();

			// Token: 0x06003386 RID: 13190
			bool Accepts(Recipe recipe);

			// Token: 0x06003387 RID: 13191
			bool CanRemainOpen();

			// Token: 0x06003388 RID: 13192
			bool Matches(NewCraftingUI.RecipeFilter other);
		}

		// Token: 0x020005BB RID: 1467
		public abstract class TileBasedRecipeFilter : NewCraftingUI.RecipeFilter
		{
			// Token: 0x06003389 RID: 13193 RVA: 0x005D63D0 File Offset: 0x005D45D0
			public TileBasedRecipeFilter(int tileType, int tileStyle)
			{
				this.tileType = tileType;
				this.tileStyle = tileStyle;
			}

			// Token: 0x0600338A RID: 13194 RVA: 0x005D63E8 File Offset: 0x005D45E8
			public string GetWindowDescription()
			{
				string mapObjectName = Lang.GetMapObjectName(MapHelper.TileToLookup(this.tileType, this.tileStyle));
				return Language.GetTextValue("CombineFormat.Crafting", mapObjectName);
			}

			// Token: 0x0600338B RID: 13195
			public abstract bool Accepts(Recipe recipe);

			// Token: 0x0600338C RID: 13196 RVA: 0x005D6417 File Offset: 0x005D4617
			public bool CanRemainOpen()
			{
				return Main.LocalPlayer.adjTile[this.tileType];
			}

			// Token: 0x0600338D RID: 13197 RVA: 0x005D642A File Offset: 0x005D462A
			public bool Matches(NewCraftingUI.RecipeFilter other)
			{
				return other is NewCraftingUI.TileBasedRecipeFilter && NewCraftingUI.TileBasedRecipeFilter.Matches(this, (NewCraftingUI.TileBasedRecipeFilter)other);
			}

			// Token: 0x0600338E RID: 13198 RVA: 0x005D6442 File Offset: 0x005D4642
			private static bool Matches(NewCraftingUI.TileBasedRecipeFilter a, NewCraftingUI.TileBasedRecipeFilter b)
			{
				return a.tileType == b.tileType && a.tileStyle == b.tileStyle;
			}

			// Token: 0x0400636D RID: 25453
			public readonly int tileType;

			// Token: 0x0400636E RID: 25454
			public readonly int tileStyle;
		}

		// Token: 0x020005BC RID: 1468
		public class CraftStationRecipeFilter : NewCraftingUI.TileBasedRecipeFilter
		{
			// Token: 0x0600338F RID: 13199 RVA: 0x005D6462 File Offset: 0x005D4662
			public CraftStationRecipeFilter(int tileType, int tileStyle) : base(tileType, tileStyle)
			{
				this.acceptTileTypes = new bool[(int)TileID.Count];
				this.AcceptTileType(tileType);
			}

			// Token: 0x06003390 RID: 13200 RVA: 0x005D6484 File Offset: 0x005D4684
			private void AcceptTileType(int tileType)
			{
				this.acceptTileTypes[tileType] = true;
				List<int> list = Recipe.TileCountsAs[tileType];
				if (list != null)
				{
					foreach (int tileType2 in list)
					{
						this.AcceptTileType(tileType2);
					}
				}
			}

			// Token: 0x06003391 RID: 13201 RVA: 0x005D64E8 File Offset: 0x005D46E8
			public override bool Accepts(Recipe recipe)
			{
				return recipe.DoesNotNeedTileOrLiquid || (recipe.requiredTile >= 0 && this.acceptTileTypes[recipe.requiredTile]);
			}

			// Token: 0x0400636F RID: 25455
			private bool[] acceptTileTypes;
		}

		// Token: 0x020005BD RID: 1469
		public class WaterSourceRecipeFilter : NewCraftingUI.TileBasedRecipeFilter
		{
			// Token: 0x06003392 RID: 13202 RVA: 0x005D650C File Offset: 0x005D470C
			public WaterSourceRecipeFilter(int tileType, int tileStyle) : base(tileType, tileStyle)
			{
			}

			// Token: 0x06003393 RID: 13203 RVA: 0x005D6516 File Offset: 0x005D4716
			public override bool Accepts(Recipe recipe)
			{
				return recipe.DoesNotNeedTileOrLiquid || recipe.needWater;
			}
		}
	}
}
