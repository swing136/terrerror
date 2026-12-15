using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.Graphics.Renderers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000674 RID: 1652
	public class UICreativeInfiniteItemsDisplay : UIElement
	{
		// Token: 0x06003A33 RID: 14899 RVA: 0x006113A8 File Offset: 0x0060F5A8
		public UICreativeInfiniteItemsDisplay()
		{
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
			this._sorter = new EntrySorter<Item, ICreativeItemSortStep>();
			this._sorter.AddSortSteps(new List<ICreativeItemSortStep>
			{
				new SortingSteps.ByUnlockStatus(),
				new SortingSteps.ByCreativeSortingId(),
				new SortingSteps.Alphabetical()
			});
			this.BuildPage();
		}

		// Token: 0x06003A34 RID: 14900 RVA: 0x006114E4 File Offset: 0x0060F6E4
		private void BuildPage()
		{
			this._lastCheckedVersionForEdits = -1;
			base.RemoveAllChildren();
			base.SetPadding(0f);
			UIElement uielement = new UIElement
			{
				Width = StyleDimension.Fill,
				Height = StyleDimension.Fill
			};
			uielement.SetPadding(0f);
			this._containerInfinites = uielement;
			UIElement uielement2 = new UIElement
			{
				Width = StyleDimension.Fill,
				Height = StyleDimension.Fill
			};
			uielement2.SetPadding(0f);
			this._containerSacrifice = uielement2;
			this.BuildInfinitesMenuContents(uielement);
			this.BuildSacrificeMenuContents(uielement2);
			this.UpdateContents();
			base.OnUpdate += this.UICreativeInfiniteItemsDisplay_OnUpdate;
		}

		// Token: 0x06003A35 RID: 14901 RVA: 0x0061158B File Offset: 0x0060F78B
		private void Hover_OnUpdate(UIElement affectedElement)
		{
			if (this._hovered)
			{
				Main.LocalPlayer.mouseInterface = true;
			}
		}

		// Token: 0x06003A36 RID: 14902 RVA: 0x006115A0 File Offset: 0x0060F7A0
		private void Hover_OnMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			this._hovered = false;
		}

		// Token: 0x06003A37 RID: 14903 RVA: 0x006115A9 File Offset: 0x0060F7A9
		private void Hover_OnMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			this._hovered = true;
		}

		// Token: 0x06003A38 RID: 14904 RVA: 0x006115B2 File Offset: 0x0060F7B2
		private static UIPanel CreateBasicPanel()
		{
			UIPanel uipanel = new UIPanel();
			UICreativeInfiniteItemsDisplay.SetBasicSizesForCreativeSacrificeOrInfinitesPanel(uipanel);
			uipanel.BackgroundColor *= 0.8f;
			uipanel.BorderColor *= 0.8f;
			return uipanel;
		}

		// Token: 0x06003A39 RID: 14905 RVA: 0x006115EC File Offset: 0x0060F7EC
		private static void SetBasicSizesForCreativeSacrificeOrInfinitesPanel(UIElement element)
		{
			element.Width = new StyleDimension(0f, 1f);
			element.Height = new StyleDimension(-38f, 1f);
			element.Top = new StyleDimension(38f, 0f);
		}

		// Token: 0x06003A3A RID: 14906 RVA: 0x00611638 File Offset: 0x0060F838
		private void BuildInfinitesMenuContents(UIElement totalContainer)
		{
			UIPanel uipanel = UICreativeInfiniteItemsDisplay.CreateBasicPanel();
			totalContainer.Append(uipanel);
			uipanel.OnUpdate += this.Hover_OnUpdate;
			uipanel.OnMouseOver += this.Hover_OnMouseOver;
			uipanel.OnMouseOut += this.Hover_OnMouseOut;
			this._itemGrid = new UICreativeItemGrid();
			UIWrappedSearchBar uiwrappedSearchBar = new UIWrappedSearchBar(new Action(this.GoBackFromVirtualKeyboard), null, UIWrappedSearchBar.ColorTheme.Blue);
			uiwrappedSearchBar.CustomOpenVirtualKeyboard = new Action<UIState>(IngameFancyUI.OpenUIState);
			uiwrappedSearchBar.OnSearchContentsChanged += this.OnSearchContentsChanged;
			uiwrappedSearchBar.SetSearchSnapPoint("CreativeInfinitesSearch", 0, null, null);
			uiwrappedSearchBar.SetSearchCancelSnapPoint("CreativeInfinitesSearchCancel", 0, null, null);
			uipanel.Append(uiwrappedSearchBar);
			UIList uilist = new UIList
			{
				Width = new StyleDimension(-25f, 1f),
				Height = new StyleDimension(-28f, 1f),
				VAlign = 1f,
				HAlign = 0f
			};
			uipanel.Append(uilist);
			float num = 4f;
			UIScrollbar uiscrollbar = new UIScrollbar(UIScrollbar.ColorTheme.Blue)
			{
				Height = new StyleDimension(-28f - num * 2f, 1f),
				Top = new StyleDimension(-num, 0f),
				VAlign = 1f,
				HAlign = 1f
			};
			uipanel.Append(uiscrollbar);
			uilist.SetScrollbar(uiscrollbar);
			uilist.Add(this._itemGrid);
			UICreativeItemsInfiniteFilteringOptions uicreativeItemsInfiniteFilteringOptions = new UICreativeItemsInfiniteFilteringOptions(this._filterer, "CreativeInfinitesFilter", UICreativeItemsInfiniteFilteringOptions.ColorTheme.Blue);
			uicreativeItemsInfiniteFilteringOptions.OnClickingOption += this.filtersHelper_OnClickingOption;
			uicreativeItemsInfiniteFilteringOptions.Left = new StyleDimension(20f, 0f);
			totalContainer.Append(uicreativeItemsInfiniteFilteringOptions);
			uicreativeItemsInfiniteFilteringOptions.OnUpdate += this.Hover_OnUpdate;
			uicreativeItemsInfiniteFilteringOptions.OnMouseOver += this.Hover_OnMouseOver;
			uicreativeItemsInfiniteFilteringOptions.OnMouseOut += this.Hover_OnMouseOut;
		}

		// Token: 0x06003A3B RID: 14907 RVA: 0x0061184C File Offset: 0x0060FA4C
		private void BuildSacrificeMenuContents(UIElement totalContainer)
		{
			UIPanel uipanel = UICreativeInfiniteItemsDisplay.CreateBasicPanel();
			uipanel.VAlign = 0.5f;
			uipanel.Height = new StyleDimension(170f, 0f);
			uipanel.Width = new StyleDimension(170f, 0f);
			uipanel.Top = default(StyleDimension);
			totalContainer.Append(uipanel);
			uipanel.OnUpdate += this.Hover_OnUpdate;
			uipanel.OnMouseOver += this.Hover_OnMouseOver;
			uipanel.OnMouseOut += this.Hover_OnMouseOut;
			this.AddCogsForSacrificeMenu(uipanel);
			this._pistonParticleAsset = Main.Assets.Request<Texture2D>("Images/UI/Creative/Research_Spark", 1);
			float pixels = 0f;
			UIImage uiimage = new UIImage(Main.Assets.Request<Texture2D>("Images/UI/Creative/Research_Slots", 1))
			{
				HAlign = 0.5f,
				VAlign = 0.5f,
				Top = new StyleDimension(-20f, 0f),
				Left = new StyleDimension(pixels, 0f)
			};
			uipanel.Append(uiimage);
			Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Creative/Research_FramedPistons", 1);
			UIImageFramed uiimageFramed = new UIImageFramed(asset, asset.Frame(1, 9, 0, 0, 0, 0))
			{
				HAlign = 0.5f,
				VAlign = 0.5f,
				Top = new StyleDimension(-20f, 0f),
				Left = new StyleDimension(pixels, 0f),
				IgnoresMouseInteraction = true
			};
			uipanel.Append(uiimageFramed);
			this._sacrificePistons = uiimageFramed;
			UIParticleLayer pistonParticleSystem = new UIParticleLayer
			{
				Width = new StyleDimension(0f, 1f),
				Height = new StyleDimension(0f, 1f),
				AnchorPositionOffsetByPercents = Vector2.One / 2f,
				AnchorPositionOffsetByPixels = Vector2.Zero
			};
			this._pistonParticleSystem = pistonParticleSystem;
			uiimageFramed.Append(this._pistonParticleSystem);
			UIElement uielement = Main.CreativeMenu.ProvideItemSlotElement(0);
			uielement.HAlign = 0.5f;
			uielement.VAlign = 0.5f;
			uielement.Top = new StyleDimension(-15f, 0f);
			uielement.Left = new StyleDimension(pixels, 0f);
			uielement.SetSnapPoint("CreativeSacrificeSlot", 0, null, null);
			uiimage.Append(uielement);
			UIText uitext = new UIText("(0/50)", 0.8f, false)
			{
				Top = new StyleDimension(10f, 0f),
				Left = new StyleDimension(pixels, 0f),
				HAlign = 0.5f,
				VAlign = 0.5f,
				IgnoresMouseInteraction = true
			};
			uitext.OnUpdate += this.descriptionText_OnUpdate;
			uipanel.Append(uitext);
			UIPanel uipanel2 = new UIPanel
			{
				Top = new StyleDimension(0f, 0f),
				Left = new StyleDimension(pixels, 0f),
				HAlign = 0.5f,
				VAlign = 1f,
				Width = new StyleDimension(124f, 0f),
				Height = new StyleDimension(30f, 0f)
			};
			UIText element = new UIText(Language.GetText("CreativePowers.ConfirmInfiniteItemSacrifice"), 0.8f, false)
			{
				IgnoresMouseInteraction = true,
				HAlign = 0.5f,
				VAlign = 0.5f
			};
			uipanel2.Append(element);
			uipanel2.SetSnapPoint("CreativeSacrificeConfirm", 0, null, null);
			uipanel2.OnLeftClick += this.sacrificeButton_OnClick;
			uipanel2.OnMouseOver += this.FadedMouseOver;
			uipanel2.OnMouseOut += this.FadedMouseOut;
			uipanel2.OnUpdate += this.research_OnUpdate;
			uipanel.Append(uipanel2);
			uipanel.OnUpdate += this.sacrificeWindow_OnUpdate;
		}

		// Token: 0x06003A3C RID: 14908 RVA: 0x00611C4C File Offset: 0x0060FE4C
		private void research_OnUpdate(UIElement affectedElement)
		{
			if (affectedElement.IsMouseHovering)
			{
				Main.instance.MouseTextNoOverride(Language.GetTextValue("CreativePowers.ResearchButtonTooltip"), 0, 0, -1, -1, -1, -1, 0);
			}
		}

		// Token: 0x06003A3D RID: 14909 RVA: 0x00611C7C File Offset: 0x0060FE7C
		private void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x06003A3E RID: 14910 RVA: 0x00611CA8 File Offset: 0x0060FEA8
		private void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x06003A3F RID: 14911 RVA: 0x00611CC0 File Offset: 0x0060FEC0
		private void AddCogsForSacrificeMenu(UIElement sacrificesContainer)
		{
			UIElement uielement = new UIElement();
			uielement.IgnoresMouseInteraction = true;
			UICreativeInfiniteItemsDisplay.SetBasicSizesForCreativeSacrificeOrInfinitesPanel(uielement);
			uielement.VAlign = 0.5f;
			uielement.Height = new StyleDimension(170f, 0f);
			uielement.Width = new StyleDimension(280f, 0f);
			uielement.Top = default(StyleDimension);
			uielement.SetPadding(0f);
			sacrificesContainer.Append(uielement);
			Vector2 value = new Vector2(-10f, -10f);
			this.AddSymetricalCogsPair(uielement, new Vector2(22f, 1f) + value, "Images/UI/Creative/Research_GearC", this._sacrificeCogsSmall);
			this.AddSymetricalCogsPair(uielement, new Vector2(1f, 28f) + value, "Images/UI/Creative/Research_GearB", this._sacrificeCogsMedium);
			this.AddSymetricalCogsPair(uielement, new Vector2(5f, 5f) + value, "Images/UI/Creative/Research_GearA", this._sacrificeCogsBig);
		}

		// Token: 0x06003A40 RID: 14912 RVA: 0x00611DB9 File Offset: 0x0060FFB9
		private void sacrificeWindow_OnUpdate(UIElement affectedElement)
		{
			this.UpdateVisualFrame();
		}

		// Token: 0x06003A41 RID: 14913 RVA: 0x00611DC4 File Offset: 0x0060FFC4
		private void UpdateVisualFrame()
		{
			float num = 0.05f;
			float sacrificeAnimationProgress = this.GetSacrificeAnimationProgress();
			float lerpValue = Utils.GetLerpValue(1f, 0.7f, sacrificeAnimationProgress, true);
			float num2 = lerpValue * lerpValue;
			num2 *= 2f;
			float num3 = 1f + num2;
			num *= num3;
			float num4 = 2f;
			float num5 = 1.1428572f;
			float num6 = 1f;
			UICreativeInfiniteItemsDisplay.OffsetRotationsForCogs(num4 * num, this._sacrificeCogsSmall);
			UICreativeInfiniteItemsDisplay.OffsetRotationsForCogs(num5 * num, this._sacrificeCogsMedium);
			UICreativeInfiniteItemsDisplay.OffsetRotationsForCogs(-num6 * num, this._sacrificeCogsBig);
			int frameY = 0;
			if (this._sacrificeAnimationTimeLeft != 0)
			{
				float num7 = 0.1f;
				float num8 = 0.06666667f;
				if (sacrificeAnimationProgress >= 1f - num7)
				{
					frameY = 8;
				}
				else if (sacrificeAnimationProgress >= 1f - num7 * 2f)
				{
					frameY = 7;
				}
				else if (sacrificeAnimationProgress >= 1f - num7 * 3f)
				{
					frameY = 6;
				}
				else if (sacrificeAnimationProgress >= num8 * 4f)
				{
					frameY = 5;
				}
				else if (sacrificeAnimationProgress >= num8 * 3f)
				{
					frameY = 4;
				}
				else if (sacrificeAnimationProgress >= num8 * 2f)
				{
					frameY = 3;
				}
				else if (sacrificeAnimationProgress >= num8)
				{
					frameY = 2;
				}
				else
				{
					frameY = 1;
				}
				if (this._sacrificeAnimationTimeLeft == 56)
				{
					SoundEngine.PlaySound(63, -1, -1, 1, 1f, 0f);
					Vector2 accelerationPerFrame = new Vector2(0f, 0.16350001f);
					for (int i = 0; i < 15; i++)
					{
						Vector2 vector = Main.rand.NextVector2Circular(4f, 3f);
						if (vector.Y > 0f)
						{
							vector.Y = -vector.Y;
						}
						vector.Y -= 2f;
						this._pistonParticleSystem.AddParticle(new CreativeSacrificeParticle(this._pistonParticleAsset, null, vector, Vector2.Zero)
						{
							AccelerationPerFrame = accelerationPerFrame,
							ScaleOffsetPerFrame = -0.016666668f
						});
					}
				}
				if (this._sacrificeAnimationTimeLeft == 40 && this._researchComplete)
				{
					this._researchComplete = false;
					SoundEngine.PlaySound(64, -1, -1, 1, 1f, 0f);
				}
			}
			this._sacrificePistons.SetFrame(1, 9, 0, frameY, 0, 0);
		}

		// Token: 0x06003A42 RID: 14914 RVA: 0x00611FE4 File Offset: 0x006101E4
		private static void OffsetRotationsForCogs(float rotationOffset, List<UIImage> cogsList)
		{
			cogsList[0].Rotation += rotationOffset;
			cogsList[1].Rotation -= rotationOffset;
		}

		// Token: 0x06003A43 RID: 14915 RVA: 0x00612010 File Offset: 0x00610210
		private void AddSymetricalCogsPair(UIElement sacrificesContainer, Vector2 cogOFfsetsInPixels, string assetPath, List<UIImage> imagesList)
		{
			Asset<Texture2D> asset = Main.Assets.Request<Texture2D>(assetPath, 1);
			cogOFfsetsInPixels += -asset.Size() / 2f;
			UIImage uiimage = new UIImage(asset)
			{
				NormalizedOrigin = Vector2.One / 2f,
				Left = new StyleDimension(cogOFfsetsInPixels.X, 0f),
				Top = new StyleDimension(cogOFfsetsInPixels.Y, 0f)
			};
			imagesList.Add(uiimage);
			sacrificesContainer.Append(uiimage);
			uiimage = new UIImage(asset)
			{
				NormalizedOrigin = Vector2.One / 2f,
				HAlign = 1f,
				Left = new StyleDimension(-cogOFfsetsInPixels.X, 0f),
				Top = new StyleDimension(cogOFfsetsInPixels.Y, 0f)
			};
			imagesList.Add(uiimage);
			sacrificesContainer.Append(uiimage);
		}

		// Token: 0x06003A44 RID: 14916 RVA: 0x00612104 File Offset: 0x00610304
		private void descriptionText_OnUpdate(UIElement affectedElement)
		{
			UIText uitext = affectedElement as UIText;
			int num;
			int num2;
			int num3;
			bool sacrificeNumbers = Main.CreativeMenu.GetSacrificeNumbers(out num, out num2, out num3);
			Main.CreativeMenu.ShouldDrawSacrificeArea();
			if (!Main.mouseItem.IsAir)
			{
				this.ForgetItemSacrifice();
			}
			if (num == 0)
			{
				if (this._lastItemIdSacrificed != 0 && this._lastItemAmountWeNeededTotal != this._lastItemAmountWeHad)
				{
					uitext.SetText(string.Format("({0}/{1})", this._lastItemAmountWeHad, this._lastItemAmountWeNeededTotal));
					return;
				}
				uitext.SetText("???");
				return;
			}
			else
			{
				this.ForgetItemSacrifice();
				if (!sacrificeNumbers)
				{
					uitext.SetText("X");
					return;
				}
				uitext.SetText(string.Format("({0}/{1})", num2, num3));
				return;
			}
		}

		// Token: 0x06003A45 RID: 14917 RVA: 0x006121C5 File Offset: 0x006103C5
		private void sacrificeButton_OnClick(UIMouseEvent evt, UIElement listeningElement)
		{
			this.SacrificeWhatYouCan();
		}

		// Token: 0x06003A46 RID: 14918 RVA: 0x006121D0 File Offset: 0x006103D0
		public void SacrificeWhatYouCan()
		{
			int itemId;
			int num;
			int amountWeNeedTotal;
			Main.CreativeMenu.GetSacrificeNumbers(out itemId, out num, out amountWeNeedTotal);
			int num2;
			CreativeUI.ItemSacrificeResult itemSacrificeResult = Main.CreativeMenu.SacrificeItem(out num2);
			if (itemSacrificeResult != CreativeUI.ItemSacrificeResult.SacrificedButNotDone)
			{
				if (itemSacrificeResult == CreativeUI.ItemSacrificeResult.SacrificedAndDone)
				{
					this._researchComplete = true;
					this.BeginSacrificeAnimation();
					this.RememberItemSacrifice(itemId, num + num2, amountWeNeedTotal);
					return;
				}
			}
			else
			{
				this._researchComplete = false;
				this.BeginSacrificeAnimation();
				this.RememberItemSacrifice(itemId, num + num2, amountWeNeedTotal);
			}
		}

		// Token: 0x06003A47 RID: 14919 RVA: 0x00612237 File Offset: 0x00610437
		public void StopPlayingAnimation()
		{
			this.ForgetItemSacrifice();
			this._sacrificeAnimationTimeLeft = 0;
			this._pistonParticleSystem.ClearParticles();
			this.UpdateVisualFrame();
		}

		// Token: 0x06003A48 RID: 14920 RVA: 0x00612257 File Offset: 0x00610457
		private void RememberItemSacrifice(int itemId, int amountWeHave, int amountWeNeedTotal)
		{
			this._lastItemIdSacrificed = itemId;
			this._lastItemAmountWeHad = amountWeHave;
			this._lastItemAmountWeNeededTotal = amountWeNeedTotal;
		}

		// Token: 0x06003A49 RID: 14921 RVA: 0x0061226E File Offset: 0x0061046E
		private void ForgetItemSacrifice()
		{
			this._lastItemIdSacrificed = 0;
			this._lastItemAmountWeHad = 0;
			this._lastItemAmountWeNeededTotal = 0;
		}

		// Token: 0x06003A4A RID: 14922 RVA: 0x00612285 File Offset: 0x00610485
		private void BeginSacrificeAnimation()
		{
			this._sacrificeAnimationTimeLeft = 60;
		}

		// Token: 0x06003A4B RID: 14923 RVA: 0x0061228F File Offset: 0x0061048F
		private void UpdateSacrificeAnimation()
		{
			if (this._sacrificeAnimationTimeLeft > 0)
			{
				this._sacrificeAnimationTimeLeft--;
			}
		}

		// Token: 0x06003A4C RID: 14924 RVA: 0x006122A8 File Offset: 0x006104A8
		private float GetSacrificeAnimationProgress()
		{
			return Utils.GetLerpValue(60f, 0f, (float)this._sacrificeAnimationTimeLeft, true);
		}

		// Token: 0x06003A4D RID: 14925 RVA: 0x006122C1 File Offset: 0x006104C1
		public void SetPageTypeToShow(UICreativeInfiniteItemsDisplay.InfiniteItemsDisplayPage page)
		{
			this._showSacrificesInsteadOfInfinites = (page == UICreativeInfiniteItemsDisplay.InfiniteItemsDisplayPage.InfiniteItemsResearch);
		}

		// Token: 0x06003A4E RID: 14926 RVA: 0x006122D0 File Offset: 0x006104D0
		private void UICreativeInfiniteItemsDisplay_OnUpdate(UIElement affectedElement)
		{
			base.RemoveAllChildren();
			CreativeUnlocksTracker localPlayerCreativeTracker = Main.LocalPlayerCreativeTracker;
			if (this._lastTrackerCheckedForEdits != localPlayerCreativeTracker)
			{
				this._lastTrackerCheckedForEdits = localPlayerCreativeTracker;
				this._lastCheckedVersionForEdits = -1;
			}
			int lastEditId = localPlayerCreativeTracker.ItemSacrifices.LastEditId;
			if (this._lastCheckedVersionForEdits != lastEditId)
			{
				this._lastCheckedVersionForEdits = lastEditId;
				this.UpdateContents();
			}
			if (this._showSacrificesInsteadOfInfinites)
			{
				base.Append(this._containerSacrifice);
			}
			else
			{
				base.Append(this._containerInfinites);
			}
			this.UpdateSacrificeAnimation();
		}

		// Token: 0x06003A4F RID: 14927 RVA: 0x0061234A File Offset: 0x0061054A
		private void filtersHelper_OnClickingOption()
		{
			this.UpdateContents();
		}

		// Token: 0x06003A50 RID: 14928 RVA: 0x00612354 File Offset: 0x00610554
		private void UpdateContents()
		{
			this._itemList.Clear();
			Main.LocalPlayerCreativeTracker.ItemSacrifices.ForEachItemWithResearchProgress(delegate(int type)
			{
				Item item = ContentSamples.ItemsByType[type];
				if (this._filterer.FitsFilter(item))
				{
					this._itemList.Add(item);
				}
			});
			this._itemList.Sort(this._sorter);
			this._itemGrid.SetContentsToShow(this._itemList);
		}

		// Token: 0x06003A51 RID: 14929 RVA: 0x006123A9 File Offset: 0x006105A9
		private void OnSearchContentsChanged(string contents)
		{
			this._filterer.SetSearchFilter(contents);
			this.UpdateContents();
		}

		// Token: 0x06003A52 RID: 14930 RVA: 0x006123C0 File Offset: 0x006105C0
		private static UserInterface GetCurrentInterface()
		{
			UserInterface result = UserInterface.ActiveInstance;
			if (Main.gameMenu)
			{
				result = Main.MenuUI;
			}
			else
			{
				result = Main.InGameUI;
			}
			return result;
		}

		// Token: 0x06003A53 RID: 14931 RVA: 0x006123E9 File Offset: 0x006105E9
		private void GoBackFromVirtualKeyboard()
		{
			IngameFancyUI.Close(true);
			Main.playerInventory = true;
			Main.CreativeMenu.ResumeMenuFromGamepadSearch();
		}

		// Token: 0x06003A54 RID: 14932 RVA: 0x00612401 File Offset: 0x00610601
		public int GetItemsPerLine()
		{
			return this._itemGrid.GetItemsPerLine();
		}

		// Token: 0x04006924 RID: 26916
		private CreativeUnlocksTracker _lastTrackerCheckedForEdits;

		// Token: 0x04006925 RID: 26917
		private int _lastCheckedVersionForEdits = -1;

		// Token: 0x04006926 RID: 26918
		private UICreativeItemGrid _itemGrid;

		// Token: 0x04006927 RID: 26919
		private EntryFilterer<Item, IItemEntryFilter> _filterer;

		// Token: 0x04006928 RID: 26920
		private EntrySorter<Item, ICreativeItemSortStep> _sorter;

		// Token: 0x04006929 RID: 26921
		private UIElement _containerInfinites;

		// Token: 0x0400692A RID: 26922
		private UIElement _containerSacrifice;

		// Token: 0x0400692B RID: 26923
		private bool _showSacrificesInsteadOfInfinites;

		// Token: 0x0400692C RID: 26924
		public const string SnapPointName_SacrificeSlot = "CreativeSacrificeSlot";

		// Token: 0x0400692D RID: 26925
		public const string SnapPointName_SacrificeConfirmButton = "CreativeSacrificeConfirm";

		// Token: 0x0400692E RID: 26926
		public const string SnapPointName_InfinitesFilter = "CreativeInfinitesFilter";

		// Token: 0x0400692F RID: 26927
		public const string SnapPointName_InfinitesSearch = "CreativeInfinitesSearch";

		// Token: 0x04006930 RID: 26928
		public const string SnapPointName_InfinitesSearchCancel = "CreativeInfinitesSearchCancel";

		// Token: 0x04006931 RID: 26929
		private List<UIImage> _sacrificeCogsSmall = new List<UIImage>();

		// Token: 0x04006932 RID: 26930
		private List<UIImage> _sacrificeCogsMedium = new List<UIImage>();

		// Token: 0x04006933 RID: 26931
		private List<UIImage> _sacrificeCogsBig = new List<UIImage>();

		// Token: 0x04006934 RID: 26932
		private UIImageFramed _sacrificePistons;

		// Token: 0x04006935 RID: 26933
		private UIParticleLayer _pistonParticleSystem;

		// Token: 0x04006936 RID: 26934
		private Asset<Texture2D> _pistonParticleAsset;

		// Token: 0x04006937 RID: 26935
		private int _sacrificeAnimationTimeLeft;

		// Token: 0x04006938 RID: 26936
		private bool _researchComplete;

		// Token: 0x04006939 RID: 26937
		private bool _hovered;

		// Token: 0x0400693A RID: 26938
		private int _lastItemIdSacrificed;

		// Token: 0x0400693B RID: 26939
		private int _lastItemAmountWeHad;

		// Token: 0x0400693C RID: 26940
		private int _lastItemAmountWeNeededTotal;

		// Token: 0x0400693D RID: 26941
		private List<Item> _itemList = new List<Item>();

		// Token: 0x02000675 RID: 1653
		public enum InfiniteItemsDisplayPage
		{
			// Token: 0x0400693F RID: 26943
			InfiniteItemsPickup,
			// Token: 0x04006940 RID: 26944
			InfiniteItemsResearch
		}
	}
}
