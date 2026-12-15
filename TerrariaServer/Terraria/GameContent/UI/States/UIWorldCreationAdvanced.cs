using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Gamepad;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x02000611 RID: 1553
	public class UIWorldCreationAdvanced : UIState, IHaveBackButtonCommand
	{
		// Token: 0x06003683 RID: 13955 RVA: 0x005F3775 File Offset: 0x005F1975
		public UIWorldCreationAdvanced(UIWorldCreation state, bool allowScrolling = false)
		{
			this._creationState = state;
			this._creationState.SubmitSeed = new UIWorldCreation.SubmitSeedEvent(this.UpdateContents);
			this._allowScrolling = allowScrolling;
			this.BuildPage();
			this.Prepare();
		}

		// Token: 0x06003684 RID: 13956 RVA: 0x005F37AE File Offset: 0x005F19AE
		private void Prepare()
		{
			this.UpdateContents();
		}

		// Token: 0x06003685 RID: 13957 RVA: 0x005F37B8 File Offset: 0x005F19B8
		private void UpdateContents()
		{
			this._creationState.FillSeedContent(this._seedPlate);
			foreach (GroupOptionButton<AWorldGenerationOption> groupOptionButton in this._seedButtons)
			{
				groupOptionButton.SetCurrentOption(groupOptionButton.OptionValue.Enabled ? groupOptionButton.OptionValue : null);
			}
		}

		// Token: 0x06003686 RID: 13958 RVA: 0x005F380C File Offset: 0x005F1A0C
		private void BuildPage()
		{
			base.RemoveAllChildren();
			UIElement uielement = new UIElement
			{
				Width = StyleDimension.FromPixels(500f),
				Height = StyleDimension.FromPixelsAndPercent(-200f, 1f),
				Top = StyleDimension.FromPixels(202f),
				HAlign = 0.5f,
				VAlign = 0f
			};
			if (!this._allowScrolling)
			{
				uielement.MaxHeight = StyleDimension.FromPixels(400f);
			}
			uielement.SetPadding(0f);
			base.Append(uielement);
			UIPanel uipanel = new UIPanel
			{
				Width = StyleDimension.FromPercent(1f),
				Height = StyleDimension.FromPixelsAndPercent(-102f, 1f),
				BackgroundColor = new Color(33, 43, 79) * 0.8f
			};
			uipanel.SetPadding(0f);
			uielement.Append(uipanel);
			this.MakeBackAndCreatebuttons(uielement);
			UIElement uielement2 = new UIElement
			{
				Top = StyleDimension.FromPixelsAndPercent(0f, 0f),
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(0f, 1f),
				HAlign = 1f
			};
			uielement2.SetPadding(0f);
			uielement2.PaddingTop = 8f;
			uielement2.PaddingBottom = 12f;
			uipanel.Append(uielement2);
			this.MakeInfoMenu(uielement2);
		}

		// Token: 0x06003687 RID: 13959 RVA: 0x005F3978 File Offset: 0x005F1B78
		private void MakeInfoMenu(UIElement parentContainer)
		{
			UIElement uielement = new UIElement
			{
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(0f, 1f),
				HAlign = 0.5f,
				VAlign = 0f
			};
			uielement.SetPadding(10f);
			uielement.PaddingBottom = 0f;
			uielement.PaddingTop = 0f;
			parentContainer.Append(uielement);
			this.AddSeedButtons(uielement);
			this.AddListArea(uielement);
			this.AddDescriptionPanel(uielement);
		}

		// Token: 0x06003688 RID: 13960 RVA: 0x005F3A08 File Offset: 0x005F1C08
		private void AddListArea(UIElement infoContainer)
		{
			int num = 0;
			UIList uilist = new UIList
			{
				Width = StyleDimension.FromPixelsAndPercent(-48f, 1f),
				Height = StyleDimension.FromPixelsAndPercent((float)(-138 - num * 2), 1f),
				HAlign = 0f,
				VAlign = 0f,
				Top = StyleDimension.FromPixels((float)(44 + num)),
				Left = StyleDimension.FromPixels(24f)
			};
			num = 4;
			UIScrollbar uiscrollbar = new UIScrollbar(UIScrollbar.ColorTheme.Blue)
			{
				Height = StyleDimension.FromPixelsAndPercent((float)(-138 - num * 2), 1f),
				Top = StyleDimension.FromPixels((float)(44 + num)),
				HAlign = 1f
			};
			uilist.SetScrollbar(uiscrollbar);
			infoContainer.Append(uilist);
			if (this._allowScrolling)
			{
				infoContainer.Append(uiscrollbar);
			}
			this.AddSpecialSeedOptions(uilist);
			this._optionList = uilist;
		}

		// Token: 0x06003689 RID: 13961 RVA: 0x005F3AEC File Offset: 0x005F1CEC
		public void RefreshSecretSeedButton()
		{
			bool flag = SecretSeedsTracker.SeedsForInterface.Count > 0 || this._creationState.HasEnteredSpecialSeed || this._creationState.HasDisabledSecretSeed;
			if (this._secretSeedButton == null && flag)
			{
				int num = this._seedButtons.Length;
				int num2 = num % 6;
				int num3 = num / 6;
				this._secretSeedButton = new GroupOptionButton<bool>(true, null, null, Color.White, null, 1f, 0.5f, 10f)
				{
					Width = StyleDimension.FromPixels(60f),
					Height = StyleDimension.FromPixels(60f),
					InnerHighlightRim = 4,
					HAlign = (float)num2 / 5f,
					Top = StyleDimension.FromPixelsAndPercent((float)(num3 * 67 + 3), 0f),
					ShowHighlightWhenSelected = true
				};
				this._secretSeedButton.SetCurrentOption(this._creationState.HasEnteredSpecialSeed);
				UIImage uiimage = new UIImage(Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/Seed_Secret", 1).Value)
				{
					Left = StyleDimension.FromPixels(-1f)
				};
				uiimage.OnUpdate += this.UpdateIconOpacity;
				this._secretSeedButton.Append(uiimage);
				this._secretSeedButton.SetSnapPoint("seeds", num, null, null);
				this._secretSeedButton.OnMouseOver += this.ShowSecretSeedDescription;
				this._secretSeedButton.OnMouseOut += this.ClearOptionDescription;
				this._secretSeedButton.OnDraw += this._creationState.DrawSpecialSeedRingCallback;
				this._secretSeedButton.OnLeftClick += this.SecretSeedButton_OnLeftClick;
				this._seedButtonRegion.Append(this._secretSeedButton);
				return;
			}
			if (this._secretSeedButton != null && !flag)
			{
				this._seedButtonRegion.RemoveChild(this._secretSeedButton);
				this._secretSeedButton = null;
				return;
			}
			if (this._secretSeedButton != null)
			{
				this._secretSeedButton.SetCurrentOption(this._creationState.HasEnteredSpecialSeed);
			}
		}

		// Token: 0x0600368A RID: 13962 RVA: 0x005F3CF8 File Offset: 0x005F1EF8
		private void SecretSeedButton_OnLeftClick(UIMouseEvent evt, UIElement listeningElement)
		{
			UIWorldCreationAdvancedSecretSeedsList state = new UIWorldCreationAdvancedSecretSeedsList(this, this._creationState);
			Main.MenuUI.SetState(state);
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x0600368B RID: 13963 RVA: 0x005F3D34 File Offset: 0x005F1F34
		private void AddSpecialSeedOptions(UIList listArea)
		{
			int num = 6;
			GroupOptionButton<AWorldGenerationOption>[] array = this.PrepareSeedButtons();
			this._seedButtons = array;
			this._seedButtonRegion = new UIElement
			{
				Width = StyleDimension.FromPercent(1f),
				Height = StyleDimension.FromPixels((float)Math.Ceiling((double)array.Length / (double)num) * 70f - 10f)
			};
			listArea.Add(this._seedButtonRegion);
			for (int i = 0; i < array.Length; i++)
			{
				GroupOptionButton<AWorldGenerationOption> groupOptionButton = array[i];
				int num2 = i % 6;
				int num3 = i / 6;
				groupOptionButton.HAlign = (float)num2 / 5f;
				groupOptionButton.Top.Set((float)(num3 * 67 + 3), 0f);
				groupOptionButton.OnLeftMouseDown += this.ClickSeedOption;
				groupOptionButton.SetSnapPoint("seeds", i, null, null);
				this._seedButtonRegion.Append(groupOptionButton);
				array[i] = groupOptionButton;
			}
			this.RefreshSecretSeedButton();
		}

		// Token: 0x0600368C RID: 13964 RVA: 0x005F3E2C File Offset: 0x005F202C
		private GroupOptionButton<AWorldGenerationOption>[] PrepareSeedButtons()
		{
			List<GroupOptionButton<AWorldGenerationOption>> list = new List<GroupOptionButton<AWorldGenerationOption>>();
			foreach (AWorldGenerationOption aworldGenerationOption in WorldGenerationOptions.Options)
			{
				aworldGenerationOption.Load();
				list.Add(this.CreateButton(new UIWorldCreationAdvanced.WorldSpecialSeedOption
				{
					Seed = aworldGenerationOption,
					Description = aworldGenerationOption.Description,
					Title = aworldGenerationOption.Title,
					Element = aworldGenerationOption.ProvideUIElement()
				}));
			}
			return list.ToArray();
		}

		// Token: 0x0600368D RID: 13965 RVA: 0x005F3EC8 File Offset: 0x005F20C8
		private void ClickSeedOption(UIMouseEvent evt, UIElement listeningElement)
		{
			AWorldGenerationOption optionValue = ((GroupOptionButton<AWorldGenerationOption>)listeningElement).OptionValue;
			this._creationState.ToggleSeedOption(optionValue);
			this.UpdateContents();
		}

		// Token: 0x0600368E RID: 13966 RVA: 0x005F3EF4 File Offset: 0x005F20F4
		private GroupOptionButton<AWorldGenerationOption> CreateButton(UIWorldCreationAdvanced.WorldSpecialSeedOption option)
		{
			GroupOptionButton<AWorldGenerationOption> groupOptionButton = new GroupOptionButton<AWorldGenerationOption>(option.Seed, null, option.Description, Color.White, null, 1f, 1f, 16f)
			{
				Width = StyleDimension.FromPixels(60f),
				Height = StyleDimension.FromPixels(60f),
				InnerHighlightRim = 4
			};
			groupOptionButton.OnMouseOver += delegate(UIMouseEvent evt, UIElement elem)
			{
				this.ShowOptionDescription(option.Description, option.Title);
			};
			groupOptionButton.OnMouseOut += this.ClearOptionDescription;
			UIElement element = option.Element;
			element.OnUpdate += this.UpdateIconOpacity;
			groupOptionButton.Append(element);
			if (false)
			{
				UIImage element2 = new UIImage(Main.Assets.Request<Texture2D>("Images/UI/IconCompletion", 1))
				{
					HAlign = 0.5f,
					VAlign = 0.5f,
					Top = new StyleDimension(-9f, 0f),
					Left = new StyleDimension(-3f, 0f),
					IgnoresMouseInteraction = true
				};
				groupOptionButton.Append(element2);
			}
			return groupOptionButton;
		}

		// Token: 0x0600368F RID: 13967 RVA: 0x005F4020 File Offset: 0x005F2220
		private void UpdateIconOpacity(UIElement affectedElement)
		{
			GroupOptionButton<AWorldGenerationOption> groupOptionButton = affectedElement.Parent as GroupOptionButton<AWorldGenerationOption>;
			if (groupOptionButton == null)
			{
				return;
			}
			float scale = 0.5f;
			bool flag = groupOptionButton.IsSelected || groupOptionButton.IsMouseHovering;
			UIImage uiimage = affectedElement as UIImage;
			if (uiimage != null)
			{
				uiimage.Color = (flag ? Color.White : (Color.White * scale));
			}
			UIImageFramed uiimageFramed = affectedElement as UIImageFramed;
			if (uiimageFramed != null)
			{
				uiimageFramed.Color = (flag ? Color.White : (Color.White * scale));
			}
		}

		// Token: 0x06003690 RID: 13968 RVA: 0x005F40A4 File Offset: 0x005F22A4
		private void AddDescriptionPanel(UIElement container)
		{
			float num = 0f;
			UISlicedImage uislicedImage = new UISlicedImage(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelHighlight", 1))
			{
				HAlign = 0.5f,
				VAlign = 1f,
				Width = StyleDimension.FromPixelsAndPercent(-num * 2f, 1f),
				Left = StyleDimension.FromPixels(-num),
				Height = StyleDimension.FromPixelsAndPercent(88f, 0f),
				Top = StyleDimension.FromPixels(2f)
			};
			uislicedImage.SetSliceDepths(10);
			uislicedImage.Color = Color.LightGray * 0.7f;
			container.Append(uislicedImage);
			UIText uitext = new UIText(Language.GetText("UI.WorldDescriptionDefault"), 0.82f, false)
			{
				HAlign = 0f,
				VAlign = 0f,
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(24f, 0f),
				Top = StyleDimension.FromPixelsAndPercent(0f, 0f),
				PaddingLeft = 20f,
				PaddingRight = 20f,
				PaddingTop = 6f
			};
			uislicedImage.Append(uitext);
			this._titleText = uitext;
			UIHorizontalSeparator element = new UIHorizontalSeparator(2, true)
			{
				Width = StyleDimension.FromPercent(1f),
				Top = StyleDimension.FromPixels(22f),
				VAlign = 0f,
				Color = new Color(131, 135, 183, 255)
			};
			uislicedImage.Append(element);
			UIText uitext2 = new UIText(Language.GetText("UI.WorldDescriptionDefault"), 0.7f, false)
			{
				HAlign = 0f,
				VAlign = 0f,
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(-30f, 1f),
				Top = StyleDimension.FromPixelsAndPercent(25f, 0f),
				PaddingLeft = 20f,
				PaddingRight = 20f,
				PaddingTop = 6f,
				IsWrapped = true
			};
			uislicedImage.Append(uitext2);
			this._descriptionText = uitext2;
		}

		// Token: 0x06003691 RID: 13969 RVA: 0x005F42E8 File Offset: 0x005F24E8
		private void ShowOptionDescription(UIMouseEvent evt, UIElement listeningElement)
		{
			LocalizedText localizedText = null;
			UICharacterNameButton uicharacterNameButton = listeningElement as UICharacterNameButton;
			if (uicharacterNameButton != null)
			{
				localizedText = uicharacterNameButton.Description;
			}
			GroupOptionButton<bool> groupOptionButton = listeningElement as GroupOptionButton<bool>;
			if (groupOptionButton != null)
			{
				localizedText = groupOptionButton.Description;
			}
			if (localizedText != null)
			{
				this.ShowOptionDescription(localizedText, Language.Exists(localizedText.Key + "_Title") ? Language.GetText(localizedText.Key + "_Title") : null);
			}
		}

		// Token: 0x06003692 RID: 13970 RVA: 0x005F4354 File Offset: 0x005F2554
		private void ShowSecretSeedDescription(UIMouseEvent evt, UIElement listeningElement)
		{
			DynamicSpriteFont value = FontAssets.MouseText.Value;
			string joinedSecretSeedString = this._creationState.GetJoinedSecretSeedString(value, this._descriptionText.GetInnerDimensions().Width / 0.7f, this._descriptionText.GetInnerDimensions().Height / 0.7f);
			this._descriptionText.SetText(joinedSecretSeedString);
			this._titleText.SetText(Language.GetText("UI.WorldDescriptionSecretSeeds_Title"));
		}

		// Token: 0x06003693 RID: 13971 RVA: 0x005F43C6 File Offset: 0x005F25C6
		private void ShowOptionDescription(LocalizedText description, LocalizedText title)
		{
			this._descriptionText.SetText(description);
			if (title != null)
			{
				this._titleText.SetText(title);
			}
		}

		// Token: 0x06003694 RID: 13972 RVA: 0x005F43E3 File Offset: 0x005F25E3
		private void ClearOptionDescription(UIMouseEvent evt, UIElement listeningElement)
		{
			this.ShowOptionDescription(Language.GetText("UI.WorldDescriptionDefault"), Language.GetText("UI.WorldDescriptionDefault_Title"));
		}

		// Token: 0x06003695 RID: 13973 RVA: 0x005F4400 File Offset: 0x005F2600
		private void AddSeedButtons(UIElement infoContainer)
		{
			float num = 0f;
			float num2 = 44f;
			float num3 = num + num2;
			float pixels = num2;
			float pixels2 = 0f;
			GroupOptionButton<bool> groupOptionButton = new GroupOptionButton<bool>(true, null, Language.GetText("UI.WorldCreationRandomizeSeedDescription"), Color.White, null, 1f, 0.5f, 10f)
			{
				Width = StyleDimension.FromPixelsAndPercent(40f, 0f),
				Height = new StyleDimension(40f, 0f),
				HAlign = 0f,
				Top = StyleDimension.FromPixelsAndPercent(pixels2, 0f),
				ShowHighlightWhenSelected = false
			};
			UIImage element = new UIImage(Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/IconEvilRandom", 1))
			{
				IgnoresMouseInteraction = true,
				HAlign = 0.5f,
				VAlign = 0.5f
			};
			groupOptionButton.Append(element);
			groupOptionButton.OnLeftMouseDown += this.ClickRandomizeSeed;
			groupOptionButton.OnMouseOver += this.ShowOptionDescription;
			groupOptionButton.OnMouseOut += this.ClearOptionDescription;
			groupOptionButton.SetSnapPoint("RandomizeSeed", 0, null, null);
			infoContainer.Append(groupOptionButton);
			this._randomButton = groupOptionButton;
			UICharacterNameButton uicharacterNameButton = new UICharacterNameButton(Language.GetText("UI.WorldCreationSeed"), Language.GetText("UI.WorldCreationSeedEmpty"), Language.GetText("UI.WorldDescriptionSeed"))
			{
				Width = StyleDimension.FromPixelsAndPercent(-num3, 1f),
				HAlign = 0f,
				Left = new StyleDimension(pixels, 0f),
				Top = StyleDimension.FromPixelsAndPercent(pixels2, 0f),
				DistanceFromTitleToOption = 29f
			};
			uicharacterNameButton.OnLeftMouseDown += this.Click_SetSeed;
			uicharacterNameButton.OnMouseOver += this.ShowOptionDescription;
			uicharacterNameButton.OnMouseOut += this.ClearOptionDescription;
			uicharacterNameButton.SetSnapPoint("Seed", 0, null, null);
			infoContainer.Append(uicharacterNameButton);
			this._seedPlate = uicharacterNameButton;
		}

		// Token: 0x06003696 RID: 13974 RVA: 0x005F4618 File Offset: 0x005F2818
		private void ClickRandomizeSeed(UIMouseEvent evt, UIElement listeningElement)
		{
			this._creationState.RandomizeSeed();
			this.UpdateContents();
		}

		// Token: 0x06003697 RID: 13975 RVA: 0x005F462B File Offset: 0x005F282B
		private void Click_SetSeed(UIMouseEvent evt, UIElement listeningElement)
		{
			this._creationState.OpenSeedInputMenu();
		}

		// Token: 0x06003698 RID: 13976 RVA: 0x005F4638 File Offset: 0x005F2838
		private void MakeBackAndCreatebuttons(UIElement outerContainer)
		{
			UITextPanel<LocalizedText> uitextPanel = new UITextPanel<LocalizedText>(Language.GetText("UI.Apply"), 0.65f, true)
			{
				Width = StyleDimension.FromPixelsAndPercent(-10f, 0.5f),
				Height = StyleDimension.FromPixels(50f),
				VAlign = 1f,
				HAlign = 0.5f,
				Top = StyleDimension.FromPixels(-43f)
			};
			uitextPanel.OnMouseOver += this.FadedMouseOver;
			uitextPanel.OnMouseOut += this.FadedMouseOut;
			uitextPanel.OnLeftMouseDown += this.Click_GoBack;
			uitextPanel.SetSnapPoint("Back", 0, null, null);
			outerContainer.Append(uitextPanel);
			this._backButton = uitextPanel;
		}

		// Token: 0x06003699 RID: 13977 RVA: 0x005F4708 File Offset: 0x005F2908
		private void Click_GoBack(UIMouseEvent evt, UIElement listeningElement)
		{
			this.GoBack();
		}

		// Token: 0x0600369A RID: 13978 RVA: 0x005F4710 File Offset: 0x005F2910
		private void GoBack()
		{
			this._creationState.ResetSpecialSeedRing();
			this._creationState.SetGoBackTarget(this._creationState);
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			Main.MenuUI.SetState(this._creationState);
		}

		// Token: 0x0600369B RID: 13979 RVA: 0x005F4760 File Offset: 0x005F2960
		private void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BackgroundColor = new Color(73, 94, 171);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x0600369C RID: 13980 RVA: 0x005DE715 File Offset: 0x005DC915
		private void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BackgroundColor = new Color(63, 82, 151) * 0.8f;
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x0600369D RID: 13981 RVA: 0x005F47B5 File Offset: 0x005F29B5
		public override void Draw(SpriteBatch spriteBatch)
		{
			base.Draw(spriteBatch);
			this.SetupGamepadPoints(spriteBatch);
			this._creationState.DrawSeedSystems(spriteBatch);
		}

		// Token: 0x0600369E RID: 13982 RVA: 0x005F47D4 File Offset: 0x005F29D4
		private void SetupGamepadPoints(SpriteBatch spriteBatch)
		{
			UILinkPointNavigator.Shortcuts.BackButtonCommand = 7;
			int num = 3000;
			int idRangeEndExclusive = num;
			this.GetSnapPoints();
			UILinkPoint linkPoint = this._helper.GetLinkPoint(idRangeEndExclusive++, this._backButton);
			UILinkPoint linkPoint2 = this._helper.GetLinkPoint(idRangeEndExclusive++, this._seedPlate);
			UILinkPoint linkPoint3 = this._helper.GetLinkPoint(idRangeEndExclusive++, this._randomButton);
			List<SnapPoint> snapPoints = this._optionList.GetSnapPoints();
			UILinkPoint[,] array = this._helper.CreateUILinkPointGrid(ref idRangeEndExclusive, snapPoints, 6, linkPoint2, null, null, linkPoint);
			this._helper.PairLeftRight(linkPoint3, linkPoint2);
			UILinkPoint downSide = array[0, 0];
			this._helper.PairUpDown(linkPoint3, downSide);
			this._helper.PairUpDown(linkPoint2, downSide);
			UILinkPoint upSide = array[0, array.GetLength(1) - 1];
			this._helper.PairUpDown(upSide, linkPoint);
			this._helper.MoveToVisuallyClosestPoint(num, idRangeEndExclusive);
		}

		// Token: 0x0600369F RID: 13983 RVA: 0x005F48C4 File Offset: 0x005F2AC4
		public GroupOptionButton<bool> GetSecretSeedButton()
		{
			return this._secretSeedButton;
		}

		// Token: 0x060036A0 RID: 13984 RVA: 0x005F4708 File Offset: 0x005F2908
		public void HandleBackButtonUsage()
		{
			this.GoBack();
		}

		// Token: 0x04006651 RID: 26193
		private UIWorldCreation _creationState;

		// Token: 0x04006652 RID: 26194
		private UIText _descriptionText;

		// Token: 0x04006653 RID: 26195
		private UIText _titleText;

		// Token: 0x04006654 RID: 26196
		private UICharacterNameButton _seedPlate;

		// Token: 0x04006655 RID: 26197
		private UIElement _backButton;

		// Token: 0x04006656 RID: 26198
		private UIElement _optionList;

		// Token: 0x04006657 RID: 26199
		private UIElement _randomButton;

		// Token: 0x04006658 RID: 26200
		private GroupOptionButton<AWorldGenerationOption>[] _seedButtons;

		// Token: 0x04006659 RID: 26201
		private UIElement _seedButtonRegion;

		// Token: 0x0400665A RID: 26202
		private GroupOptionButton<bool> _secretSeedButton;

		// Token: 0x0400665B RID: 26203
		private bool _allowScrolling;

		// Token: 0x0400665C RID: 26204
		private UIGamepadHelper _helper;

		// Token: 0x02000612 RID: 1554
		private struct WorldSpecialSeedOption
		{
			// Token: 0x0400665D RID: 26205
			public AWorldGenerationOption Seed;

			// Token: 0x0400665E RID: 26206
			public UIElement Element;

			// Token: 0x0400665F RID: 26207
			public LocalizedText Description;

			// Token: 0x04006660 RID: 26208
			public LocalizedText Title;
		}
	}
}
