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
	// Token: 0x020007E4 RID: 2020
	public class UIWorldCreationAdvanced : UIState, IHaveBackButtonCommand
	{
		// Token: 0x06003E22 RID: 15906 RVA: 0x0061B771 File Offset: 0x00619971
		public UIWorldCreationAdvanced(UIWorldCreation state, bool allowScrolling = false)
		{
			this._creationState = state;
			this._creationState.SubmitSeed = new UIWorldCreation.SubmitSeedEvent(this.UpdateContents);
			this._allowScrolling = allowScrolling;
			this.BuildPage();
			this.Prepare();
		}

		// Token: 0x06003E23 RID: 15907 RVA: 0x0061B7AA File Offset: 0x006199AA
		private void Prepare()
		{
			this.UpdateContents();
		}

		// Token: 0x06003E24 RID: 15908 RVA: 0x0061B7B4 File Offset: 0x006199B4
		private void UpdateContents()
		{
			this._creationState.FillSeedContent(this._seedPlate);
			foreach (GroupOptionButton<AWorldGenerationOption> groupOptionButton in this._seedButtons)
			{
				groupOptionButton.SetCurrentOption(groupOptionButton.OptionValue.Enabled ? groupOptionButton.OptionValue : null);
			}
		}

		// Token: 0x06003E25 RID: 15909 RVA: 0x0061B808 File Offset: 0x00619A08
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

		// Token: 0x06003E26 RID: 15910 RVA: 0x0061B974 File Offset: 0x00619B74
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

		// Token: 0x06003E27 RID: 15911 RVA: 0x0061BA04 File Offset: 0x00619C04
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

		// Token: 0x06003E28 RID: 15912 RVA: 0x0061BAE8 File Offset: 0x00619CE8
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

		// Token: 0x06003E29 RID: 15913 RVA: 0x0061BCF4 File Offset: 0x00619EF4
		private void SecretSeedButton_OnLeftClick(UIMouseEvent evt, UIElement listeningElement)
		{
			UIWorldCreationAdvancedSecretSeedsList state = new UIWorldCreationAdvancedSecretSeedsList(this, this._creationState);
			Main.MenuUI.SetState(state);
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x06003E2A RID: 15914 RVA: 0x0061BD30 File Offset: 0x00619F30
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

		// Token: 0x06003E2B RID: 15915 RVA: 0x0061BE28 File Offset: 0x0061A028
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

		// Token: 0x06003E2C RID: 15916 RVA: 0x0061BEC4 File Offset: 0x0061A0C4
		private void ClickSeedOption(UIMouseEvent evt, UIElement listeningElement)
		{
			AWorldGenerationOption optionValue = ((GroupOptionButton<AWorldGenerationOption>)listeningElement).OptionValue;
			this._creationState.ToggleSeedOption(optionValue);
			this.UpdateContents();
		}

		// Token: 0x06003E2D RID: 15917 RVA: 0x0061BEF0 File Offset: 0x0061A0F0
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

		// Token: 0x06003E2E RID: 15918 RVA: 0x0061C01C File Offset: 0x0061A21C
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

		// Token: 0x06003E2F RID: 15919 RVA: 0x0061C0A0 File Offset: 0x0061A2A0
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

		// Token: 0x06003E30 RID: 15920 RVA: 0x0061C2E4 File Offset: 0x0061A4E4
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

		// Token: 0x06003E31 RID: 15921 RVA: 0x0061C350 File Offset: 0x0061A550
		private void ShowSecretSeedDescription(UIMouseEvent evt, UIElement listeningElement)
		{
			DynamicSpriteFont value = FontAssets.MouseText.Value;
			string joinedSecretSeedString = this._creationState.GetJoinedSecretSeedString(value, this._descriptionText.GetInnerDimensions().Width / 0.7f, this._descriptionText.GetInnerDimensions().Height / 0.7f);
			this._descriptionText.SetText(joinedSecretSeedString);
			this._titleText.SetText(Language.GetText("UI.WorldDescriptionSecretSeeds_Title"));
		}

		// Token: 0x06003E32 RID: 15922 RVA: 0x0061C3C2 File Offset: 0x0061A5C2
		private void ShowOptionDescription(LocalizedText description, LocalizedText title)
		{
			this._descriptionText.SetText(description);
			if (title != null)
			{
				this._titleText.SetText(title);
			}
		}

		// Token: 0x06003E33 RID: 15923 RVA: 0x0061C3DF File Offset: 0x0061A5DF
		private void ClearOptionDescription(UIMouseEvent evt, UIElement listeningElement)
		{
			this.ShowOptionDescription(Language.GetText("UI.WorldDescriptionDefault"), Language.GetText("UI.WorldDescriptionDefault_Title"));
		}

		// Token: 0x06003E34 RID: 15924 RVA: 0x0061C3FC File Offset: 0x0061A5FC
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

		// Token: 0x06003E35 RID: 15925 RVA: 0x0061C614 File Offset: 0x0061A814
		private void ClickRandomizeSeed(UIMouseEvent evt, UIElement listeningElement)
		{
			this._creationState.RandomizeSeed();
			this.UpdateContents();
		}

		// Token: 0x06003E36 RID: 15926 RVA: 0x0061C627 File Offset: 0x0061A827
		private void Click_SetSeed(UIMouseEvent evt, UIElement listeningElement)
		{
			this._creationState.OpenSeedInputMenu();
		}

		// Token: 0x06003E37 RID: 15927 RVA: 0x0061C634 File Offset: 0x0061A834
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

		// Token: 0x06003E38 RID: 15928 RVA: 0x0061C704 File Offset: 0x0061A904
		private void Click_GoBack(UIMouseEvent evt, UIElement listeningElement)
		{
			this.GoBack();
		}

		// Token: 0x06003E39 RID: 15929 RVA: 0x0061C70C File Offset: 0x0061A90C
		private void GoBack()
		{
			this._creationState.ResetSpecialSeedRing();
			this._creationState.SetGoBackTarget(this._creationState);
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			Main.MenuUI.SetState(this._creationState);
		}

		// Token: 0x06003E3A RID: 15930 RVA: 0x0061C75C File Offset: 0x0061A95C
		private void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BackgroundColor = new Color(73, 94, 171);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x06003E3B RID: 15931 RVA: 0x0061C7B1 File Offset: 0x0061A9B1
		private void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BackgroundColor = new Color(63, 82, 151) * 0.8f;
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x06003E3C RID: 15932 RVA: 0x0061C7F0 File Offset: 0x0061A9F0
		public override void Draw(SpriteBatch spriteBatch)
		{
			base.Draw(spriteBatch);
			this.SetupGamepadPoints(spriteBatch);
			this._creationState.DrawSeedSystems(spriteBatch);
		}

		// Token: 0x06003E3D RID: 15933 RVA: 0x0061C80C File Offset: 0x0061AA0C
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

		// Token: 0x06003E3E RID: 15934 RVA: 0x0061C8FC File Offset: 0x0061AAFC
		public GroupOptionButton<bool> GetSecretSeedButton()
		{
			return this._secretSeedButton;
		}

		// Token: 0x06003E3F RID: 15935 RVA: 0x0061C704 File Offset: 0x0061A904
		public void HandleBackButtonUsage()
		{
			this.GoBack();
		}

		// Token: 0x04006A99 RID: 27289
		private UIWorldCreation _creationState;

		// Token: 0x04006A9A RID: 27290
		private UIText _descriptionText;

		// Token: 0x04006A9B RID: 27291
		private UIText _titleText;

		// Token: 0x04006A9C RID: 27292
		private UICharacterNameButton _seedPlate;

		// Token: 0x04006A9D RID: 27293
		private UIElement _backButton;

		// Token: 0x04006A9E RID: 27294
		private UIElement _optionList;

		// Token: 0x04006A9F RID: 27295
		private UIElement _randomButton;

		// Token: 0x04006AA0 RID: 27296
		private GroupOptionButton<AWorldGenerationOption>[] _seedButtons;

		// Token: 0x04006AA1 RID: 27297
		private UIElement _seedButtonRegion;

		// Token: 0x04006AA2 RID: 27298
		private GroupOptionButton<bool> _secretSeedButton;

		// Token: 0x04006AA3 RID: 27299
		private bool _allowScrolling;

		// Token: 0x04006AA4 RID: 27300
		private UIGamepadHelper _helper;

		// Token: 0x020007E5 RID: 2021
		private struct WorldSpecialSeedOption
		{
			// Token: 0x04006AA5 RID: 27301
			public AWorldGenerationOption Seed;

			// Token: 0x04006AA6 RID: 27302
			public UIElement Element;

			// Token: 0x04006AA7 RID: 27303
			public LocalizedText Description;

			// Token: 0x04006AA8 RID: 27304
			public LocalizedText Title;
		}
	}
}
