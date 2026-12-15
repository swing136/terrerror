using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Gamepad;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x020007F6 RID: 2038
	public class UIBestiaryTest : UIState
	{
		// Token: 0x06003EE7 RID: 16103 RVA: 0x00621AD8 File Offset: 0x0061FCD8
		public UIBestiaryTest(BestiaryDatabase database)
		{
			this._filterer.SetSearchFilterObject<Filters.BySearch>(new Filters.BySearch());
			this._originalEntriesList = new List<BestiaryEntry>(database.Entries);
			this._workingSetEntries = new List<BestiaryEntry>(this._originalEntriesList);
			this._filterer.AddFilters(database.Filters);
			this._sorter.AddSortSteps(database.SortSteps);
			this.BuildPage();
		}

		// Token: 0x06003EE8 RID: 16104 RVA: 0x00621B5B File Offset: 0x0061FD5B
		public void OnOpenPage()
		{
			this.UpdateBestiaryContents();
		}

		// Token: 0x06003EE9 RID: 16105 RVA: 0x00621B64 File Offset: 0x0061FD64
		private void BuildPage()
		{
			base.RemoveAllChildren();
			int num = true.ToInt() * 100;
			UIElement uielement = new UIElement();
			uielement.Width.Set(0f, 0.875f);
			uielement.MaxWidth.Set(800f + (float)num, 0f);
			uielement.MinWidth.Set(600f + (float)num, 0f);
			uielement.Top.Set(180f, 0f);
			uielement.Height.Set(-220f, 1f);
			uielement.HAlign = 0.5f;
			base.Append(uielement);
			this.MakeExitButton(uielement);
			UIPanel uipanel = new UIPanel();
			uipanel.Width.Set(0f, 1f);
			uipanel.Height.Set(-90f, 1f);
			uipanel.BackgroundColor = new Color(33, 43, 79) * 0.8f;
			uielement.Append(uipanel);
			uipanel.PaddingTop -= 4f;
			uipanel.PaddingBottom -= 4f;
			int num2 = 24;
			UIElement uielement2 = new UIElement
			{
				Width = new StyleDimension(0f, 1f),
				Height = new StyleDimension((float)num2, 0f),
				VAlign = 0f
			};
			uielement2.SetPadding(0f);
			uipanel.Append(uielement2);
			UIBestiaryEntryInfoPage uibestiaryEntryInfoPage = new UIBestiaryEntryInfoPage
			{
				Height = new StyleDimension(12f, 1f),
				HAlign = 1f
			};
			this.AddSortAndFilterButtons(uielement2, uibestiaryEntryInfoPage);
			UIWrappedSearchBar uiwrappedSearchBar = new UIWrappedSearchBar(new Action(this.GoBackFromVirtualKeyboard), null, UIWrappedSearchBar.ColorTheme.Blue)
			{
				Width = new StyleDimension(uibestiaryEntryInfoPage.Width.Pixels, 0f),
				HAlign = 1f
			};
			uiwrappedSearchBar.CustomOpenVirtualKeyboard = new Action<UIState>(IngameFancyUI.OpenUIState);
			uiwrappedSearchBar.OnSearchContentsChanged += this.OnSearchContentsChanged;
			uiwrappedSearchBar.SetSearchSnapPoint("SearchButton", 0, null, null);
			uiwrappedSearchBar.SetSearchCancelSnapPoint("SearchCancelButton", 0, null, null);
			uielement2.Append(uiwrappedSearchBar);
			int num3 = 20;
			UIElement uielement3 = new UIElement
			{
				Width = new StyleDimension(0f, 1f),
				Height = new StyleDimension((float)(-(float)num2 - 6 - num3), 1f),
				VAlign = 1f,
				Top = new StyleDimension((float)(-(float)num3), 0f)
			};
			uielement3.SetPadding(0f);
			uipanel.Append(uielement3);
			UIElement uielement4 = new UIElement
			{
				Width = new StyleDimension(0f, 1f),
				Height = new StyleDimension(20f, 0f),
				VAlign = 1f
			};
			uipanel.Append(uielement4);
			uielement4.SetPadding(0f);
			this.FillProgressBottomBar(uielement4);
			UIElement uielement5 = new UIElement
			{
				Width = new StyleDimension(-12f - uibestiaryEntryInfoPage.Width.Pixels, 1f),
				Height = new StyleDimension(-4f, 1f),
				VAlign = 1f
			};
			uielement3.Append(uielement5);
			uielement5.SetPadding(0f);
			this._bestiarySpace = uielement5;
			UIBestiaryEntryGrid uibestiaryEntryGrid = new UIBestiaryEntryGrid(this._workingSetEntries, new UIElement.MouseEvent(this.Click_SelectEntryButton));
			uielement5.Append(uibestiaryEntryGrid);
			this._entryGrid = uibestiaryEntryGrid;
			this._entryGrid.OnGridContentsChanged += this.UpdateBestiaryGridRange;
			uielement3.Append(uibestiaryEntryInfoPage);
			this._infoSpace = uibestiaryEntryInfoPage;
			this.AddBackAndForwardButtons(uielement2);
			this._sortingGrid = new UIBestiarySortingOptionsGrid(this._sorter);
			this._sortingGrid.OnLeftClick += this.Click_CloseSortingGrid;
			this._sortingGrid.OnClickingOption += this.UpdateBestiaryContents;
			this._filteringGrid = new UIBestiaryFilteringOptionsGrid(this._filterer);
			this._filteringGrid.OnLeftClick += this.Click_CloseFilteringGrid;
			this._filteringGrid.OnClickingOption += this.UpdateBestiaryContents;
			this._filteringGrid.SetupAvailabilityTest(this._originalEntriesList);
			this.UpdateBestiaryContents();
		}

		// Token: 0x06003EEA RID: 16106 RVA: 0x00621FCC File Offset: 0x006201CC
		private void FillProgressBottomBar(UIElement container)
		{
			UIText progressPercentText = new UIText("", 0.8f, false)
			{
				HAlign = 0f,
				VAlign = 1f,
				TextOriginX = 0f,
				TextOriginY = 0f
			};
			this._progressPercentText = progressPercentText;
			UIColoredSliderSimple uicoloredSliderSimple = new UIColoredSliderSimple
			{
				Width = new StyleDimension(0f, 1f),
				Height = new StyleDimension(15f, 0f),
				VAlign = 1f,
				FilledColor = new Color(51, 137, 255),
				EmptyColor = new Color(35, 43, 81),
				FillPercent = 0f
			};
			uicoloredSliderSimple.OnUpdate += this.ShowStats_Completion;
			this._unlocksProgressBar = uicoloredSliderSimple;
			container.Append(uicoloredSliderSimple);
		}

		// Token: 0x06003EEB RID: 16107 RVA: 0x006220AC File Offset: 0x006202AC
		private void ShowStats_Completion(UIElement element)
		{
			if (!element.IsMouseHovering)
			{
				return;
			}
			string completionPercentText = this.GetCompletionPercentText();
			Main.instance.MouseText(completionPercentText, 0, 0, -1, -1, -1, -1, 0);
		}

		// Token: 0x06003EEC RID: 16108 RVA: 0x006220DC File Offset: 0x006202DC
		private string GetCompletionPercentText()
		{
			string percent = Utils.PrettifyPercentDisplay(this.GetProgressPercent(), "P2");
			return Language.GetTextValueWith("BestiaryInfo.PercentCollected", new
			{
				Percent = percent
			});
		}

		// Token: 0x06003EED RID: 16109 RVA: 0x0062210A File Offset: 0x0062030A
		private float GetProgressPercent()
		{
			return this._progressReport.CompletionPercent;
		}

		// Token: 0x06003EEE RID: 16110 RVA: 0x0000B7AA File Offset: 0x000099AA
		private void EmptyInteraction(float input)
		{
		}

		// Token: 0x06003EEF RID: 16111 RVA: 0x0000B7AA File Offset: 0x000099AA
		private void EmptyInteraction2()
		{
		}

		// Token: 0x06003EF0 RID: 16112 RVA: 0x00622117 File Offset: 0x00620317
		private Color GetColorAtBlip(float percentile)
		{
			if (percentile < this.GetProgressPercent())
			{
				return new Color(51, 137, 255);
			}
			return new Color(35, 40, 83);
		}

		// Token: 0x06003EF1 RID: 16113 RVA: 0x00622140 File Offset: 0x00620340
		private void AddBackAndForwardButtons(UIElement innerTopContainer)
		{
			UIImageButton uiimageButton = new UIImageButton(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Button_Back", 1), null);
			uiimageButton.SetHoverImage(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Button_Border", 1), null);
			uiimageButton.SetVisibility(1f, 1f);
			uiimageButton.SetSnapPoint("BackPage", 0, null, null);
			this._entryGrid.MakeButtonGoByOffset(uiimageButton, -1);
			innerTopContainer.Append(uiimageButton);
			UIImageButton uiimageButton2 = new UIImageButton(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Button_Forward", 1), null)
			{
				Left = new StyleDimension(uiimageButton.Width.Pixels + 1f, 0f)
			};
			uiimageButton2.SetHoverImage(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Button_Border", 1), null);
			uiimageButton2.SetVisibility(1f, 1f);
			uiimageButton2.SetSnapPoint("NextPage", 0, null, null);
			this._entryGrid.MakeButtonGoByOffset(uiimageButton2, 1);
			innerTopContainer.Append(uiimageButton2);
			UIPanel uipanel = new UIPanel
			{
				Left = new StyleDimension(uiimageButton.Width.Pixels + 1f + uiimageButton2.Width.Pixels + 3f, 0f),
				Width = new StyleDimension(135f, 0f),
				Height = new StyleDimension(0f, 1f),
				VAlign = 0.5f
			};
			uipanel.BackgroundColor = new Color(35, 40, 83);
			uipanel.BorderColor = new Color(35, 40, 83);
			uipanel.SetPadding(0f);
			innerTopContainer.Append(uipanel);
			UIText uitext = new UIText("9000-9999 (9001)", 0.8f, false)
			{
				HAlign = 0.5f,
				VAlign = 0.5f
			};
			uipanel.Append(uitext);
			this._indexesRangeText = uitext;
		}

		// Token: 0x06003EF2 RID: 16114 RVA: 0x00622350 File Offset: 0x00620550
		private void AddSortAndFilterButtons(UIElement innerTopContainer, UIBestiaryEntryInfoPage infoSpace)
		{
			int num = 17;
			UIImageButton uiimageButton = new UIImageButton(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Button_Filtering", 1), null)
			{
				Left = new StyleDimension(-infoSpace.Width.Pixels - (float)num, 0f),
				HAlign = 1f
			};
			uiimageButton.SetHoverImage(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Button_Wide_Border", 1), null);
			uiimageButton.SetVisibility(1f, 1f);
			uiimageButton.SetSnapPoint("FilterButton", 0, null, null);
			uiimageButton.OnLeftClick += this.OpenOrCloseFilteringGrid;
			innerTopContainer.Append(uiimageButton);
			UIText uitext = new UIText("", 0.8f, false)
			{
				Left = new StyleDimension(34f, 0f),
				Top = new StyleDimension(2f, 0f),
				VAlign = 0.5f,
				TextOriginX = 0f,
				TextOriginY = 0f
			};
			uiimageButton.Append(uitext);
			this._filteringText = uitext;
			UIImageButton uiimageButton2 = new UIImageButton(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Button_Sorting", 1), null)
			{
				Left = new StyleDimension(-infoSpace.Width.Pixels - uiimageButton.Width.Pixels - 3f - (float)num, 0f),
				HAlign = 1f
			};
			uiimageButton2.SetHoverImage(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Button_Wide_Border", 1), null);
			uiimageButton2.SetVisibility(1f, 1f);
			uiimageButton2.SetSnapPoint("SortButton", 0, null, null);
			uiimageButton2.OnLeftClick += this.OpenOrCloseSortingOptions;
			innerTopContainer.Append(uiimageButton2);
			UIText uitext2 = new UIText("", 0.8f, false)
			{
				Left = new StyleDimension(34f, 0f),
				Top = new StyleDimension(2f, 0f),
				VAlign = 0.5f,
				TextOriginX = 0f,
				TextOriginY = 0f
			};
			uiimageButton2.Append(uitext2);
			this._sortingText = uitext2;
		}

		// Token: 0x06003EF3 RID: 16115 RVA: 0x006225AF File Offset: 0x006207AF
		private void GoBackFromVirtualKeyboard()
		{
			UserInterface.ActiveInstance.SetState(this);
			UILinkPointNavigator.ChangePoint(this.searchButtonLink.ID);
		}

		// Token: 0x06003EF4 RID: 16116 RVA: 0x006225CC File Offset: 0x006207CC
		private void OnSearchContentsChanged(string contents)
		{
			this._filterer.SetSearchFilter(contents);
			this.UpdateBestiaryContents();
		}

		// Token: 0x06003EF5 RID: 16117 RVA: 0x006225E0 File Offset: 0x006207E0
		private void FilterEntries()
		{
			this._workingSetEntries.Clear();
			this._workingSetEntries.AddRange(this._originalEntriesList.Where(new Func<BestiaryEntry, bool>(this._filterer.FitsFilter)));
		}

		// Token: 0x06003EF6 RID: 16118 RVA: 0x00622614 File Offset: 0x00620814
		private void SortEntries()
		{
			foreach (BestiaryEntry bestiaryEntry in this._workingSetEntries)
			{
				foreach (IBestiaryInfoElement bestiaryInfoElement in bestiaryEntry.Info)
				{
					IUpdateBeforeSorting updateBeforeSorting = bestiaryInfoElement as IUpdateBeforeSorting;
					if (updateBeforeSorting != null)
					{
						updateBeforeSorting.UpdateBeforeSorting();
					}
				}
			}
			this._workingSetEntries.Sort(this._sorter);
		}

		// Token: 0x06003EF7 RID: 16119 RVA: 0x006226B8 File Offset: 0x006208B8
		private void FillBestiarySpaceWithEntries()
		{
			if (this._entryGrid == null || this._entryGrid.Parent == null)
			{
				return;
			}
			this.DeselectEntryButton();
			this._progressReport = this.GetUnlockProgress();
			this._entryGrid.FillBestiarySpaceWithEntries();
		}

		// Token: 0x06003EF8 RID: 16120 RVA: 0x006226ED File Offset: 0x006208ED
		public void UpdateBestiaryGridRange()
		{
			this._indexesRangeText.SetText(this._entryGrid.GetRangeText());
		}

		// Token: 0x06003EF9 RID: 16121 RVA: 0x00622705 File Offset: 0x00620905
		public override void Recalculate()
		{
			base.Recalculate();
			this.FillBestiarySpaceWithEntries();
		}

		// Token: 0x06003EFA RID: 16122 RVA: 0x00622714 File Offset: 0x00620914
		private void GetEntriesToShow(out int maxEntriesWidth, out int maxEntriesHeight, out int maxEntriesToHave)
		{
			Rectangle rectangle = this._bestiarySpace.GetDimensions().ToRectangle();
			maxEntriesWidth = rectangle.Width / 72;
			maxEntriesHeight = rectangle.Height / 72;
			int num = 0;
			maxEntriesToHave = maxEntriesWidth * maxEntriesHeight - num;
		}

		// Token: 0x06003EFB RID: 16123 RVA: 0x00622758 File Offset: 0x00620958
		private void MakeExitButton(UIElement outerContainer)
		{
			UITextPanel<LocalizedText> uitextPanel = new UITextPanel<LocalizedText>(Language.GetText("UI.Back"), 0.7f, true)
			{
				Width = StyleDimension.FromPixelsAndPercent(-10f, 0.5f),
				Height = StyleDimension.FromPixels(50f),
				VAlign = 1f,
				HAlign = 0.5f,
				Top = StyleDimension.FromPixels(-25f)
			};
			uitextPanel.OnMouseOver += this.FadedMouseOver;
			uitextPanel.OnMouseOut += this.FadedMouseOut;
			uitextPanel.OnLeftMouseDown += this.Click_GoBack;
			uitextPanel.SetSnapPoint("ExitButton", 0, null, null);
			outerContainer.Append(uitextPanel);
		}

		// Token: 0x06003EFC RID: 16124 RVA: 0x00622821 File Offset: 0x00620A21
		private void Click_GoBack(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			if (Main.gameMenu)
			{
				Main.menuMode = 0;
				return;
			}
			IngameFancyUI.Close(true);
		}

		// Token: 0x06003EFD RID: 16125 RVA: 0x0062284C File Offset: 0x00620A4C
		private void OpenOrCloseSortingOptions(UIMouseEvent evt, UIElement listeningElement)
		{
			if (this._sortingGrid.Parent != null)
			{
				this.CloseSortingGrid();
				return;
			}
			this._bestiarySpace.RemoveChild(this._sortingGrid);
			this._bestiarySpace.RemoveChild(this._filteringGrid);
			this._bestiarySpace.Append(this._sortingGrid);
		}

		// Token: 0x06003EFE RID: 16126 RVA: 0x006228A4 File Offset: 0x00620AA4
		private void OpenOrCloseFilteringGrid(UIMouseEvent evt, UIElement listeningElement)
		{
			if (this._filteringGrid.Parent != null)
			{
				this.CloseFilteringGrid();
				return;
			}
			this._bestiarySpace.RemoveChild(this._sortingGrid);
			this._bestiarySpace.RemoveChild(this._filteringGrid);
			this._bestiarySpace.Append(this._filteringGrid);
		}

		// Token: 0x06003EFF RID: 16127 RVA: 0x006228FB File Offset: 0x00620AFB
		private void Click_CloseFilteringGrid(UIMouseEvent evt, UIElement listeningElement)
		{
			if (evt.Target != this._filteringGrid)
			{
				return;
			}
			this.CloseFilteringGrid();
		}

		// Token: 0x06003F00 RID: 16128 RVA: 0x00622912 File Offset: 0x00620B12
		private void CloseFilteringGrid()
		{
			this.UpdateBestiaryContents();
			this._bestiarySpace.RemoveChild(this._filteringGrid);
		}

		// Token: 0x06003F01 RID: 16129 RVA: 0x0062292C File Offset: 0x00620B2C
		private void UpdateBestiaryContents()
		{
			this._filteringGrid.UpdateAvailability();
			this._sortingText.SetText(this._sorter.GetDisplayName());
			this._filteringText.SetText(this._filterer.GetDisplayName());
			this.FilterEntries();
			this.SortEntries();
			this.FillBestiarySpaceWithEntries();
			this._progressReport = this.GetUnlockProgress();
			string completionPercentText = this.GetCompletionPercentText();
			this._progressPercentText.SetText(completionPercentText);
			this._unlocksProgressBar.FillPercent = this.GetProgressPercent();
		}

		// Token: 0x06003F02 RID: 16130 RVA: 0x006229B2 File Offset: 0x00620BB2
		private void Click_CloseSortingGrid(UIMouseEvent evt, UIElement listeningElement)
		{
			if (evt.Target != this._sortingGrid)
			{
				return;
			}
			this.CloseSortingGrid();
		}

		// Token: 0x06003F03 RID: 16131 RVA: 0x006229C9 File Offset: 0x00620BC9
		private void CloseSortingGrid()
		{
			this.UpdateBestiaryContents();
			this._bestiarySpace.RemoveChild(this._sortingGrid);
		}

		// Token: 0x06003F04 RID: 16132 RVA: 0x006229E4 File Offset: 0x00620BE4
		private void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BackgroundColor = new Color(73, 94, 171);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x06003F05 RID: 16133 RVA: 0x0061C7B1 File Offset: 0x0061A9B1
		private void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BackgroundColor = new Color(63, 82, 151) * 0.8f;
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x06003F06 RID: 16134 RVA: 0x00622A3C File Offset: 0x00620C3C
		private void Click_SelectEntryButton(UIMouseEvent evt, UIElement listeningElement)
		{
			UIBestiaryEntryButton uibestiaryEntryButton = (UIBestiaryEntryButton)listeningElement;
			if (uibestiaryEntryButton != null)
			{
				this.SelectEntryButton(uibestiaryEntryButton);
			}
		}

		// Token: 0x06003F07 RID: 16135 RVA: 0x00622A5C File Offset: 0x00620C5C
		private void SelectEntryButton(UIBestiaryEntryButton button)
		{
			this.DeselectEntryButton();
			this._selectedEntryButton = button;
			this._infoSpace.FillInfoForEntry(button.Entry, new ExtraBestiaryInfoPageInformation
			{
				BestiaryProgressReport = this._progressReport
			});
		}

		// Token: 0x06003F08 RID: 16136 RVA: 0x00622AA0 File Offset: 0x00620CA0
		private void DeselectEntryButton()
		{
			this._infoSpace.FillInfoForEntry(null, default(ExtraBestiaryInfoPageInformation));
		}

		// Token: 0x06003F09 RID: 16137 RVA: 0x00622AC4 File Offset: 0x00620CC4
		public BestiaryUnlockProgressReport GetUnlockProgress()
		{
			float num = 0f;
			int num2 = 0;
			List<BestiaryEntry> originalEntriesList = this._originalEntriesList;
			for (int i = 0; i < originalEntriesList.Count; i++)
			{
				int num3 = (originalEntriesList[i].UIInfoProvider.GetEntryUICollectionInfo().UnlockState > BestiaryEntryUnlockState.NotKnownAtAll_0) ? 1 : 0;
				num2++;
				num += (float)num3;
			}
			return new BestiaryUnlockProgressReport
			{
				EntriesTotal = num2,
				CompletionAmountTotal = num
			};
		}

		// Token: 0x06003F0A RID: 16138 RVA: 0x00622B34 File Offset: 0x00620D34
		public override void Draw(SpriteBatch spriteBatch)
		{
			base.Draw(spriteBatch);
			this.SetupGamepadPoints(spriteBatch);
		}

		// Token: 0x06003F0B RID: 16139 RVA: 0x00622B44 File Offset: 0x00620D44
		private void SetupGamepadPoints(SpriteBatch spriteBatch)
		{
			UILinkPointNavigator.Shortcuts.BackButtonCommand = 1;
			int num = 3000;
			int num2 = num;
			List<SnapPoint> snapPoints = this.GetSnapPoints();
			SnapPoint snap = null;
			SnapPoint snap2 = null;
			SnapPoint snap3 = null;
			SnapPoint snap4 = null;
			SnapPoint snap5 = null;
			SnapPoint snap6 = null;
			SnapPoint snap7 = null;
			for (int i = 0; i < snapPoints.Count; i++)
			{
				SnapPoint snapPoint = snapPoints[i];
				string name = snapPoint.Name;
				uint num3 = <PrivateImplementationDetails>.ComputeStringHash(name);
				if (num3 <= 1657550717U)
				{
					if (num3 != 345053417U)
					{
						if (num3 != 1199833137U)
						{
							if (num3 == 1657550717U)
							{
								if (name == "SearchButton")
								{
									snap5 = snapPoint;
								}
							}
						}
						else if (name == "ExitButton")
						{
							snap7 = snapPoint;
						}
					}
					else if (name == "BackPage")
					{
						snap = snapPoint;
					}
				}
				else if (num3 <= 2110454615U)
				{
					if (num3 != 2000630823U)
					{
						if (num3 == 2110454615U)
						{
							if (name == "SearchCancelButton")
							{
								snap6 = snapPoint;
							}
						}
					}
					else if (name == "FilterButton")
					{
						snap4 = snapPoint;
					}
				}
				else if (num3 != 2651393395U)
				{
					if (num3 == 4249290021U)
					{
						if (name == "SortButton")
						{
							snap3 = snapPoint;
						}
					}
				}
				else if (name == "NextPage")
				{
					snap2 = snapPoint;
				}
			}
			UILinkPoint uilinkPoint = this.MakeLinkPointFromSnapPoint(num2++, snap);
			UILinkPoint uilinkPoint2 = this.MakeLinkPointFromSnapPoint(num2++, snap2);
			UILinkPoint uilinkPoint3 = this.MakeLinkPointFromSnapPoint(num2++, snap7);
			UILinkPoint uilinkPoint4 = this.MakeLinkPointFromSnapPoint(num2++, snap4);
			UILinkPoint uilinkPoint5 = this.MakeLinkPointFromSnapPoint(num2++, snap3);
			this.searchButtonLink = this.MakeLinkPointFromSnapPoint(num2++, snap5);
			UILinkPoint rightSide = this.MakeLinkPointFromSnapPoint(num2++, snap6);
			this.PairLeftRight(uilinkPoint, uilinkPoint2);
			this.PairLeftRight(uilinkPoint2, uilinkPoint5);
			this.PairLeftRight(uilinkPoint5, uilinkPoint4);
			this.PairLeftRight(uilinkPoint4, this.searchButtonLink);
			this.PairLeftRight(this.searchButtonLink, rightSide);
			uilinkPoint3.Up = uilinkPoint2.ID;
			UILinkPoint[,] array = new UILinkPoint[1, 1];
			if (this._filteringGrid.Parent != null)
			{
				int num4;
				int num5;
				this.SetupPointsForFilterGrid(ref num2, snapPoints, out num4, out num5, out array);
				this.PairUpDown(uilinkPoint2, uilinkPoint3);
				this.PairUpDown(uilinkPoint, uilinkPoint3);
				for (int j = num4 - 1; j >= 0; j--)
				{
					UILinkPoint uilinkPoint6 = array[j, num5 - 1];
					if (uilinkPoint6 != null)
					{
						this.PairUpDown(uilinkPoint6, uilinkPoint3);
					}
					UILinkPoint uilinkPoint7 = array[j, num5 - 2];
					if (uilinkPoint7 != null && uilinkPoint6 == null)
					{
						this.PairUpDown(uilinkPoint7, uilinkPoint3);
					}
					UILinkPoint uilinkPoint8 = array[j, 0];
					if (uilinkPoint8 != null)
					{
						if (j < num4 - 3)
						{
							this.PairUpDown(uilinkPoint5, uilinkPoint8);
						}
						else
						{
							this.PairUpDown(uilinkPoint4, uilinkPoint8);
						}
					}
				}
			}
			else if (this._sortingGrid.Parent != null)
			{
				int num4;
				int num5;
				this.SetupPointsForSortingGrid(ref num2, snapPoints, out num4, out num5, out array);
				this.PairUpDown(uilinkPoint2, uilinkPoint3);
				this.PairUpDown(uilinkPoint, uilinkPoint3);
				for (int k = num4 - 1; k >= 0; k--)
				{
					UILinkPoint uilinkPoint9 = array[k, num5 - 1];
					if (uilinkPoint9 != null)
					{
						this.PairUpDown(uilinkPoint9, uilinkPoint3);
					}
					UILinkPoint uilinkPoint10 = array[k, 0];
					if (uilinkPoint10 != null)
					{
						this.PairUpDown(uilinkPoint4, uilinkPoint10);
						this.PairUpDown(uilinkPoint5, uilinkPoint10);
					}
				}
			}
			else if (this._entryGrid.Parent != null)
			{
				int num4;
				int num5;
				this.SetupPointsForEntryGrid(ref num2, snapPoints, out num4, out num5, out array);
				for (int l = 0; l < num4; l++)
				{
					if (num5 - 1 >= 0)
					{
						UILinkPoint uilinkPoint11 = array[l, num5 - 1];
						if (uilinkPoint11 != null)
						{
							this.PairUpDown(uilinkPoint11, uilinkPoint3);
						}
						if (num5 - 2 >= 0)
						{
							UILinkPoint uilinkPoint12 = array[l, num5 - 2];
							if (uilinkPoint12 != null && uilinkPoint11 == null)
							{
								this.PairUpDown(uilinkPoint12, uilinkPoint3);
							}
						}
					}
					UILinkPoint uilinkPoint13 = array[l, 0];
					if (uilinkPoint13 != null)
					{
						if (l < num4 / 2)
						{
							this.PairUpDown(uilinkPoint2, uilinkPoint13);
						}
						else if (l == num4 - 1)
						{
							this.PairUpDown(uilinkPoint4, uilinkPoint13);
						}
						else
						{
							this.PairUpDown(uilinkPoint5, uilinkPoint13);
						}
					}
				}
				UILinkPoint uilinkPoint14 = array[0, 0];
				if (uilinkPoint14 != null)
				{
					this.PairUpDown(uilinkPoint2, uilinkPoint14);
					this.PairUpDown(uilinkPoint, uilinkPoint14);
				}
				else
				{
					this.PairUpDown(uilinkPoint2, uilinkPoint3);
					this.PairUpDown(uilinkPoint, uilinkPoint3);
					this.PairUpDown(uilinkPoint4, uilinkPoint3);
					this.PairUpDown(uilinkPoint5, uilinkPoint3);
				}
			}
			List<UILinkPoint> list = new List<UILinkPoint>();
			for (int m = num; m < num2; m++)
			{
				list.Add(UILinkPointNavigator.Points[m]);
			}
			if (PlayerInput.UsingGamepadUI && UILinkPointNavigator.CurrentPoint >= num2)
			{
				this.MoveToVisuallyClosestPoint(list);
			}
		}

		// Token: 0x06003F0C RID: 16140 RVA: 0x00623000 File Offset: 0x00621200
		private void MoveToVisuallyClosestPoint(List<UILinkPoint> lostrefpoints)
		{
			Dictionary<int, UILinkPoint> points = UILinkPointNavigator.Points;
			Vector2 mouseScreen = Main.MouseScreen;
			UILinkPoint uilinkPoint = null;
			foreach (UILinkPoint uilinkPoint2 in lostrefpoints)
			{
				if (uilinkPoint == null || Vector2.Distance(mouseScreen, uilinkPoint.Position) > Vector2.Distance(mouseScreen, uilinkPoint2.Position))
				{
					uilinkPoint = uilinkPoint2;
				}
			}
			if (uilinkPoint != null)
			{
				UILinkPointNavigator.ChangePoint(uilinkPoint.ID);
			}
		}

		// Token: 0x06003F0D RID: 16141 RVA: 0x00623084 File Offset: 0x00621284
		private void SetupPointsForEntryGrid(ref int currentID, List<SnapPoint> pts, out int gridWidth, out int gridHeight, out UILinkPoint[,] gridPoints)
		{
			List<SnapPoint> orderedPointsByCategoryName = UIBestiaryTest.GetOrderedPointsByCategoryName(pts, "Entries");
			int num;
			this._entryGrid.GetEntriesToShow(out gridWidth, out gridHeight, out num);
			gridPoints = new UILinkPoint[gridWidth, gridHeight];
			for (int i = 0; i < orderedPointsByCategoryName.Count; i++)
			{
				int num2 = i % gridWidth;
				int num3 = i / gridWidth;
				UILinkPoint[,] array = gridPoints;
				int num4 = num2;
				int num5 = num3;
				int num6 = currentID;
				currentID = num6 + 1;
				array[num4, num5] = this.MakeLinkPointFromSnapPoint(num6, orderedPointsByCategoryName[i]);
			}
			for (int j = 0; j < gridWidth; j++)
			{
				for (int k = 0; k < gridHeight; k++)
				{
					UILinkPoint uilinkPoint = gridPoints[j, k];
					if (j < gridWidth - 1)
					{
						UILinkPoint uilinkPoint2 = gridPoints[j + 1, k];
						if (uilinkPoint != null && uilinkPoint2 != null)
						{
							this.PairLeftRight(uilinkPoint, uilinkPoint2);
						}
					}
					if (k < gridHeight - 1)
					{
						UILinkPoint uilinkPoint3 = gridPoints[j, k + 1];
						if (uilinkPoint != null && uilinkPoint3 != null)
						{
							this.PairUpDown(uilinkPoint, uilinkPoint3);
						}
					}
				}
			}
		}

		// Token: 0x06003F0E RID: 16142 RVA: 0x00623184 File Offset: 0x00621384
		private void SetupPointsForFilterGrid(ref int currentID, List<SnapPoint> pts, out int gridWidth, out int gridHeight, out UILinkPoint[,] gridPoints)
		{
			List<SnapPoint> orderedPointsByCategoryName = UIBestiaryTest.GetOrderedPointsByCategoryName(pts, "Filters");
			int num;
			this._filteringGrid.GetEntriesToShow(out gridWidth, out gridHeight, out num);
			gridPoints = new UILinkPoint[gridWidth, gridHeight];
			for (int i = 0; i < orderedPointsByCategoryName.Count; i++)
			{
				int num2 = i % gridWidth;
				int num3 = i / gridWidth;
				UILinkPoint[,] array = gridPoints;
				int num4 = num2;
				int num5 = num3;
				int num6 = currentID;
				currentID = num6 + 1;
				array[num4, num5] = this.MakeLinkPointFromSnapPoint(num6, orderedPointsByCategoryName[i]);
			}
			for (int j = 0; j < gridWidth; j++)
			{
				for (int k = 0; k < gridHeight; k++)
				{
					UILinkPoint uilinkPoint = gridPoints[j, k];
					if (j < gridWidth - 1)
					{
						UILinkPoint uilinkPoint2 = gridPoints[j + 1, k];
						if (uilinkPoint != null && uilinkPoint2 != null)
						{
							this.PairLeftRight(uilinkPoint, uilinkPoint2);
						}
					}
					if (k < gridHeight - 1)
					{
						UILinkPoint uilinkPoint3 = gridPoints[j, k + 1];
						if (uilinkPoint != null && uilinkPoint3 != null)
						{
							this.PairUpDown(uilinkPoint, uilinkPoint3);
						}
					}
				}
			}
		}

		// Token: 0x06003F0F RID: 16143 RVA: 0x00623284 File Offset: 0x00621484
		private void SetupPointsForSortingGrid(ref int currentID, List<SnapPoint> pts, out int gridWidth, out int gridHeight, out UILinkPoint[,] gridPoints)
		{
			List<SnapPoint> orderedPointsByCategoryName = UIBestiaryTest.GetOrderedPointsByCategoryName(pts, "SortSteps");
			int num;
			this._sortingGrid.GetEntriesToShow(out gridWidth, out gridHeight, out num);
			gridPoints = new UILinkPoint[gridWidth, gridHeight];
			for (int i = 0; i < orderedPointsByCategoryName.Count; i++)
			{
				int num2 = i % gridWidth;
				int num3 = i / gridWidth;
				UILinkPoint[,] array = gridPoints;
				int num4 = num2;
				int num5 = num3;
				int num6 = currentID;
				currentID = num6 + 1;
				array[num4, num5] = this.MakeLinkPointFromSnapPoint(num6, orderedPointsByCategoryName[i]);
			}
			for (int j = 0; j < gridWidth; j++)
			{
				for (int k = 0; k < gridHeight; k++)
				{
					UILinkPoint uilinkPoint = gridPoints[j, k];
					if (j < gridWidth - 1)
					{
						UILinkPoint uilinkPoint2 = gridPoints[j + 1, k];
						if (uilinkPoint != null && uilinkPoint2 != null)
						{
							this.PairLeftRight(uilinkPoint, uilinkPoint2);
						}
					}
					if (k < gridHeight - 1)
					{
						UILinkPoint uilinkPoint3 = gridPoints[j, k + 1];
						if (uilinkPoint != null && uilinkPoint3 != null)
						{
							this.PairUpDown(uilinkPoint, uilinkPoint3);
						}
					}
				}
			}
		}

		// Token: 0x06003F10 RID: 16144 RVA: 0x00623384 File Offset: 0x00621584
		private static List<SnapPoint> GetOrderedPointsByCategoryName(List<SnapPoint> pts, string name)
		{
			return (from x in pts
			where x.Name == name
			orderby x.Id
			select x).ToList<SnapPoint>();
		}

		// Token: 0x06003F11 RID: 16145 RVA: 0x006233D9 File Offset: 0x006215D9
		private void PairLeftRight(UILinkPoint leftSide, UILinkPoint rightSide)
		{
			leftSide.Right = rightSide.ID;
			rightSide.Left = leftSide.ID;
		}

		// Token: 0x06003F12 RID: 16146 RVA: 0x006233F3 File Offset: 0x006215F3
		private void PairUpDown(UILinkPoint upSide, UILinkPoint downSide)
		{
			upSide.Down = downSide.ID;
			downSide.Up = upSide.ID;
		}

		// Token: 0x06003F13 RID: 16147 RVA: 0x0062340D File Offset: 0x0062160D
		private UILinkPoint MakeLinkPointFromSnapPoint(int id, SnapPoint snap)
		{
			UILinkPointNavigator.SetPosition(id, snap.Position);
			UILinkPoint uilinkPoint = UILinkPointNavigator.Points[id];
			uilinkPoint.Unlink();
			return uilinkPoint;
		}

		// Token: 0x06003F14 RID: 16148 RVA: 0x0062342C File Offset: 0x0062162C
		public override void ScrollWheel(UIScrollWheelEvent evt)
		{
			base.ScrollWheel(evt);
			this._infoSpace.UpdateScrollbar(evt.ScrollWheelValue);
		}

		// Token: 0x06003F15 RID: 16149 RVA: 0x00623446 File Offset: 0x00621646
		public void TryMovingPages(int direction)
		{
			this._entryGrid.OffsetLibraryByPages(direction);
		}

		// Token: 0x04006B0D RID: 27405
		private UIElement _bestiarySpace;

		// Token: 0x04006B0E RID: 27406
		private UIBestiaryEntryInfoPage _infoSpace;

		// Token: 0x04006B0F RID: 27407
		private UIBestiaryEntryButton _selectedEntryButton;

		// Token: 0x04006B10 RID: 27408
		private List<BestiaryEntry> _originalEntriesList;

		// Token: 0x04006B11 RID: 27409
		private List<BestiaryEntry> _workingSetEntries;

		// Token: 0x04006B12 RID: 27410
		private UIText _indexesRangeText;

		// Token: 0x04006B13 RID: 27411
		private EntryFilterer<BestiaryEntry, IBestiaryEntryFilter> _filterer = new EntryFilterer<BestiaryEntry, IBestiaryEntryFilter>();

		// Token: 0x04006B14 RID: 27412
		private EntrySorter<BestiaryEntry, IBestiarySortStep> _sorter = new EntrySorter<BestiaryEntry, IBestiarySortStep>();

		// Token: 0x04006B15 RID: 27413
		private UIBestiaryEntryGrid _entryGrid;

		// Token: 0x04006B16 RID: 27414
		private UIBestiarySortingOptionsGrid _sortingGrid;

		// Token: 0x04006B17 RID: 27415
		private UIBestiaryFilteringOptionsGrid _filteringGrid;

		// Token: 0x04006B18 RID: 27416
		private UIText _sortingText;

		// Token: 0x04006B19 RID: 27417
		private UIText _filteringText;

		// Token: 0x04006B1A RID: 27418
		private BestiaryUnlockProgressReport _progressReport;

		// Token: 0x04006B1B RID: 27419
		private UIText _progressPercentText;

		// Token: 0x04006B1C RID: 27420
		private UIColoredSliderSimple _unlocksProgressBar;

		// Token: 0x04006B1D RID: 27421
		private UILinkPoint searchButtonLink;
	}
}
