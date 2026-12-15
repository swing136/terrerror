using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent.Creative;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Gamepad;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x020007F9 RID: 2041
	public class UICreativePowersMenu : UIState
	{
		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06003F1B RID: 16155 RVA: 0x0062347B File Offset: 0x0062167B
		public bool IsShowingResearchMenu
		{
			get
			{
				return this._mainCategory.CurrentOption == 2;
			}
		}

		// Token: 0x06003F1C RID: 16156 RVA: 0x0062348B File Offset: 0x0062168B
		public override void OnActivate()
		{
			this.InitializePage();
		}

		// Token: 0x06003F1D RID: 16157 RVA: 0x00623494 File Offset: 0x00621694
		private void InitializePage()
		{
			int num = 270;
			int num2 = 20;
			this._container = new UIElement
			{
				HAlign = 0f,
				VAlign = 0f,
				Width = new StyleDimension(0f, 1f),
				Height = new StyleDimension((float)(-(float)num - num2), 1f),
				Top = new StyleDimension((float)num, 0f)
			};
			base.Append(this._container);
			List<UIElement> buttons = this.CreateMainPowerStrip();
			PowerStripUIElement powerStripUIElement = new PowerStripUIElement("strip 0", buttons)
			{
				HAlign = 0f,
				VAlign = 0.5f,
				Left = new StyleDimension(20f, 0f)
			};
			powerStripUIElement.OnMouseOver += this.strip_OnMouseOver;
			powerStripUIElement.OnMouseOut += this.strip_OnMouseOut;
			this._mainPowerStrip = powerStripUIElement;
			List<UIElement> buttons2 = this.CreateTimePowerStrip();
			PowerStripUIElement powerStripUIElement2 = new PowerStripUIElement("strip 1", buttons2)
			{
				HAlign = 0f,
				VAlign = 0.5f,
				Left = new StyleDimension(80f, 0f)
			};
			powerStripUIElement2.OnMouseOver += this.strip_OnMouseOver;
			powerStripUIElement2.OnMouseOut += this.strip_OnMouseOut;
			this._timePowersStrip = powerStripUIElement2;
			List<UIElement> buttons3 = this.CreateWeatherPowerStrip();
			PowerStripUIElement powerStripUIElement3 = new PowerStripUIElement("strip 1", buttons3)
			{
				HAlign = 0f,
				VAlign = 0.5f,
				Left = new StyleDimension(80f, 0f)
			};
			powerStripUIElement3.OnMouseOver += this.strip_OnMouseOver;
			powerStripUIElement3.OnMouseOut += this.strip_OnMouseOut;
			this._weatherPowersStrip = powerStripUIElement3;
			List<UIElement> buttons4 = this.CreatePersonalPowerStrip();
			PowerStripUIElement powerStripUIElement4 = new PowerStripUIElement("strip 1", buttons4)
			{
				HAlign = 0f,
				VAlign = 0.5f,
				Left = new StyleDimension(80f, 0f)
			};
			powerStripUIElement4.OnMouseOver += this.strip_OnMouseOver;
			powerStripUIElement4.OnMouseOut += this.strip_OnMouseOut;
			this._personalPowersStrip = powerStripUIElement4;
			this._infiniteItemsWindow = new UICreativeInfiniteItemsDisplay
			{
				HAlign = 0f,
				VAlign = 0.5f,
				Left = new StyleDimension(80f, 0f),
				Width = new StyleDimension(480f, 0f),
				Height = new StyleDimension(-88f, 1f)
			};
			this.RefreshElementsOrder();
			base.OnUpdate += this.UICreativePowersMenu_OnUpdate;
		}

		// Token: 0x06003F1E RID: 16158 RVA: 0x00623744 File Offset: 0x00621944
		private List<UIElement> CreateMainPowerStrip()
		{
			UICreativePowersMenu.MenuTree<UICreativePowersMenu.OpenMainSubCategory> mainCategory = this._mainCategory;
			mainCategory.Buttons.Clear();
			List<UIElement> list = new List<UIElement>();
			CreativePowerUIElementRequestInfo info = new CreativePowerUIElementRequestInfo
			{
				PreferredButtonWidth = 40,
				PreferredButtonHeight = 40
			};
			GroupOptionButton<int> groupOptionButton = CreativePowersHelper.CreateCategoryButton<int>(info, 1, 0);
			groupOptionButton.Append(CreativePowersHelper.GetIconImage(CreativePowersHelper.CreativePowerIconLocations.ItemDuplication));
			groupOptionButton.OnLeftClick += this.MainCategoryButtonClick;
			groupOptionButton.OnUpdate += this.itemsWindowButton_OnUpdate;
			mainCategory.Buttons.Add(1, groupOptionButton);
			list.Add(groupOptionButton);
			this._infiniteItemsButton = groupOptionButton;
			GroupOptionButton<int> groupOptionButton2 = CreativePowersHelper.CreateCategoryButton<int>(info, 2, 0);
			groupOptionButton2.Append(CreativePowersHelper.GetIconImage(CreativePowersHelper.CreativePowerIconLocations.ItemResearch));
			groupOptionButton2.OnLeftClick += this.MainCategoryButtonClick;
			groupOptionButton2.OnUpdate += this.researchWindowButton_OnUpdate;
			mainCategory.Buttons.Add(2, groupOptionButton2);
			list.Add(groupOptionButton2);
			GroupOptionButton<int> groupOptionButton3 = CreativePowersHelper.CreateCategoryButton<int>(info, 3, 0);
			groupOptionButton3.Append(CreativePowersHelper.GetIconImage(CreativePowersHelper.CreativePowerIconLocations.TimeCategory));
			groupOptionButton3.OnLeftClick += this.MainCategoryButtonClick;
			groupOptionButton3.OnUpdate += this.timeCategoryButton_OnUpdate;
			mainCategory.Buttons.Add(3, groupOptionButton3);
			list.Add(groupOptionButton3);
			GroupOptionButton<int> groupOptionButton4 = CreativePowersHelper.CreateCategoryButton<int>(info, 4, 0);
			groupOptionButton4.Append(CreativePowersHelper.GetIconImage(CreativePowersHelper.CreativePowerIconLocations.WeatherCategory));
			groupOptionButton4.OnLeftClick += this.MainCategoryButtonClick;
			groupOptionButton4.OnUpdate += this.weatherCategoryButton_OnUpdate;
			mainCategory.Buttons.Add(4, groupOptionButton4);
			list.Add(groupOptionButton4);
			GroupOptionButton<int> groupOptionButton5 = CreativePowersHelper.CreateCategoryButton<int>(info, 6, 0);
			groupOptionButton5.Append(CreativePowersHelper.GetIconImage(CreativePowersHelper.CreativePowerIconLocations.PersonalCategory));
			groupOptionButton5.OnLeftClick += this.MainCategoryButtonClick;
			groupOptionButton5.OnUpdate += this.personalCategoryButton_OnUpdate;
			mainCategory.Buttons.Add(6, groupOptionButton5);
			list.Add(groupOptionButton5);
			CreativePowerManager.Instance.GetPower<CreativePowers.StopBiomeSpreadPower>().ProvidePowerButtons(info, list);
			GroupOptionButton<int> groupOptionButton6 = this.CreateSubcategoryButton<CreativePowers.DifficultySliderPower>(ref info, 1, "strip 1", 5, 0, mainCategory.Buttons, mainCategory.Sliders);
			groupOptionButton6.OnLeftClick += this.MainCategoryButtonClick;
			list.Add(groupOptionButton6);
			return list;
		}

		// Token: 0x06003F1F RID: 16159 RVA: 0x00623988 File Offset: 0x00621B88
		private static void CategoryButton_OnUpdate_DisplayTooltips(UIElement affectedElement, string categoryNameKey)
		{
			GroupOptionButton<int> groupOptionButton = affectedElement as GroupOptionButton<int>;
			if (affectedElement.IsMouseHovering)
			{
				string textValue = Language.GetTextValue(groupOptionButton.IsSelected ? (categoryNameKey + "Opened") : (categoryNameKey + "Closed"));
				CreativePowersHelper.AddDescriptionIfNeeded(ref textValue, categoryNameKey);
				Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
			}
		}

		// Token: 0x06003F20 RID: 16160 RVA: 0x006239E4 File Offset: 0x00621BE4
		private void itemsWindowButton_OnUpdate(UIElement affectedElement)
		{
			UICreativePowersMenu.CategoryButton_OnUpdate_DisplayTooltips(affectedElement, "CreativePowers.InfiniteItemsCategory");
		}

		// Token: 0x06003F21 RID: 16161 RVA: 0x006239F1 File Offset: 0x00621BF1
		private void researchWindowButton_OnUpdate(UIElement affectedElement)
		{
			UICreativePowersMenu.CategoryButton_OnUpdate_DisplayTooltips(affectedElement, "CreativePowers.ResearchItemsCategory");
		}

		// Token: 0x06003F22 RID: 16162 RVA: 0x006239FE File Offset: 0x00621BFE
		private void timeCategoryButton_OnUpdate(UIElement affectedElement)
		{
			UICreativePowersMenu.CategoryButton_OnUpdate_DisplayTooltips(affectedElement, "CreativePowers.TimeCategory");
		}

		// Token: 0x06003F23 RID: 16163 RVA: 0x00623A0B File Offset: 0x00621C0B
		private void weatherCategoryButton_OnUpdate(UIElement affectedElement)
		{
			UICreativePowersMenu.CategoryButton_OnUpdate_DisplayTooltips(affectedElement, "CreativePowers.WeatherCategory");
		}

		// Token: 0x06003F24 RID: 16164 RVA: 0x00623A18 File Offset: 0x00621C18
		private void personalCategoryButton_OnUpdate(UIElement affectedElement)
		{
			UICreativePowersMenu.CategoryButton_OnUpdate_DisplayTooltips(affectedElement, "CreativePowers.PersonalCategory");
		}

		// Token: 0x06003F25 RID: 16165 RVA: 0x00623A25 File Offset: 0x00621C25
		private void UICreativePowersMenu_OnUpdate(UIElement affectedElement)
		{
			if (this._hovered)
			{
				Main.LocalPlayer.mouseInterface = true;
			}
		}

		// Token: 0x06003F26 RID: 16166 RVA: 0x00623A3A File Offset: 0x00621C3A
		private void strip_OnMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			this._hovered = false;
		}

		// Token: 0x06003F27 RID: 16167 RVA: 0x00623A43 File Offset: 0x00621C43
		private void strip_OnMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			this._hovered = true;
		}

		// Token: 0x06003F28 RID: 16168 RVA: 0x00623A4C File Offset: 0x00621C4C
		private void MainCategoryButtonClick(UIMouseEvent evt, UIElement listeningElement)
		{
			GroupOptionButton<int> groupOptionButton = listeningElement as GroupOptionButton<int>;
			this.ToggleMainCategory(groupOptionButton.OptionValue);
			this.RefreshElementsOrder();
		}

		// Token: 0x06003F29 RID: 16169 RVA: 0x00623A72 File Offset: 0x00621C72
		private void ToggleMainCategory(int option)
		{
			this.ToggleCategory<UICreativePowersMenu.OpenMainSubCategory>(this._mainCategory, option, UICreativePowersMenu.OpenMainSubCategory.None);
		}

		// Token: 0x06003F2A RID: 16170 RVA: 0x00623A82 File Offset: 0x00621C82
		private void ToggleWeatherCategory(int option)
		{
			this.ToggleCategory<UICreativePowersMenu.WeatherSubcategory>(this._weatherCategory, option, UICreativePowersMenu.WeatherSubcategory.None);
		}

		// Token: 0x06003F2B RID: 16171 RVA: 0x00623A92 File Offset: 0x00621C92
		private void ToggleTimeCategory(int option)
		{
			this.ToggleCategory<UICreativePowersMenu.TimeSubcategory>(this._timeCategory, option, UICreativePowersMenu.TimeSubcategory.None);
		}

		// Token: 0x06003F2C RID: 16172 RVA: 0x00623AA2 File Offset: 0x00621CA2
		private void TogglePersonalCategory(int option)
		{
			this.ToggleCategory<UICreativePowersMenu.PersonalSubcategory>(this._personalCategory, option, UICreativePowersMenu.PersonalSubcategory.None);
		}

		// Token: 0x06003F2D RID: 16173 RVA: 0x00623AB2 File Offset: 0x00621CB2
		public void SacrificeWhatsInResearchMenu()
		{
			this._infiniteItemsWindow.SacrificeWhatYouCan();
		}

		// Token: 0x06003F2E RID: 16174 RVA: 0x00623ABF File Offset: 0x00621CBF
		public void StopPlayingResearchAnimations()
		{
			this._infiniteItemsWindow.StopPlayingAnimation();
		}

		// Token: 0x06003F2F RID: 16175 RVA: 0x00623ACC File Offset: 0x00621CCC
		private void ToggleCategory<TEnum>(UICreativePowersMenu.MenuTree<TEnum> tree, int option, TEnum defaultOption) where TEnum : struct, IConvertible
		{
			if (tree.CurrentOption == option)
			{
				option = defaultOption.ToInt32(null);
			}
			tree.CurrentOption = option;
			foreach (GroupOptionButton<int> groupOptionButton in tree.Buttons.Values)
			{
				groupOptionButton.SetCurrentOption(option);
			}
		}

		// Token: 0x06003F30 RID: 16176 RVA: 0x00623B44 File Offset: 0x00621D44
		private List<UIElement> CreateTimePowerStrip()
		{
			UICreativePowersMenu.MenuTree<UICreativePowersMenu.TimeSubcategory> timeCategory = this._timeCategory;
			List<UIElement> list = new List<UIElement>();
			CreativePowerUIElementRequestInfo info = new CreativePowerUIElementRequestInfo
			{
				PreferredButtonWidth = 40,
				PreferredButtonHeight = 40
			};
			CreativePowerManager.Instance.GetPower<CreativePowers.FreezeTime>().ProvidePowerButtons(info, list);
			CreativePowerManager.Instance.GetPower<CreativePowers.StartDayImmediately>().ProvidePowerButtons(info, list);
			CreativePowerManager.Instance.GetPower<CreativePowers.StartNoonImmediately>().ProvidePowerButtons(info, list);
			CreativePowerManager.Instance.GetPower<CreativePowers.StartNightImmediately>().ProvidePowerButtons(info, list);
			CreativePowerManager.Instance.GetPower<CreativePowers.StartMidnightImmediately>().ProvidePowerButtons(info, list);
			GroupOptionButton<int> groupOptionButton = this.CreateSubcategoryButton<CreativePowers.ModifyTimeRate>(ref info, 2, "strip 2", 1, 0, timeCategory.Buttons, timeCategory.Sliders);
			groupOptionButton.OnLeftClick += this.TimeCategoryButtonClick;
			list.Add(groupOptionButton);
			return list;
		}

		// Token: 0x06003F31 RID: 16177 RVA: 0x00623C08 File Offset: 0x00621E08
		private List<UIElement> CreatePersonalPowerStrip()
		{
			UICreativePowersMenu.MenuTree<UICreativePowersMenu.PersonalSubcategory> personalCategory = this._personalCategory;
			List<UIElement> list = new List<UIElement>();
			CreativePowerUIElementRequestInfo info = new CreativePowerUIElementRequestInfo
			{
				PreferredButtonWidth = 40,
				PreferredButtonHeight = 40
			};
			CreativePowerManager.Instance.GetPower<CreativePowers.GodmodePower>().ProvidePowerButtons(info, list);
			CreativePowerManager.Instance.GetPower<CreativePowers.FarPlacementRangePower>().ProvidePowerButtons(info, list);
			GroupOptionButton<int> groupOptionButton = this.CreateSubcategoryButton<CreativePowers.SpawnRateSliderPerPlayerPower>(ref info, 2, "strip 2", 1, 0, personalCategory.Buttons, personalCategory.Sliders);
			groupOptionButton.OnLeftClick += this.PersonalCategoryButtonClick;
			list.Add(groupOptionButton);
			return list;
		}

		// Token: 0x06003F32 RID: 16178 RVA: 0x00623C98 File Offset: 0x00621E98
		private List<UIElement> CreateWeatherPowerStrip()
		{
			UICreativePowersMenu.MenuTree<UICreativePowersMenu.WeatherSubcategory> weatherCategory = this._weatherCategory;
			List<UIElement> list = new List<UIElement>();
			CreativePowerUIElementRequestInfo info = new CreativePowerUIElementRequestInfo
			{
				PreferredButtonWidth = 40,
				PreferredButtonHeight = 40
			};
			GroupOptionButton<int> groupOptionButton = this.CreateSubcategoryButton<CreativePowers.ModifyWindDirectionAndStrength>(ref info, 2, "strip 2", 1, 0, weatherCategory.Buttons, weatherCategory.Sliders);
			groupOptionButton.OnLeftClick += this.WeatherCategoryButtonClick;
			list.Add(groupOptionButton);
			CreativePowerManager.Instance.GetPower<CreativePowers.FreezeWindDirectionAndStrength>().ProvidePowerButtons(info, list);
			GroupOptionButton<int> groupOptionButton2 = this.CreateSubcategoryButton<CreativePowers.ModifyRainPower>(ref info, 2, "strip 2", 2, 0, weatherCategory.Buttons, weatherCategory.Sliders);
			groupOptionButton2.OnLeftClick += this.WeatherCategoryButtonClick;
			list.Add(groupOptionButton2);
			CreativePowerManager.Instance.GetPower<CreativePowers.FreezeRainPower>().ProvidePowerButtons(info, list);
			return list;
		}

		// Token: 0x06003F33 RID: 16179 RVA: 0x00623D64 File Offset: 0x00621F64
		private GroupOptionButton<int> CreateSubcategoryButton<T>(ref CreativePowerUIElementRequestInfo request, int subcategoryDepth, string subcategoryName, int subcategoryIndex, int currentSelectedInSubcategory, Dictionary<int, GroupOptionButton<int>> subcategoryButtons, Dictionary<int, UIElement> slidersSet) where T : ICreativePower, IProvideSliderElement, IPowerSubcategoryElement
		{
			T power = CreativePowerManager.Instance.GetPower<T>();
			UIElement uielement = power.ProvideSlider();
			uielement.Left = new StyleDimension((float)(20 + subcategoryDepth * 60), 0f);
			slidersSet[subcategoryIndex] = uielement;
			uielement.SetSnapPoint(subcategoryName, 0, new Vector2?(new Vector2(0f, 0.5f)), new Vector2?(new Vector2(28f, 0f)));
			GroupOptionButton<int> optionButton = power.GetOptionButton(request, subcategoryIndex, currentSelectedInSubcategory);
			subcategoryButtons[subcategoryIndex] = optionButton;
			CreativePowersHelper.UpdateUnlockStateByPower(power, optionButton, CreativePowersHelper.CommonSelectedColor);
			return optionButton;
		}

		// Token: 0x06003F34 RID: 16180 RVA: 0x00623E10 File Offset: 0x00622010
		private void WeatherCategoryButtonClick(UIMouseEvent evt, UIElement listeningElement)
		{
			GroupOptionButton<int> groupOptionButton = listeningElement as GroupOptionButton<int>;
			int optionValue = groupOptionButton.OptionValue;
			if (optionValue != 1)
			{
				if (optionValue == 2 && !CreativePowerManager.Instance.GetPower<CreativePowers.ModifyRainPower>().GetIsUnlocked())
				{
					return;
				}
			}
			else if (!CreativePowerManager.Instance.GetPower<CreativePowers.ModifyWindDirectionAndStrength>().GetIsUnlocked())
			{
				return;
			}
			this.ToggleWeatherCategory(groupOptionButton.OptionValue);
			this.RefreshElementsOrder();
		}

		// Token: 0x06003F35 RID: 16181 RVA: 0x00623E6C File Offset: 0x0062206C
		private void TimeCategoryButtonClick(UIMouseEvent evt, UIElement listeningElement)
		{
			GroupOptionButton<int> groupOptionButton = listeningElement as GroupOptionButton<int>;
			int optionValue = groupOptionButton.OptionValue;
			if (optionValue == 1 && !CreativePowerManager.Instance.GetPower<CreativePowers.ModifyTimeRate>().GetIsUnlocked())
			{
				return;
			}
			this.ToggleTimeCategory(groupOptionButton.OptionValue);
			this.RefreshElementsOrder();
		}

		// Token: 0x06003F36 RID: 16182 RVA: 0x00623EB0 File Offset: 0x006220B0
		private void PersonalCategoryButtonClick(UIMouseEvent evt, UIElement listeningElement)
		{
			GroupOptionButton<int> groupOptionButton = listeningElement as GroupOptionButton<int>;
			int optionValue = groupOptionButton.OptionValue;
			if (optionValue == 1 && !CreativePowerManager.Instance.GetPower<CreativePowers.SpawnRateSliderPerPlayerPower>().GetIsUnlocked())
			{
				return;
			}
			this.TogglePersonalCategory(groupOptionButton.OptionValue);
			this.RefreshElementsOrder();
		}

		// Token: 0x06003F37 RID: 16183 RVA: 0x00623EF4 File Offset: 0x006220F4
		private void RefreshElementsOrder()
		{
			this._container.RemoveAllChildren();
			this._container.Append(this._mainPowerStrip);
			UIElement element = null;
			UICreativePowersMenu.MenuTree<UICreativePowersMenu.OpenMainSubCategory> mainCategory = this._mainCategory;
			if (mainCategory.Sliders.TryGetValue(mainCategory.CurrentOption, out element))
			{
				this._container.Append(element);
			}
			if (mainCategory.CurrentOption == 1)
			{
				Main.LocalPlayerCreativeTracker.ItemSacrifices.DismissNewlyUnlockedFromTeamMatesIcon();
				this._infiniteItemsWindow.SetPageTypeToShow(UICreativeInfiniteItemsDisplay.InfiniteItemsDisplayPage.InfiniteItemsPickup);
				this._container.Append(this._infiniteItemsWindow);
			}
			if (mainCategory.CurrentOption == 2)
			{
				this._infiniteItemsWindow.SetPageTypeToShow(UICreativeInfiniteItemsDisplay.InfiniteItemsDisplayPage.InfiniteItemsResearch);
				this._container.Append(this._infiniteItemsWindow);
			}
			if (mainCategory.CurrentOption == 3)
			{
				this._container.Append(this._timePowersStrip);
				UICreativePowersMenu.MenuTree<UICreativePowersMenu.TimeSubcategory> timeCategory = this._timeCategory;
				if (timeCategory.Sliders.TryGetValue(timeCategory.CurrentOption, out element))
				{
					this._container.Append(element);
				}
			}
			if (mainCategory.CurrentOption == 4)
			{
				this._container.Append(this._weatherPowersStrip);
				UICreativePowersMenu.MenuTree<UICreativePowersMenu.WeatherSubcategory> weatherCategory = this._weatherCategory;
				if (weatherCategory.Sliders.TryGetValue(weatherCategory.CurrentOption, out element))
				{
					this._container.Append(element);
				}
			}
			if (mainCategory.CurrentOption == 6)
			{
				this._container.Append(this._personalPowersStrip);
				UICreativePowersMenu.MenuTree<UICreativePowersMenu.PersonalSubcategory> personalCategory = this._personalCategory;
				if (personalCategory.Sliders.TryGetValue(personalCategory.CurrentOption, out element))
				{
					this._container.Append(element);
				}
			}
		}

		// Token: 0x06003F38 RID: 16184 RVA: 0x0062406C File Offset: 0x0062226C
		public override void Draw(SpriteBatch spriteBatch)
		{
			base.Draw(spriteBatch);
			if (Main.LocalPlayerCreativeTracker.ItemSacrifices.AnyNewUnlocksFromTeammates)
			{
				Rectangle hitbox = this._infiniteItemsButton.GetDimensions().ToRectangle();
				Utils.DrawNotificationIcon(spriteBatch, hitbox, 1f, false);
			}
			this.SetupGamepadPoints();
		}

		// Token: 0x06003F39 RID: 16185 RVA: 0x006240B8 File Offset: 0x006222B8
		private void SetupGamepadPoints()
		{
			int num = 10000;
			List<SnapPoint> snapPoints = this.GetSnapPoints();
			List<SnapPoint> orderedPointsByCategoryName = this._helper.GetOrderedPointsByCategoryName(snapPoints, "strip 0");
			List<SnapPoint> orderedPointsByCategoryName2 = this._helper.GetOrderedPointsByCategoryName(snapPoints, "strip 1");
			List<SnapPoint> orderedPointsByCategoryName3 = this._helper.GetOrderedPointsByCategoryName(snapPoints, "strip 2");
			UILinkPoint[] array = null;
			UILinkPoint[] array2 = null;
			UILinkPoint[] array3 = null;
			if (orderedPointsByCategoryName.Count > 0)
			{
				array = this._helper.CreateUILinkStripVertical(ref num, orderedPointsByCategoryName);
			}
			if (orderedPointsByCategoryName2.Count > 0)
			{
				array2 = this._helper.CreateUILinkStripVertical(ref num, orderedPointsByCategoryName2);
			}
			if (orderedPointsByCategoryName3.Count > 0)
			{
				array3 = this._helper.CreateUILinkStripVertical(ref num, orderedPointsByCategoryName3);
			}
			if (array != null && array2 != null)
			{
				this._helper.LinkVerticalStrips(array, array2, (array.Length - array2.Length) / 2);
			}
			if (array2 != null && array3 != null)
			{
				this._helper.LinkVerticalStrips(array2, array3, (array.Length - array2.Length) / 2);
			}
			UILinkPoint uilinkPoint = null;
			UILinkPoint uilinkPoint2 = null;
			UILinkPoint uilinkPoint3 = null;
			for (int i = 0; i < snapPoints.Count; i++)
			{
				SnapPoint snapPoint = snapPoints[i];
				string name = snapPoint.Name;
				if (!(name == "CreativeSacrificeConfirm"))
				{
					if (!(name == "CreativeInfinitesSearch"))
					{
						if (name == "CreativeInfinitesSearchCancel")
						{
							uilinkPoint3 = this._helper.MakeLinkPointFromSnapPoint(num++, snapPoint);
						}
					}
					else
					{
						uilinkPoint2 = this._helper.MakeLinkPointFromSnapPoint(num++, snapPoint);
					}
				}
				else
				{
					uilinkPoint = this._helper.MakeLinkPointFromSnapPoint(num++, snapPoint);
				}
			}
			UILinkPoint uilinkPoint4 = UILinkPointNavigator.Points[15000];
			List<SnapPoint> orderedPointsByCategoryName4 = this._helper.GetOrderedPointsByCategoryName(snapPoints, "CreativeInfinitesFilter");
			if (orderedPointsByCategoryName4.Count > 0)
			{
				UILinkPoint[] array4 = this._helper.CreateUILinkStripHorizontal(ref num, orderedPointsByCategoryName4);
				if (uilinkPoint2 != null)
				{
					uilinkPoint2.Up = array4[0].ID;
					for (int j = 0; j < array4.Length; j++)
					{
						array4[j].Down = uilinkPoint2.ID;
					}
				}
				if (uilinkPoint3 != null)
				{
					uilinkPoint3.Up = array4[0].ID;
				}
			}
			this._helper.PairLeftRight(uilinkPoint2, uilinkPoint3);
			List<SnapPoint> orderedPointsByCategoryName5 = this._helper.GetOrderedPointsByCategoryName(snapPoints, "DynamicItemCollectionSlot");
			UILinkPoint[,] array5 = null;
			if (orderedPointsByCategoryName5.Count > 0)
			{
				array5 = this._helper.CreateUILinkPointGrid(ref num, orderedPointsByCategoryName5, this._infiniteItemsWindow.GetItemsPerLine(), uilinkPoint2, array[0], null, null);
				this._helper.KeepCurrentPointInRangeAfterGridScroll(array5);
				this._helper.LinkVerticalStripRightSideToSingle(array, array5[0, 0]);
			}
			else if (uilinkPoint2 != null)
			{
				this._helper.LinkVerticalStripRightSideToSingle(array, uilinkPoint2);
			}
			if (array5 != null)
			{
				if (uilinkPoint2 != null)
				{
					this._helper.PairUpDown(uilinkPoint2, array5[0, 0]);
				}
				if (uilinkPoint3 != null)
				{
					uilinkPoint3.Down = array5[0, 0].ID;
				}
			}
			if (uilinkPoint4 != null && this.IsShowingResearchMenu)
			{
				this._helper.LinkVerticalStripRightSideToSingle(array, uilinkPoint4);
			}
			if (uilinkPoint != null)
			{
				this._helper.PairUpDown(uilinkPoint4, uilinkPoint);
				uilinkPoint.Left = array[0].ID;
			}
			if (Main.CreativeMenu.GamepadMoveToSearchButtonHack)
			{
				Main.CreativeMenu.GamepadMoveToSearchButtonHack = false;
				if (uilinkPoint2 != null)
				{
					UILinkPointNavigator.ChangePoint(uilinkPoint2.ID);
				}
			}
		}

		// Token: 0x04006B21 RID: 27425
		private bool _hovered;

		// Token: 0x04006B22 RID: 27426
		private PowerStripUIElement _mainPowerStrip;

		// Token: 0x04006B23 RID: 27427
		private PowerStripUIElement _timePowersStrip;

		// Token: 0x04006B24 RID: 27428
		private PowerStripUIElement _weatherPowersStrip;

		// Token: 0x04006B25 RID: 27429
		private PowerStripUIElement _personalPowersStrip;

		// Token: 0x04006B26 RID: 27430
		private UICreativeInfiniteItemsDisplay _infiniteItemsWindow;

		// Token: 0x04006B27 RID: 27431
		private UIElement _infiniteItemsButton;

		// Token: 0x04006B28 RID: 27432
		private UIElement _container;

		// Token: 0x04006B29 RID: 27433
		private UICreativePowersMenu.MenuTree<UICreativePowersMenu.OpenMainSubCategory> _mainCategory = new UICreativePowersMenu.MenuTree<UICreativePowersMenu.OpenMainSubCategory>(UICreativePowersMenu.OpenMainSubCategory.None);

		// Token: 0x04006B2A RID: 27434
		private UICreativePowersMenu.MenuTree<UICreativePowersMenu.WeatherSubcategory> _weatherCategory = new UICreativePowersMenu.MenuTree<UICreativePowersMenu.WeatherSubcategory>(UICreativePowersMenu.WeatherSubcategory.None);

		// Token: 0x04006B2B RID: 27435
		private UICreativePowersMenu.MenuTree<UICreativePowersMenu.TimeSubcategory> _timeCategory = new UICreativePowersMenu.MenuTree<UICreativePowersMenu.TimeSubcategory>(UICreativePowersMenu.TimeSubcategory.None);

		// Token: 0x04006B2C RID: 27436
		private UICreativePowersMenu.MenuTree<UICreativePowersMenu.PersonalSubcategory> _personalCategory = new UICreativePowersMenu.MenuTree<UICreativePowersMenu.PersonalSubcategory>(UICreativePowersMenu.PersonalSubcategory.None);

		// Token: 0x04006B2D RID: 27437
		private const int INITIAL_LEFT_PIXELS = 20;

		// Token: 0x04006B2E RID: 27438
		private const int LEFT_PIXELS_PER_STRIP_DEPTH = 60;

		// Token: 0x04006B2F RID: 27439
		private const string STRIP_MAIN = "strip 0";

		// Token: 0x04006B30 RID: 27440
		private const string STRIP_DEPTH_1 = "strip 1";

		// Token: 0x04006B31 RID: 27441
		private const string STRIP_DEPTH_2 = "strip 2";

		// Token: 0x04006B32 RID: 27442
		private UIGamepadHelper _helper;

		// Token: 0x020007FA RID: 2042
		private class MenuTree<TEnum> where TEnum : struct, IConvertible
		{
			// Token: 0x06003F3B RID: 16187 RVA: 0x00624436 File Offset: 0x00622636
			public MenuTree(TEnum defaultValue)
			{
				this.CurrentOption = defaultValue.ToInt32(null);
			}

			// Token: 0x04006B33 RID: 27443
			public int CurrentOption;

			// Token: 0x04006B34 RID: 27444
			public Dictionary<int, GroupOptionButton<int>> Buttons = new Dictionary<int, GroupOptionButton<int>>();

			// Token: 0x04006B35 RID: 27445
			public Dictionary<int, UIElement> Sliders = new Dictionary<int, UIElement>();
		}

		// Token: 0x020007FB RID: 2043
		private enum OpenMainSubCategory
		{
			// Token: 0x04006B37 RID: 27447
			None,
			// Token: 0x04006B38 RID: 27448
			InfiniteItems,
			// Token: 0x04006B39 RID: 27449
			ResearchWindow,
			// Token: 0x04006B3A RID: 27450
			Time,
			// Token: 0x04006B3B RID: 27451
			Weather,
			// Token: 0x04006B3C RID: 27452
			EnemyStrengthSlider,
			// Token: 0x04006B3D RID: 27453
			PersonalPowers
		}

		// Token: 0x020007FC RID: 2044
		private enum WeatherSubcategory
		{
			// Token: 0x04006B3F RID: 27455
			None,
			// Token: 0x04006B40 RID: 27456
			WindSlider,
			// Token: 0x04006B41 RID: 27457
			RainSlider
		}

		// Token: 0x020007FD RID: 2045
		private enum TimeSubcategory
		{
			// Token: 0x04006B43 RID: 27459
			None,
			// Token: 0x04006B44 RID: 27460
			TimeRate
		}

		// Token: 0x020007FE RID: 2046
		private enum PersonalSubcategory
		{
			// Token: 0x04006B46 RID: 27462
			None,
			// Token: 0x04006B47 RID: 27463
			EnemySpawnRateSlider
		}
	}
}
