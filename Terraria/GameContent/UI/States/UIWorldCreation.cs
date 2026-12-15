using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Graphics;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.UI.Elements;
using Terraria.Graphics;
using Terraria.Graphics.Renderers;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.Social;
using Terraria.Testing;
using Terraria.UI;
using Terraria.UI.Gamepad;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x02000804 RID: 2052
	public class UIWorldCreation : UIState, IHaveBackButtonCommand
	{
		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06003F6E RID: 16238 RVA: 0x006260EC File Offset: 0x006242EC
		// (set) Token: 0x06003F6F RID: 16239 RVA: 0x006260F3 File Offset: 0x006242F3
		private UIWorldCreation.WorldSizeId _optionSize
		{
			get
			{
				return (UIWorldCreation.WorldSizeId)WorldGen.GetWorldSize();
			}
			set
			{
				WorldGen.SetWorldSize((int)value);
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06003F70 RID: 16240 RVA: 0x006260FB File Offset: 0x006242FB
		// (set) Token: 0x06003F71 RID: 16241 RVA: 0x00626102 File Offset: 0x00624302
		private UIWorldCreation.WorldDifficultyId _optionDifficulty
		{
			get
			{
				return (UIWorldCreation.WorldDifficultyId)Main.GameMode;
			}
			set
			{
				Main.GameMode = (int)value;
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06003F72 RID: 16242 RVA: 0x0062610A File Offset: 0x0062430A
		// (set) Token: 0x06003F73 RID: 16243 RVA: 0x00626113 File Offset: 0x00624313
		private UIWorldCreation.WorldEvilId _optionEvil
		{
			get
			{
				return WorldGen.WorldGenParam_Evil + UIWorldCreation.WorldEvilId.Corruption;
			}
			set
			{
				WorldGen.WorldGenParam_Evil = value - UIWorldCreation.WorldEvilId.Corruption;
			}
		}

		// Token: 0x06003F74 RID: 16244 RVA: 0x00626120 File Offset: 0x00624320
		public UIWorldCreation()
		{
			this._goBackTarget = this;
			this.BuildPage();
			this.SeedDust.Clear();
			this.SeedParticleSystem.Clear();
			this.ResetSpecialSeedRing();
		}

		// Token: 0x06003F75 RID: 16245 RVA: 0x006261CE File Offset: 0x006243CE
		public void SetGoBackTarget(UIState state)
		{
			this._goBackTarget = state;
		}

		// Token: 0x06003F76 RID: 16246 RVA: 0x006261D8 File Offset: 0x006243D8
		private void BuildPage()
		{
			int num = 18;
			base.RemoveAllChildren();
			UIElement uielement = new UIElement
			{
				Width = StyleDimension.FromPixels(500f),
				Height = StyleDimension.FromPixels(434f + (float)num),
				Top = StyleDimension.FromPixels(170f - (float)num),
				HAlign = 0.5f,
				VAlign = 0f
			};
			uielement.SetPadding(0f);
			base.Append(uielement);
			UIPanel uipanel = new UIPanel
			{
				Width = StyleDimension.FromPercent(1f),
				Height = StyleDimension.FromPixels((float)(280 + num)),
				Top = StyleDimension.FromPixels(50f),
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

		// Token: 0x06003F77 RID: 16247 RVA: 0x0062633E File Offset: 0x0062453E
		private void PreparePreviouslyUnlockedSecretSeeds()
		{
			SecretSeedsTracker.PrepareInterface();
		}

		// Token: 0x06003F78 RID: 16248 RVA: 0x00626348 File Offset: 0x00624548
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
			float num = 0f;
			float num2 = 88f;
			float num3 = 44f;
			float num4 = num2 + num3;
			float pixels = num3;
			GroupOptionButton<bool> groupOptionButton = new GroupOptionButton<bool>(true, null, Language.GetText("UI.WorldCreationRandomizeNameDescription"), Color.White, "Images/UI/WorldCreation/IconRandomName", 1f, 0.5f, 10f)
			{
				Width = StyleDimension.FromPixelsAndPercent(40f, 0f),
				Height = new StyleDimension(40f, 0f),
				HAlign = 0f,
				Top = StyleDimension.FromPixelsAndPercent(num, 0f),
				ShowHighlightWhenSelected = false
			};
			groupOptionButton.OnLeftMouseDown += this.ClickRandomizeName;
			groupOptionButton.OnMouseOver += this.ShowOptionDescription;
			groupOptionButton.OnMouseOut += this.ClearOptionDescription;
			groupOptionButton.SetSnapPoint("RandomizeName", 0, null, null);
			uielement.Append(groupOptionButton);
			UICharacterNameButton uicharacterNameButton = new UICharacterNameButton(Language.GetText("UI.WorldCreationName"), Language.GetText("UI.WorldCreationNameEmpty"), Language.GetText("UI.WorldDescriptionName"))
			{
				Width = StyleDimension.FromPixelsAndPercent(-num4, 1f),
				HAlign = 0f,
				Left = new StyleDimension(pixels, 0f),
				Top = StyleDimension.FromPixelsAndPercent(num, 0f)
			};
			uicharacterNameButton.OnLeftMouseDown += this.Click_SetName;
			uicharacterNameButton.OnMouseOver += this.ShowOptionDescription;
			uicharacterNameButton.OnMouseOut += this.ClearOptionDescription;
			uicharacterNameButton.SetSnapPoint("Name", 0, null, null);
			uielement.Append(uicharacterNameButton);
			this._namePlate = uicharacterNameButton;
			CalculatedStyle dimensions = uicharacterNameButton.GetDimensions();
			num += dimensions.Height + 4f;
			this._advancedSeedButton = new GroupOptionButton<bool>(true, null, Language.GetText("UI.WorldCreationSeedMenuDescription"), Color.White, "Images/UI/WorldCreation/IconRandomSeed", 1f, 0.5f, 10f)
			{
				Width = StyleDimension.FromPixelsAndPercent(40f, 0f),
				Height = new StyleDimension(40f, 0f),
				HAlign = 0f,
				Top = StyleDimension.FromPixelsAndPercent(num, 0f),
				ShowHighlightWhenSelected = false
			};
			this._advancedSeedButton.OnLeftMouseDown += this.ClickAdvancedSeedMenu;
			this._advancedSeedButton.OnMouseOver += this.ShowOptionDescription;
			this._advancedSeedButton.OnMouseOut += this.ClearOptionDescription;
			this._advancedSeedButton.SetSnapPoint("RandomizeSeed", 0, null, null);
			this._advancedSeedButton.OnDraw += this.DrawSpecialSeedRingCallback;
			uielement.Append(this._advancedSeedButton);
			UICharacterNameButton uicharacterNameButton2 = new UICharacterNameButton(Language.GetText("UI.WorldCreationSeed"), Language.GetText("UI.WorldCreationSeedEmpty"), Language.GetText("UI.WorldDescriptionSeed"))
			{
				Width = StyleDimension.FromPixelsAndPercent(-num4, 1f),
				HAlign = 0f,
				Left = new StyleDimension(pixels, 0f),
				Top = StyleDimension.FromPixelsAndPercent(num, 0f),
				DistanceFromTitleToOption = 29f
			};
			uicharacterNameButton2.OnLeftMouseDown += this.Click_SetSeed;
			uicharacterNameButton2.OnMouseOver += this.ShowOptionDescription;
			uicharacterNameButton2.OnMouseOut += this.ClearOptionDescription;
			uicharacterNameButton2.SetSnapPoint("Seed", 0, null, null);
			uielement.Append(uicharacterNameButton2);
			this._seedPlate = uicharacterNameButton2;
			UIWorldCreationPreview uiworldCreationPreview = new UIWorldCreationPreview
			{
				Width = StyleDimension.FromPixels(84f),
				Height = StyleDimension.FromPixels(84f),
				HAlign = 1f,
				VAlign = 0f
			};
			uielement.Append(uiworldCreationPreview);
			this._previewPlate = uiworldCreationPreview;
			dimensions = uicharacterNameButton2.GetDimensions();
			num += dimensions.Height + 10f;
			UIWorldCreation.AddHorizontalSeparator(uielement, num + 2f);
			float usableWidthPercent = 1f;
			this.AddWorldSizeOptions(uielement, num, new UIElement.MouseEvent(this.ClickSizeOption), "size", usableWidthPercent);
			num += 48f;
			UIWorldCreation.AddHorizontalSeparator(uielement, num);
			this.AddWorldDifficultyOptions(uielement, num, new UIElement.MouseEvent(this.ClickDifficultyOption), "difficulty", usableWidthPercent);
			num += 48f;
			UIWorldCreation.AddHorizontalSeparator(uielement, num);
			this.AddWorldEvilOptions(uielement, num, new UIElement.MouseEvent(this.ClickEvilOption), "evil", usableWidthPercent);
			num += 48f;
			UIWorldCreation.AddHorizontalSeparator(uielement, num);
			this.AddDescriptionPanel(uielement, num, "desc");
			this.SetDefaultOptions();
		}

		// Token: 0x06003F79 RID: 16249 RVA: 0x0062688C File Offset: 0x00624A8C
		private static void AddHorizontalSeparator(UIElement Container, float accumualtedHeight)
		{
			UIHorizontalSeparator element = new UIHorizontalSeparator(2, true)
			{
				Width = StyleDimension.FromPercent(1f),
				Top = StyleDimension.FromPixels(accumualtedHeight - 8f),
				Color = Color.Lerp(Color.White, new Color(63, 65, 151, 255), 0.85f) * 0.9f
			};
			Container.Append(element);
		}

		// Token: 0x06003F7A RID: 16250 RVA: 0x006268FC File Offset: 0x00624AFC
		private void SetDefaultOptions()
		{
			Main.ActiveWorldFileData = new WorldFileData();
			this.AssignRandomWorldName();
			this.ClearSeed();
			this._optionSize = UIWorldCreation.WorldSizeId.Medium;
			if (Main.ActivePlayerFileData.Player.difficulty == 3)
			{
				this._optionDifficulty = UIWorldCreation.WorldDifficultyId.Creative;
			}
			this._optionEvil = UIWorldCreation.WorldEvilId.Random;
			this.UpdateSliders();
			this.UpdatePreviewPlate();
		}

		// Token: 0x06003F7B RID: 16251 RVA: 0x00626954 File Offset: 0x00624B54
		private void AddDescriptionPanel(UIElement container, float accumulatedHeight, string tagGroup)
		{
			float num = 0f;
			UISlicedImage uislicedImage = new UISlicedImage(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelHighlight", 1))
			{
				HAlign = 0.5f,
				VAlign = 1f,
				Width = StyleDimension.FromPixelsAndPercent(-num * 2f, 1f),
				Left = StyleDimension.FromPixels(-num),
				Height = StyleDimension.FromPixelsAndPercent(40f, 0f),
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
				Height = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Top = StyleDimension.FromPixelsAndPercent(5f, 0f)
			};
			uitext.PaddingLeft = 5f;
			uitext.PaddingRight = 5f;
			uitext.PaddingTop = 6f;
			uitext.DynamicallyScaleDownToWidth = true;
			uislicedImage.Append(uitext);
			this._descriptionText = uitext;
		}

		// Token: 0x06003F7C RID: 16252 RVA: 0x00626AA4 File Offset: 0x00624CA4
		private void AddWorldSizeOptions(UIElement container, float accumualtedHeight, UIElement.MouseEvent clickEvent, string tagGroup, float usableWidthPercent)
		{
			UIWorldCreation.WorldSizeId[] array = new UIWorldCreation.WorldSizeId[]
			{
				UIWorldCreation.WorldSizeId.Small,
				UIWorldCreation.WorldSizeId.Medium,
				UIWorldCreation.WorldSizeId.Large
			};
			LocalizedText[] array2 = new LocalizedText[]
			{
				Lang.menu[92],
				Lang.menu[93],
				Lang.menu[94]
			};
			LocalizedText[] array3 = new LocalizedText[]
			{
				Language.GetText("UI.WorldDescriptionSizeSmall"),
				Language.GetText("UI.WorldDescriptionSizeMedium"),
				Language.GetText("UI.WorldDescriptionSizeLarge")
			};
			Color[] array4 = new Color[]
			{
				Color.Cyan,
				Color.Lerp(Color.Cyan, Color.LimeGreen, 0.5f),
				Color.LimeGreen
			};
			string[] array5 = new string[]
			{
				"Images/UI/WorldCreation/IconSizeSmall",
				"Images/UI/WorldCreation/IconSizeMedium",
				"Images/UI/WorldCreation/IconSizeLarge"
			};
			GroupOptionButton<UIWorldCreation.WorldSizeId>[] array6 = new GroupOptionButton<UIWorldCreation.WorldSizeId>[array.Length];
			for (int i = 0; i < array6.Length; i++)
			{
				GroupOptionButton<UIWorldCreation.WorldSizeId> groupOptionButton = new GroupOptionButton<UIWorldCreation.WorldSizeId>(array[i], array2[i], array3[i], array4[i], array5[i], 1f, 1f, 16f);
				groupOptionButton.Width = StyleDimension.FromPixelsAndPercent((float)(-4 * (array6.Length - 1)), 1f / (float)array6.Length * usableWidthPercent);
				groupOptionButton.Left = StyleDimension.FromPercent(1f - usableWidthPercent);
				groupOptionButton.HAlign = (float)i / (float)(array6.Length - 1);
				groupOptionButton.Top.Set(accumualtedHeight, 0f);
				groupOptionButton.OnLeftMouseDown += clickEvent;
				groupOptionButton.OnMouseOver += this.ShowOptionDescription;
				groupOptionButton.OnMouseOut += this.ClearOptionDescription;
				groupOptionButton.SetSnapPoint(tagGroup, i, null, null);
				container.Append(groupOptionButton);
				array6[i] = groupOptionButton;
			}
			this._sizeButtons = array6;
		}

		// Token: 0x06003F7D RID: 16253 RVA: 0x00626C84 File Offset: 0x00624E84
		private void AddWorldDifficultyOptions(UIElement container, float accumualtedHeight, UIElement.MouseEvent clickEvent, string tagGroup, float usableWidthPercent)
		{
			UIWorldCreation.WorldDifficultyId[] array = new UIWorldCreation.WorldDifficultyId[]
			{
				UIWorldCreation.WorldDifficultyId.Creative,
				UIWorldCreation.WorldDifficultyId.Normal,
				UIWorldCreation.WorldDifficultyId.Expert,
				UIWorldCreation.WorldDifficultyId.Master
			};
			LocalizedText[] array2 = new LocalizedText[]
			{
				Language.GetText("UI.Creative"),
				Language.GetText("UI.Normal"),
				Language.GetText("UI.Expert"),
				Language.GetText("UI.Master")
			};
			LocalizedText[] array3 = new LocalizedText[]
			{
				Language.GetText("UI.WorldDescriptionCreative"),
				Language.GetText("UI.WorldDescriptionNormal"),
				Language.GetText("UI.WorldDescriptionExpert"),
				Language.GetText("UI.WorldDescriptionMaster")
			};
			Color[] array4 = new Color[]
			{
				Main.creativeModeColor,
				Color.White,
				Main.mcColor,
				Main.hcColor
			};
			string[] array5 = new string[]
			{
				"Images/UI/WorldCreation/IconDifficultyCreative",
				"Images/UI/WorldCreation/IconDifficultyNormal",
				"Images/UI/WorldCreation/IconDifficultyExpert",
				"Images/UI/WorldCreation/IconDifficultyMaster"
			};
			GroupOptionButton<UIWorldCreation.WorldDifficultyId>[] array6 = new GroupOptionButton<UIWorldCreation.WorldDifficultyId>[array.Length];
			bool flag = GameCulture.FromCultureName(GameCulture.CultureName.Russian).IsActive || GameCulture.FromCultureName(GameCulture.CultureName.Japanese).IsActive;
			for (int i = 0; i < array6.Length; i++)
			{
				float textSize = (i == 0 && flag) ? 0.75f : 1f;
				GroupOptionButton<UIWorldCreation.WorldDifficultyId> groupOptionButton = new GroupOptionButton<UIWorldCreation.WorldDifficultyId>(array[i], array2[i], array3[i], array4[i], array5[i], textSize, 1f, 16f);
				groupOptionButton.Width = StyleDimension.FromPixelsAndPercent((float)(-1 * (array6.Length - 1)), 1f / (float)array6.Length * usableWidthPercent);
				groupOptionButton.Left = StyleDimension.FromPercent(1f - usableWidthPercent);
				groupOptionButton.HAlign = (float)i / (float)(array6.Length - 1);
				groupOptionButton.Top.Set(accumualtedHeight, 0f);
				groupOptionButton.OnLeftMouseDown += clickEvent;
				groupOptionButton.OnMouseOver += this.ShowOptionDescription;
				groupOptionButton.OnMouseOut += this.ClearOptionDescription;
				groupOptionButton.SetSnapPoint(tagGroup, i, null, null);
				container.Append(groupOptionButton);
				array6[i] = groupOptionButton;
			}
			this._difficultyButtons = array6;
		}

		// Token: 0x06003F7E RID: 16254 RVA: 0x00626EC0 File Offset: 0x006250C0
		private void AddWorldEvilOptions(UIElement container, float accumualtedHeight, UIElement.MouseEvent clickEvent, string tagGroup, float usableWidthPercent)
		{
			UIWorldCreation.WorldEvilId[] array = new UIWorldCreation.WorldEvilId[]
			{
				UIWorldCreation.WorldEvilId.Random,
				UIWorldCreation.WorldEvilId.Corruption,
				UIWorldCreation.WorldEvilId.Crimson
			};
			LocalizedText[] array2 = new LocalizedText[]
			{
				Lang.misc[103],
				Lang.misc[101],
				Lang.misc[102]
			};
			LocalizedText[] array3 = new LocalizedText[]
			{
				Language.GetText("UI.WorldDescriptionEvilRandom"),
				Language.GetText("UI.WorldDescriptionEvilCorrupt"),
				Language.GetText("UI.WorldDescriptionEvilCrimson")
			};
			Color[] array4 = new Color[]
			{
				Color.White,
				Color.MediumPurple,
				Color.IndianRed
			};
			string[] array5 = new string[]
			{
				"Images/UI/WorldCreation/IconEvilRandom",
				"Images/UI/WorldCreation/IconEvilCorruption",
				"Images/UI/WorldCreation/IconEvilCrimson"
			};
			GroupOptionButton<UIWorldCreation.WorldEvilId>[] array6 = new GroupOptionButton<UIWorldCreation.WorldEvilId>[array.Length];
			for (int i = 0; i < array6.Length; i++)
			{
				GroupOptionButton<UIWorldCreation.WorldEvilId> groupOptionButton = new GroupOptionButton<UIWorldCreation.WorldEvilId>(array[i], array2[i], array3[i], array4[i], array5[i], 1f, 1f, 16f);
				groupOptionButton.Width = StyleDimension.FromPixelsAndPercent((float)(-4 * (array6.Length - 1)), 1f / (float)array6.Length * usableWidthPercent);
				groupOptionButton.Left = StyleDimension.FromPercent(1f - usableWidthPercent);
				groupOptionButton.HAlign = (float)i / (float)(array6.Length - 1);
				groupOptionButton.Top.Set(accumualtedHeight, 0f);
				groupOptionButton.OnLeftMouseDown += clickEvent;
				groupOptionButton.OnMouseOver += this.ShowOptionDescription;
				groupOptionButton.OnMouseOut += this.ClearOptionDescription;
				groupOptionButton.SetSnapPoint(tagGroup, i, null, null);
				container.Append(groupOptionButton);
				array6[i] = groupOptionButton;
			}
			this._evilButtons = array6;
		}

		// Token: 0x06003F7F RID: 16255 RVA: 0x0062708F File Offset: 0x0062528F
		private void ClickRandomizeName(UIMouseEvent evt, UIElement listeningElement)
		{
			this.AssignRandomWorldName();
			this.UpdateInputFields();
			this.UpdateSliders();
			this.UpdatePreviewPlate();
		}

		// Token: 0x06003F80 RID: 16256 RVA: 0x006270AC File Offset: 0x006252AC
		private void ClickAdvancedSeedMenu(UIMouseEvent evt, UIElement listeningElement)
		{
			this.ResetSpecialSeedRing();
			UIWorldCreationAdvanced uiworldCreationAdvanced = new UIWorldCreationAdvanced(this, false);
			this.SetGoBackTarget(uiworldCreationAdvanced);
			Main.MenuUI.SetState(uiworldCreationAdvanced);
		}

		// Token: 0x06003F81 RID: 16257 RVA: 0x006270D9 File Offset: 0x006252D9
		public void ClearSeedText()
		{
			this._optionSeed = "";
			this._isSpecialSeedText = false;
			this.UpdateInputFields();
		}

		// Token: 0x06003F82 RID: 16258 RVA: 0x006270F3 File Offset: 0x006252F3
		public void ClearSeed()
		{
			this._optionSeed = string.Empty;
			this._isSpecialSeedText = false;
			this._secretSeedTextsEntered.Clear();
			this._disabledSecretSeedTextsEntered.Clear();
			WorldGenerationOptions.Reset();
			WorldGen.SecretSeed.ClearAllSeeds();
			this.PreparePreviouslyUnlockedSecretSeeds();
			this.UpdateInputFields();
		}

		// Token: 0x06003F83 RID: 16259 RVA: 0x00627134 File Offset: 0x00625334
		public void RandomizeSeed()
		{
			this._optionSeed = Main.rand.Next().ToString();
			this._isSpecialSeedText = false;
			this.UpdateInputFields();
			this.UpdateSliders();
			this.UpdatePreviewPlate();
		}

		// Token: 0x06003F84 RID: 16260 RVA: 0x00627174 File Offset: 0x00625374
		private void ClickSizeOption(UIMouseEvent evt, UIElement listeningElement)
		{
			GroupOptionButton<UIWorldCreation.WorldSizeId> groupOptionButton = (GroupOptionButton<UIWorldCreation.WorldSizeId>)listeningElement;
			this._optionSize = groupOptionButton.OptionValue;
			GroupOptionButton<UIWorldCreation.WorldSizeId>[] sizeButtons = this._sizeButtons;
			for (int i = 0; i < sizeButtons.Length; i++)
			{
				sizeButtons[i].SetCurrentOption(groupOptionButton.OptionValue);
			}
			this.UpdatePreviewPlate();
		}

		// Token: 0x06003F85 RID: 16261 RVA: 0x006271C0 File Offset: 0x006253C0
		private void ClickDifficultyOption(UIMouseEvent evt, UIElement listeningElement)
		{
			GroupOptionButton<UIWorldCreation.WorldDifficultyId> groupOptionButton = (GroupOptionButton<UIWorldCreation.WorldDifficultyId>)listeningElement;
			this._optionDifficulty = groupOptionButton.OptionValue;
			GroupOptionButton<UIWorldCreation.WorldDifficultyId>[] difficultyButtons = this._difficultyButtons;
			for (int i = 0; i < difficultyButtons.Length; i++)
			{
				difficultyButtons[i].SetCurrentOption(groupOptionButton.OptionValue);
			}
			this.UpdatePreviewPlate();
		}

		// Token: 0x06003F86 RID: 16262 RVA: 0x0062720C File Offset: 0x0062540C
		private void ClickEvilOption(UIMouseEvent evt, UIElement listeningElement)
		{
			GroupOptionButton<UIWorldCreation.WorldEvilId> groupOptionButton = (GroupOptionButton<UIWorldCreation.WorldEvilId>)listeningElement;
			this._optionEvil = groupOptionButton.OptionValue;
			GroupOptionButton<UIWorldCreation.WorldEvilId>[] evilButtons = this._evilButtons;
			for (int i = 0; i < evilButtons.Length; i++)
			{
				evilButtons[i].SetCurrentOption(groupOptionButton.OptionValue);
			}
			this.UpdatePreviewPlate();
		}

		// Token: 0x06003F87 RID: 16263 RVA: 0x00627255 File Offset: 0x00625455
		private void UpdatePreviewPlate()
		{
			this._previewPlate.UpdateOption((byte)this._optionDifficulty, (byte)this._optionEvil, (byte)this._optionSize);
		}

		// Token: 0x06003F88 RID: 16264 RVA: 0x00627278 File Offset: 0x00625478
		private void UpdateSliders()
		{
			GroupOptionButton<UIWorldCreation.WorldSizeId>[] sizeButtons = this._sizeButtons;
			for (int i = 0; i < sizeButtons.Length; i++)
			{
				sizeButtons[i].SetCurrentOption(this._optionSize);
			}
			GroupOptionButton<UIWorldCreation.WorldDifficultyId>[] difficultyButtons = this._difficultyButtons;
			for (int i = 0; i < difficultyButtons.Length; i++)
			{
				difficultyButtons[i].SetCurrentOption(this._optionDifficulty);
			}
			GroupOptionButton<UIWorldCreation.WorldEvilId>[] evilButtons = this._evilButtons;
			for (int i = 0; i < evilButtons.Length; i++)
			{
				evilButtons[i].SetCurrentOption(this._optionEvil);
			}
		}

		// Token: 0x06003F89 RID: 16265 RVA: 0x006272F0 File Offset: 0x006254F0
		public void ShowOptionDescription(UIMouseEvent evt, UIElement listeningElement)
		{
			LocalizedText localizedText = null;
			GroupOptionButton<UIWorldCreation.WorldSizeId> groupOptionButton = listeningElement as GroupOptionButton<UIWorldCreation.WorldSizeId>;
			if (groupOptionButton != null)
			{
				localizedText = groupOptionButton.Description;
			}
			GroupOptionButton<UIWorldCreation.WorldDifficultyId> groupOptionButton2 = listeningElement as GroupOptionButton<UIWorldCreation.WorldDifficultyId>;
			if (groupOptionButton2 != null)
			{
				localizedText = groupOptionButton2.Description;
			}
			GroupOptionButton<UIWorldCreation.WorldEvilId> groupOptionButton3 = listeningElement as GroupOptionButton<UIWorldCreation.WorldEvilId>;
			if (groupOptionButton3 != null)
			{
				localizedText = groupOptionButton3.Description;
			}
			UICharacterNameButton uicharacterNameButton = listeningElement as UICharacterNameButton;
			if (uicharacterNameButton != null)
			{
				localizedText = uicharacterNameButton.Description;
			}
			GroupOptionButton<bool> groupOptionButton4 = listeningElement as GroupOptionButton<bool>;
			if (groupOptionButton4 != null)
			{
				localizedText = groupOptionButton4.Description;
			}
			if (localizedText != null)
			{
				this._descriptionText.SetText(localizedText);
			}
		}

		// Token: 0x06003F8A RID: 16266 RVA: 0x00627369 File Offset: 0x00625569
		public void ClearOptionDescription(UIMouseEvent evt, UIElement listeningElement)
		{
			this._descriptionText.SetText(Language.GetText("UI.WorldDescriptionDefault"));
		}

		// Token: 0x06003F8B RID: 16267 RVA: 0x00627380 File Offset: 0x00625580
		private void MakeBackAndCreatebuttons(UIElement outerContainer)
		{
			UITextPanel<LocalizedText> uitextPanel = new UITextPanel<LocalizedText>(Language.GetText("UI.Back"), 0.7f, true)
			{
				Width = StyleDimension.FromPixelsAndPercent(-10f, 0.5f),
				Height = StyleDimension.FromPixels(50f),
				VAlign = 1f,
				HAlign = 0f,
				Top = StyleDimension.FromPixels(-45f)
			};
			uitextPanel.OnMouseOver += this.FadedMouseOver;
			uitextPanel.OnMouseOut += this.FadedMouseOut;
			uitextPanel.OnLeftMouseDown += this.Click_GoBack;
			uitextPanel.SetSnapPoint("Back", 0, null, null);
			outerContainer.Append(uitextPanel);
			UITextPanel<LocalizedText> uitextPanel2 = new UITextPanel<LocalizedText>(Language.GetText("UI.Create"), 0.7f, true)
			{
				Width = StyleDimension.FromPixelsAndPercent(-10f, 0.5f),
				Height = StyleDimension.FromPixels(50f),
				VAlign = 1f,
				HAlign = 1f,
				Top = StyleDimension.FromPixels(-45f)
			};
			uitextPanel2.OnMouseOver += this.FadedMouseOver;
			uitextPanel2.OnMouseOut += this.FadedMouseOut;
			uitextPanel2.OnLeftMouseDown += this.Click_NamingAndCreating;
			uitextPanel2.SetSnapPoint("Create", 0, null, null);
			outerContainer.Append(uitextPanel2);
		}

		// Token: 0x06003F8C RID: 16268 RVA: 0x00627505 File Offset: 0x00625705
		private void Click_GoBack(UIMouseEvent evt, UIElement listeningElement)
		{
			UIWorldCreation.GoBack();
		}

		// Token: 0x06003F8D RID: 16269 RVA: 0x0062750C File Offset: 0x0062570C
		private static void GoBack()
		{
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			Main.OpenWorldSelectUI();
		}

		// Token: 0x06003F8E RID: 16270 RVA: 0x00627528 File Offset: 0x00625728
		private void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BackgroundColor = new Color(73, 94, 171);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x06003F8F RID: 16271 RVA: 0x0061C7B1 File Offset: 0x0061A9B1
		private void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BackgroundColor = new Color(63, 82, 151) * 0.8f;
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x06003F90 RID: 16272 RVA: 0x00627580 File Offset: 0x00625780
		private void Click_SetName(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.clrInput();
			UIVirtualKeyboard state = new UIVirtualKeyboard(Lang.menu[48].Value, "", new UIVirtualKeyboard.KeyboardSubmitEvent(this.OnFinishedSettingName), new Action(this.GoBackHere), 0, true, 27);
			Main.MenuUI.SetState(state);
		}

		// Token: 0x06003F91 RID: 16273 RVA: 0x006275E6 File Offset: 0x006257E6
		private void Click_SetSeed(UIMouseEvent evt, UIElement listeningElement)
		{
			this.OpenSeedInputMenu();
		}

		// Token: 0x06003F92 RID: 16274 RVA: 0x006275F0 File Offset: 0x006257F0
		public void OpenSeedInputMenu()
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.clrInput();
			UIVirtualKeyboard state = new UIVirtualKeyboard(Language.GetTextValue("UI.EnterSeed"), "", new UIVirtualKeyboard.KeyboardSubmitEvent(this.OnFinishedSettingSeed), new Action(this.GoBackHere), 0, true, int.MaxValue);
			Main.MenuUI.SetState(state);
		}

		// Token: 0x06003F93 RID: 16275 RVA: 0x00627658 File Offset: 0x00625858
		private void Click_NamingAndCreating(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			if (string.IsNullOrEmpty(this._optionwWorldName))
			{
				this._optionwWorldName = "";
				Main.clrInput();
				UIVirtualKeyboard state = new UIVirtualKeyboard(Lang.menu[48].Value, "", new UIVirtualKeyboard.KeyboardSubmitEvent(this.OnFinishedNamingAndCreating), new Action(this.GoBackHere), 0, false, 27);
				Main.MenuUI.SetState(state);
				return;
			}
			this.FinishCreatingWorld();
		}

		// Token: 0x06003F94 RID: 16276 RVA: 0x006276DD File Offset: 0x006258DD
		private void OnFinishedSettingName(string name)
		{
			this._optionwWorldName = name.Trim();
			this.UpdateInputFields();
			this.GoBackHere();
		}

		// Token: 0x06003F95 RID: 16277 RVA: 0x006276F8 File Offset: 0x006258F8
		private void UpdateInputFields()
		{
			this._namePlate.SetContents(this._optionwWorldName);
			this._namePlate.Recalculate();
			this._namePlate.TrimDisplayIfOverElementDimensions(27);
			this._namePlate.Recalculate();
			this.FillSeedContent(this._seedPlate);
		}

		// Token: 0x06003F96 RID: 16278 RVA: 0x00627745 File Offset: 0x00625945
		public void FillSeedContent(UICharacterNameButton button)
		{
			button.SetContents(this._optionSeed);
			button.Recalculate();
			button.TrimDisplayIfOverElementDimensions(WorldFileData.MAX_USER_SEED_TEXT_LENGTH);
			button.Recalculate();
		}

		// Token: 0x06003F97 RID: 16279 RVA: 0x0062776A File Offset: 0x0062596A
		public void ToggleSeedOption(AWorldGenerationOption seedOption)
		{
			if (this._isSpecialSeedText)
			{
				this._optionSeed = string.Empty;
				this._isSpecialSeedText = false;
				this.UpdateInputFields();
				this.UpdateSliders();
				this.UpdatePreviewPlate();
			}
			seedOption.Enabled = !seedOption.Enabled;
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06003F98 RID: 16280 RVA: 0x006277A7 File Offset: 0x006259A7
		public bool HasEnteredSpecialSeed
		{
			get
			{
				return this._secretSeedTextsEntered.Count > 0;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06003F99 RID: 16281 RVA: 0x006277B7 File Offset: 0x006259B7
		public bool HasDisabledSecretSeed
		{
			get
			{
				return this._disabledSecretSeedTextsEntered.Count > 0;
			}
		}

		// Token: 0x06003F9A RID: 16282 RVA: 0x006277C8 File Offset: 0x006259C8
		public void EnableSecretSeedOptions(bool enabled)
		{
			if (enabled)
			{
				for (int i = 0; i < this._disabledSecretSeedTextsEntered.Count; i++)
				{
					WorldGen.SecretSeed secretSeed;
					if (WorldGen.SecretSeed.CheckInputForSecretSeed(this._disabledSecretSeedTextsEntered[i], out secretSeed) && !secretSeed.Enabled)
					{
						this._secretSeedTextsEntered.Add(this._disabledSecretSeedTextsEntered[i]);
						WorldGen.SecretSeed.Enable(secretSeed, false);
					}
				}
				this._disabledSecretSeedTextsEntered.Clear();
				return;
			}
			this._disabledSecretSeedTextsEntered.Clear();
			this._disabledSecretSeedTextsEntered.AddRange(this._secretSeedTextsEntered);
			WorldGen.SecretSeed.ClearAllSeeds();
			this._secretSeedTextsEntered.Clear();
		}

		// Token: 0x06003F9B RID: 16283 RVA: 0x00627864 File Offset: 0x00625A64
		public string GetJoinedSecretSeedString(DynamicSpriteFont font, float maxWidth, float maxHeight)
		{
			float num = 0f;
			string text = string.Empty;
			List<string> list = this.HasEnteredSpecialSeed ? this._secretSeedTextsEntered : this._disabledSecretSeedTextsEntered;
			if (list.Count == 0)
			{
				return "-";
			}
			string text2 = list[0];
			for (int i = 1; i < list.Count; i++)
			{
				string text3 = string.Format("{0}|{1}", text2, list[i]);
				if (font.MeasureString(text3).X >= maxWidth)
				{
					if (num <= maxHeight)
					{
						text = text + text2 + "\n";
					}
					num += (float)font.LineSpacing;
					text3 = list[i];
				}
				text2 = text3;
			}
			if (num <= maxHeight)
			{
				text += text2;
			}
			return text;
		}

		// Token: 0x06003F9C RID: 16284 RVA: 0x0062791C File Offset: 0x00625B1C
		private void OnFinishedSettingSeed(string seed)
		{
			this._optionSeed = seed.Trim();
			string optionSeed;
			string text;
			List<string> secretSeedTextsEntered;
			if (WorldFileData.TryApplyingCopiedSeed(this._optionSeed, true, out optionSeed, out text, out secretSeedTextsEntered))
			{
				this._optionSeed = optionSeed;
				this._secretSeedTextsEntered = secretSeedTextsEntered;
				this._disabledSecretSeedTextsEntered.Clear();
			}
			else
			{
				this._optionSeed = Utils.TrimUserString(this._optionSeed, WorldFileData.MAX_USER_SEED_TEXT_LENGTH);
				AWorldGenerationOption optionFromSeedText = WorldGenerationOptions.GetOptionFromSeedText(this._optionSeed);
				this._isSpecialSeedText = (optionFromSeedText != null);
				if (this._isSpecialSeedText)
				{
					WorldGenerationOptions.SelectOption(optionFromSeedText);
					SoundEngine.PlaySound(24, -1, -1, 1, 1f, 0f);
				}
				WorldGen.SecretSeed secretSeed;
				if (WorldGen.SecretSeed.CheckInputForSecretSeed(this._optionSeed, out secretSeed))
				{
					if (!secretSeed.Enabled)
					{
						this._secretSeedTextsEntered.Add(this._optionSeed);
						WorldGen.SecretSeed.Enable(secretSeed, true);
						this.EnableSecretSeedOptions(true);
						CalculatedStyle dimensions = this._advancedSeedButton.GetDimensions();
						if (this._goBackTarget != this)
						{
							UIWorldCreationAdvanced uiworldCreationAdvanced = this._goBackTarget as UIWorldCreationAdvanced;
							if (uiworldCreationAdvanced != null)
							{
								uiworldCreationAdvanced.RefreshSecretSeedButton();
								dimensions = uiworldCreationAdvanced.GetSecretSeedButton().GetDimensions();
								uiworldCreationAdvanced.GetSecretSeedButton().SetCurrentOption(this.HasEnteredSpecialSeed);
							}
						}
						Vector2 vector = dimensions.Center();
						Vector2 value = Main.rand.NextVector2Circular(5f, 5f);
						this.Spawn_RainbowRodHit(new ParticleOrchestraSettings
						{
							PositionInWorld = vector,
							MovementVector = new Vector2(16f, 0f) + value
						});
						if (this._goBackTarget != this)
						{
							this.Spawn_RainbowRodHit(new ParticleOrchestraSettings
							{
								PositionInWorld = vector,
								MovementVector = new Vector2(16f, 0f) - value
							});
						}
						Vector2 value2 = Main.rand.NextVector2Circular(5f, 5f);
						this.Spawn_RainbowRodHit(new ParticleOrchestraSettings
						{
							PositionInWorld = vector,
							MovementVector = new Vector2(0f, 16f) + value2
						});
						if (this._goBackTarget != this)
						{
							this.Spawn_RainbowRodHit(new ParticleOrchestraSettings
							{
								PositionInWorld = vector,
								MovementVector = new Vector2(0f, 16f) - value2
							});
						}
						for (int i = 0; i < 3; i++)
						{
							this.Spawn_BestReforge(new ParticleOrchestraSettings
							{
								PositionInWorld = vector + new Vector2(dimensions.Width * 0.25f * (float)(i - 1), 0f)
							});
						}
					}
					this.ClearSeedText();
				}
			}
			this.UpdateInputFields();
			this.UpdateSliders();
			this.UpdatePreviewPlate();
			if (this.SubmitSeed != null)
			{
				this.SubmitSeed();
			}
			this.GoBackHere();
		}

		// Token: 0x06003F9D RID: 16285 RVA: 0x00627BE0 File Offset: 0x00625DE0
		private void Spawn_BestReforge(ParticleOrchestraSettings settings)
		{
			Vector2 accelerationPerFrame = new Vector2(0f, 0.16350001f);
			Asset<Texture2D> textureAsset = Main.Assets.Request<Texture2D>("Images/UI/Creative/Research_Spark", 1);
			for (int i = 0; i < 8; i++)
			{
				Vector2 value = Main.rand.NextVector2Circular(3f, 4f);
				this.SeedParticleSystem.Add(new CreativeSacrificeParticle(textureAsset, null, settings.MovementVector + value, settings.PositionInWorld)
				{
					AccelerationPerFrame = accelerationPerFrame,
					ScaleOffsetPerFrame = -0.016666668f
				});
			}
		}

		// Token: 0x06003F9E RID: 16286 RVA: 0x00627C78 File Offset: 0x00625E78
		private void Spawn_RainbowRodHit(ParticleOrchestraSettings settings)
		{
			float num = Main.rand.NextFloat() * 6.2831855f;
			float num2 = 6f;
			float num3 = Main.rand.NextFloat();
			for (float num4 = 0f; num4 < 1f; num4 += 1f / num2)
			{
				Vector2 vector = settings.MovementVector * Main.rand.NextFloatDirection() * 0.15f;
				Vector2 vector2 = new Vector2(Main.rand.NextFloat() * 0.4f + 0.4f);
				float f = num + Main.rand.NextFloat() * 6.2831855f;
				float rotation = 1.5707964f;
				Vector2 vector3 = 1.5f * vector2;
				float divider = 60f;
				Vector2 value = Main.rand.NextVector2Circular(8f, 8f) * vector2;
				PrettySparkleParticle prettySparkleParticle = new PrettySparkleParticle();
				prettySparkleParticle.Velocity = f.ToRotationVector2() * vector3 + vector;
				prettySparkleParticle.AccelerationPerFrame = f.ToRotationVector2() * -(vector3 / divider) - vector * 1f / 60f;
				prettySparkleParticle.ColorTint = Main.hslToRgb((num3 + Main.rand.NextFloat() * 0.33f) % 1f, 1f, 0.4f + Main.rand.NextFloat() * 0.25f, byte.MaxValue);
				prettySparkleParticle.ColorTint.A = 0;
				prettySparkleParticle.LocalPosition = settings.PositionInWorld + value;
				prettySparkleParticle.Rotation = rotation;
				prettySparkleParticle.Scale = vector2;
				this.SeedParticleSystem.Add(prettySparkleParticle);
				prettySparkleParticle = new PrettySparkleParticle();
				prettySparkleParticle.Velocity = f.ToRotationVector2() * vector3 + vector;
				prettySparkleParticle.AccelerationPerFrame = f.ToRotationVector2() * -(vector3 / divider) - vector * 1f / 60f;
				prettySparkleParticle.ColorTint = new Color(255, 255, 255, 0);
				prettySparkleParticle.LocalPosition = settings.PositionInWorld + value;
				prettySparkleParticle.Rotation = rotation;
				prettySparkleParticle.Scale = vector2 * 0.6f;
				this.SeedParticleSystem.Add(prettySparkleParticle);
			}
			for (int i = 0; i < 12; i++)
			{
				Color newColor = Main.hslToRgb((num3 + Main.rand.NextFloat() * 0.12f) % 1f, 1f, 0.4f + Main.rand.NextFloat() * 0.25f, byte.MaxValue);
				Dust dust = this.SeedDust.NewDust(settings.PositionInWorld, 0, 0, 267, 0f, 0f, 0, newColor, 1f);
				dust.velocity = Main.rand.NextVector2Circular(1f, 1f);
				dust.velocity += settings.MovementVector * Main.rand.NextFloatDirection() * 0.5f;
				dust.noGravity = true;
				dust.scale = 0.6f + Main.rand.NextFloat() * 0.9f;
				dust.fadeIn = 0.7f + Main.rand.NextFloat() * 0.8f;
				if (dust.dustIndex != 200)
				{
					Dust dust2 = this.SeedDust.CloneDust(dust);
					dust2.scale /= 2f;
					dust2.fadeIn *= 0.75f;
					dust2.color = new Color(255, 255, 255, 255);
				}
			}
		}

		// Token: 0x06003F9F RID: 16287 RVA: 0x0062805A File Offset: 0x0062625A
		private void GoBackHere()
		{
			Main.MenuUI.SetState(this._goBackTarget);
		}

		// Token: 0x06003FA0 RID: 16288 RVA: 0x0062806C File Offset: 0x0062626C
		private void OnFinishedNamingAndCreating(string name)
		{
			this.OnFinishedSettingName(name);
			this.FinishCreatingWorld();
		}

		// Token: 0x06003FA1 RID: 16289 RVA: 0x0062807C File Offset: 0x0062627C
		private void FinishCreatingWorld()
		{
			string name = Main.worldName = this._optionwWorldName.Trim();
			UIWorldCreation.WorldDifficultyId optionDifficulty = this._optionDifficulty;
			Main.ActiveWorldFileData = WorldFile.CreateMetadata(name, SocialAPI.Cloud != null && SocialAPI.Cloud.EnabledByDefault, Main.GameMode);
			this._optionDifficulty = optionDifficulty;
			if (this._optionSeed.Length == 0 || this._isSpecialSeedText)
			{
				Main.ActiveWorldFileData.SetSeedToRandomWithCurrentEvents();
			}
			else
			{
				Main.ActiveWorldFileData.SetSeed(this._optionSeed);
			}
			if (this._secretSeedTextsEntered.Count > 0)
			{
				string seed = string.Join("|", this._secretSeedTextsEntered) + "|" + Main.ActiveWorldFileData.SeedText;
				Main.ActiveWorldFileData.SetSeed(seed);
			}
			WorldGenerator.Controller controller = new WorldGenerator.Controller(null)
			{
				Paused = (DebugOptions.enableDebugCommands && Main.keyState.PressingControl())
			};
			WorldGen.CreateNewWorld(null, controller, null);
		}

		// Token: 0x06003FA2 RID: 16290 RVA: 0x00628164 File Offset: 0x00626364
		private void AssignRandomWorldName()
		{
			do
			{
				LocalizedText localizedText = Language.SelectRandom(Lang.CreateDialogFilter("RandomWorldName_Composition.", false), null);
				LocalizedText localizedText2 = Language.SelectRandom(Lang.CreateDialogFilter("RandomWorldName_Adjective.", true), null);
				LocalizedText localizedText3 = Language.SelectRandom(Lang.CreateDialogFilter("RandomWorldName_Location.", true), null);
				LocalizedText localizedText4 = Language.SelectRandom(Lang.CreateDialogFilter("RandomWorldName_Noun.", true), null);
				var obj = new
				{
					Adjective = localizedText2.Value,
					Location = localizedText3.Value,
					Noun = localizedText4.Value
				};
				this._optionwWorldName = localizedText.FormatWith(obj);
				if (Main.rand.Next(10000) == 0)
				{
					this._optionwWorldName = Language.GetTextValue("SpecialWorldName.TheConstant");
				}
			}
			while (this._optionwWorldName.Length > 27);
		}

		// Token: 0x06003FA3 RID: 16291 RVA: 0x0062820F File Offset: 0x0062640F
		public override void Draw(SpriteBatch spriteBatch)
		{
			if (this._goBackTarget != this)
			{
				this._goBackTarget = this;
			}
			base.Draw(spriteBatch);
			this.SetupGamepadPoints(spriteBatch);
			this.DrawSeedSystems(spriteBatch);
		}

		// Token: 0x06003FA4 RID: 16292 RVA: 0x00628236 File Offset: 0x00626436
		public void ResetSpecialSeedRing()
		{
			this.ringPoint = 0f;
			Array.Clear(this.oldPos, 0, this.oldPos.Length);
			Array.Clear(this.oldTangent, 0, this.oldTangent.Length);
		}

		// Token: 0x06003FA5 RID: 16293 RVA: 0x0062826C File Offset: 0x0062646C
		public void DrawSpecialSeedRingCallback(UIElement element, SpriteBatch spriteBatch)
		{
			if (this.HasEnteredSpecialSeed)
			{
				spriteBatch.End();
				spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.AnisotropicClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.UIScaleMatrix);
				if (this.oldPos[0] == Vector2.Zero)
				{
					for (int i = 0; i < 61; i++)
					{
						this.UpdateSpecialSeedRing(element);
					}
				}
				else
				{
					this.specialSeedIndex = (this.specialSeedIndex + 1) % 4;
					if (this.specialSeedIndex % 4 == 0)
					{
						this.UpdateSpecialSeedRing(element);
					}
				}
				this.DrawSpecialSeedRing();
				spriteBatch.End();
				spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.AnisotropicClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.UIScaleMatrix);
			}
		}

		// Token: 0x06003FA6 RID: 16294 RVA: 0x00628328 File Offset: 0x00626528
		public void DrawSpecialSeedRingCallbackWithoutCondition(UIElement element, SpriteBatch spriteBatch)
		{
			spriteBatch.End();
			spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.AnisotropicClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.UIScaleMatrix);
			if (this.oldPos[0] == Vector2.Zero)
			{
				for (int i = 0; i < 61; i++)
				{
					this.UpdateSpecialSeedRing(element);
				}
			}
			else
			{
				this.UpdateSpecialSeedRing(element);
			}
			this.DrawSpecialSeedRing();
			spriteBatch.End();
			spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.AnisotropicClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.UIScaleMatrix);
		}

		// Token: 0x06003FA7 RID: 16295 RVA: 0x006283C0 File Offset: 0x006265C0
		private void UpdateSpecialSeedRing(UIElement element)
		{
			CalculatedStyle dimensions = this._advancedSeedButton.GetDimensions();
			if (this._goBackTarget != this)
			{
				UIWorldCreationAdvanced uiworldCreationAdvanced = this._goBackTarget as UIWorldCreationAdvanced;
				if (uiworldCreationAdvanced != null)
				{
					uiworldCreationAdvanced.RefreshSecretSeedButton();
					dimensions = uiworldCreationAdvanced.GetSecretSeedButton().GetDimensions();
				}
			}
			if (element is GroupOptionButton<WorldGen.SecretSeed>)
			{
				dimensions = element.GetDimensions();
			}
			Rectangle rectangle = dimensions.ToRectangle();
			rectangle.Inflate(-1, -1);
			int num = rectangle.Width * 2 + rectangle.Height * 2;
			float num2 = (float)num / 60f;
			this.ringPoint += num2;
			if (this.ringPoint >= (float)num)
			{
				this.ringPoint -= (float)num;
			}
			float scaleFactor = (float)Math.Sqrt((double)(rectangle.Width / 2 * rectangle.Width / 2 + rectangle.Height / 2 * rectangle.Height / 2));
			float num3 = 6.2831855f * this.ringPoint / (float)num;
			Vector2 vector = new Vector2((float)Math.Cos((double)num3), (float)Math.Sin((double)num3));
			Vector2 vector2 = vector * scaleFactor;
			float num4 = Math.Abs(vector2.X) / ((float)rectangle.Width / 2f);
			float num5 = Math.Abs(vector2.Y) / ((float)rectangle.Height / 2f);
			if (num4 > num5)
			{
				vector2 /= num4;
				vector /= num4;
			}
			else
			{
				vector2 /= num5;
				vector /= num5;
			}
			vector2 += rectangle.Center.ToVector2();
			for (int i = this.oldPos.Length - 1; i > 0; i--)
			{
				this.oldPos[i] = this.oldPos[i - 1];
				this.oldTangent[i] = this.oldTangent[i - 1];
			}
			this.oldPos[0] = vector2;
			this.oldTangent[0] = vector;
		}

		// Token: 0x06003FA8 RID: 16296 RVA: 0x006285B8 File Offset: 0x006267B8
		private void DrawSpecialSeedRing()
		{
			MiscShaderData miscShaderData = GameShaders.Misc["RainbowRod"];
			miscShaderData.UseSaturation(this.trial);
			miscShaderData.UseOpacity((this._goBackTarget != this) ? this.opacity2 : this.opacity);
			miscShaderData.UseSpriteTransformMatrix(new Matrix?(Main.UIScaleMatrix));
			miscShaderData.Apply(null);
			float scaleFactor = 4f;
			if (this._goBackTarget != this)
			{
				scaleFactor = 5f;
			}
			int num = this.oldPos.Length;
			UIWorldCreation._vertexStrip.Reset(num * 2);
			int num2 = num;
			int num3 = 0;
			while (num3 < num && !(this.oldPos[num3] == Vector2.Zero))
			{
				Vector2 vector = this.oldPos[num3];
				float num4 = (float)num3 / (float)(num2 - 1);
				num4 *= 0.6f;
				Color vertexColor = this.StripColors(num4);
				float num5 = this.StripWidth(num4);
				Vector2 value = this.oldTangent[num3] * scaleFactor;
				Vector3 uvA = new Vector3(num4, num5 / 2f, num5);
				Vector3 uvB = new Vector3(num4, num5 / 2f, num5);
				UIWorldCreation._vertexStrip.AddVertexPair(vector + value, vector, uvA, uvB, vertexColor);
				num3++;
			}
			UIWorldCreation._vertexStrip.PrepareIndices(true);
			UIWorldCreation._vertexStrip.DrawTrail();
			Main.pixelShader.CurrentTechnique.Passes[0].Apply();
			miscShaderData.UseSpriteTransformMatrix(null);
		}

		// Token: 0x06003FA9 RID: 16297 RVA: 0x00628750 File Offset: 0x00626950
		private Color StripColors(float progressOnStrip)
		{
			Color result = Main.hslToRgb((progressOnStrip - Main.GlobalTimeWrappedHourly * this.animationSpeed) % 1f, this.saturation, 0.5f, byte.MaxValue);
			result.A = 0;
			return result;
		}

		// Token: 0x06003FAA RID: 16298 RVA: 0x00628790 File Offset: 0x00626990
		private float StripWidth(float progressOnStrip)
		{
			float lerpValue = Utils.GetLerpValue(0f, 0.2f, progressOnStrip, true);
			return 24f * lerpValue;
		}

		// Token: 0x06003FAB RID: 16299 RVA: 0x006287BC File Offset: 0x006269BC
		public void DrawSeedSystems(SpriteBatch spriteBatch)
		{
			this.SeedDust.UpdateDust();
			this.SeedDust.DrawDust();
			this.SeedParticleSystem.Update();
			this.SeedParticleSystem.Draw(spriteBatch);
		}

		// Token: 0x06003FAC RID: 16300 RVA: 0x006287EC File Offset: 0x006269EC
		private void SetupGamepadPoints(SpriteBatch spriteBatch)
		{
			UILinkPointNavigator.Shortcuts.BackButtonCommand = 7;
			int num = 3000;
			List<SnapPoint> snapPoints = this.GetSnapPoints();
			SnapPoint snapPoint = null;
			SnapPoint snapPoint2 = null;
			SnapPoint snapPoint3 = null;
			SnapPoint snapPoint4 = null;
			SnapPoint snapPoint5 = null;
			SnapPoint snapPoint6 = null;
			for (int i = 0; i < snapPoints.Count; i++)
			{
				SnapPoint snapPoint7 = snapPoints[i];
				string name = snapPoint7.Name;
				if (!(name == "Back"))
				{
					if (!(name == "Create"))
					{
						if (!(name == "Name"))
						{
							if (!(name == "Seed"))
							{
								if (!(name == "RandomizeName"))
								{
									if (name == "RandomizeSeed")
									{
										snapPoint6 = snapPoint7;
									}
								}
								else
								{
									snapPoint5 = snapPoint7;
								}
							}
							else
							{
								snapPoint4 = snapPoint7;
							}
						}
						else
						{
							snapPoint3 = snapPoint7;
						}
					}
					else
					{
						snapPoint2 = snapPoint7;
					}
				}
				else
				{
					snapPoint = snapPoint7;
				}
			}
			List<SnapPoint> snapGroup = this.GetSnapGroup(snapPoints, "size");
			List<SnapPoint> snapGroup2 = this.GetSnapGroup(snapPoints, "difficulty");
			List<SnapPoint> snapGroup3 = this.GetSnapGroup(snapPoints, "evil");
			UILinkPointNavigator.SetPosition(num, snapPoint.Position);
			UILinkPoint uilinkPoint = UILinkPointNavigator.Points[num];
			uilinkPoint.Unlink();
			UILinkPoint uilinkPoint2 = uilinkPoint;
			num++;
			UILinkPointNavigator.SetPosition(num, snapPoint2.Position);
			uilinkPoint = UILinkPointNavigator.Points[num];
			uilinkPoint.Unlink();
			UILinkPoint uilinkPoint3 = uilinkPoint;
			num++;
			UILinkPointNavigator.SetPosition(num, snapPoint5.Position);
			uilinkPoint = UILinkPointNavigator.Points[num];
			uilinkPoint.Unlink();
			UILinkPoint uilinkPoint4 = uilinkPoint;
			num++;
			UILinkPointNavigator.SetPosition(num, snapPoint3.Position);
			uilinkPoint = UILinkPointNavigator.Points[num];
			uilinkPoint.Unlink();
			UILinkPoint uilinkPoint5 = uilinkPoint;
			num++;
			UILinkPointNavigator.SetPosition(num, snapPoint6.Position);
			uilinkPoint = UILinkPointNavigator.Points[num];
			uilinkPoint.Unlink();
			UILinkPoint uilinkPoint6 = uilinkPoint;
			num++;
			UILinkPointNavigator.SetPosition(num, snapPoint4.Position);
			uilinkPoint = UILinkPointNavigator.Points[num];
			uilinkPoint.Unlink();
			UILinkPoint uilinkPoint7 = uilinkPoint;
			num++;
			UILinkPoint[] array = new UILinkPoint[snapGroup.Count];
			for (int j = 0; j < snapGroup.Count; j++)
			{
				UILinkPointNavigator.SetPosition(num, snapGroup[j].Position);
				uilinkPoint = UILinkPointNavigator.Points[num];
				uilinkPoint.Unlink();
				array[j] = uilinkPoint;
				num++;
			}
			UILinkPoint[] array2 = new UILinkPoint[snapGroup2.Count];
			for (int k = 0; k < snapGroup2.Count; k++)
			{
				UILinkPointNavigator.SetPosition(num, snapGroup2[k].Position);
				uilinkPoint = UILinkPointNavigator.Points[num];
				uilinkPoint.Unlink();
				array2[k] = uilinkPoint;
				num++;
			}
			UILinkPoint[] array3 = new UILinkPoint[snapGroup3.Count];
			for (int l = 0; l < snapGroup3.Count; l++)
			{
				UILinkPointNavigator.SetPosition(num, snapGroup3[l].Position);
				uilinkPoint = UILinkPointNavigator.Points[num];
				uilinkPoint.Unlink();
				array3[l] = uilinkPoint;
				num++;
			}
			this.LoopHorizontalLineLinks(array);
			this.LoopHorizontalLineLinks(array2);
			this.EstablishUpDownRelationship(array, array2);
			for (int m = 0; m < array.Length; m++)
			{
				array[m].Up = uilinkPoint7.ID;
			}
			if (true)
			{
				this.LoopHorizontalLineLinks(array3);
				this.EstablishUpDownRelationship(array2, array3);
				for (int n = 0; n < array3.Length; n++)
				{
					array3[n].Down = uilinkPoint2.ID;
				}
				array3[array3.Length - 1].Down = uilinkPoint3.ID;
				uilinkPoint3.Up = array3[array3.Length - 1].ID;
				uilinkPoint2.Up = array3[0].ID;
			}
			else
			{
				for (int num2 = 0; num2 < array2.Length; num2++)
				{
					array2[num2].Down = uilinkPoint2.ID;
				}
				array2[array2.Length - 1].Down = uilinkPoint3.ID;
				uilinkPoint3.Up = array2[array2.Length - 1].ID;
				uilinkPoint2.Up = array2[0].ID;
			}
			uilinkPoint3.Left = uilinkPoint2.ID;
			uilinkPoint2.Right = uilinkPoint3.ID;
			uilinkPoint5.Down = uilinkPoint7.ID;
			uilinkPoint5.Left = uilinkPoint4.ID;
			uilinkPoint4.Right = uilinkPoint5.ID;
			uilinkPoint7.Up = uilinkPoint5.ID;
			uilinkPoint7.Down = array[0].ID;
			uilinkPoint7.Left = uilinkPoint6.ID;
			uilinkPoint6.Right = uilinkPoint7.ID;
			uilinkPoint6.Up = uilinkPoint4.ID;
			uilinkPoint6.Down = array[0].ID;
			uilinkPoint4.Down = uilinkPoint6.ID;
		}

		// Token: 0x06003FAD RID: 16301 RVA: 0x00628C88 File Offset: 0x00626E88
		private void EstablishUpDownRelationship(UILinkPoint[] topSide, UILinkPoint[] bottomSide)
		{
			int num = Math.Max(topSide.Length, bottomSide.Length);
			for (int i = 0; i < num; i++)
			{
				int num2 = Math.Min(i, topSide.Length - 1);
				int num3 = Math.Min(i, bottomSide.Length - 1);
				topSide[num2].Down = bottomSide[num3].ID;
				bottomSide[num3].Up = topSide[num2].ID;
			}
		}

		// Token: 0x06003FAE RID: 16302 RVA: 0x00628CE8 File Offset: 0x00626EE8
		private void LoopHorizontalLineLinks(UILinkPoint[] pointsLine)
		{
			for (int i = 1; i < pointsLine.Length - 1; i++)
			{
				pointsLine[i - 1].Right = pointsLine[i].ID;
				pointsLine[i].Left = pointsLine[i - 1].ID;
				pointsLine[i].Right = pointsLine[i + 1].ID;
				pointsLine[i + 1].Left = pointsLine[i].ID;
			}
		}

		// Token: 0x06003FAF RID: 16303 RVA: 0x00628D50 File Offset: 0x00626F50
		private List<SnapPoint> GetSnapGroup(List<SnapPoint> ptsOnPage, string groupName)
		{
			List<SnapPoint> list = (from a in ptsOnPage
			where a.Name == groupName
			select a).ToList<SnapPoint>();
			list.Sort(new Comparison<SnapPoint>(this.SortPoints));
			return list;
		}

		// Token: 0x06003FB0 RID: 16304 RVA: 0x00628D94 File Offset: 0x00626F94
		private int SortPoints(SnapPoint a, SnapPoint b)
		{
			return a.Id.CompareTo(b.Id);
		}

		// Token: 0x06003FB1 RID: 16305 RVA: 0x00628DB5 File Offset: 0x00626FB5
		public void AddSeedFromSeedmenu(string seed)
		{
			this._secretSeedTextsEntered.Add(seed);
		}

		// Token: 0x06003FB2 RID: 16306 RVA: 0x00628DC3 File Offset: 0x00626FC3
		public void RemoveSeedFromSeedMenu(string seed)
		{
			this._secretSeedTextsEntered.Remove(seed);
		}

		// Token: 0x06003FB3 RID: 16307 RVA: 0x00627505 File Offset: 0x00625705
		public void HandleBackButtonUsage()
		{
			UIWorldCreation.GoBack();
		}

		// Token: 0x04006B52 RID: 27474
		private string _optionwWorldName;

		// Token: 0x04006B53 RID: 27475
		private string _optionSeed;

		// Token: 0x04006B54 RID: 27476
		private bool _isSpecialSeedText;

		// Token: 0x04006B55 RID: 27477
		private List<string> _secretSeedTextsEntered = new List<string>();

		// Token: 0x04006B56 RID: 27478
		private List<string> _disabledSecretSeedTextsEntered = new List<string>();

		// Token: 0x04006B57 RID: 27479
		private ParticleRenderer SeedParticleSystem = new ParticleRenderer();

		// Token: 0x04006B58 RID: 27480
		private UIDust SeedDust = new UIDust();

		// Token: 0x04006B59 RID: 27481
		private GroupOptionButton<bool> _advancedSeedButton;

		// Token: 0x04006B5A RID: 27482
		private UICharacterNameButton _namePlate;

		// Token: 0x04006B5B RID: 27483
		private UICharacterNameButton _seedPlate;

		// Token: 0x04006B5C RID: 27484
		private UIWorldCreationPreview _previewPlate;

		// Token: 0x04006B5D RID: 27485
		private GroupOptionButton<UIWorldCreation.WorldSizeId>[] _sizeButtons;

		// Token: 0x04006B5E RID: 27486
		private GroupOptionButton<UIWorldCreation.WorldDifficultyId>[] _difficultyButtons;

		// Token: 0x04006B5F RID: 27487
		private GroupOptionButton<UIWorldCreation.WorldEvilId>[] _evilButtons;

		// Token: 0x04006B60 RID: 27488
		private UIText _descriptionText;

		// Token: 0x04006B61 RID: 27489
		public const int MAX_NAME_LENGTH = 27;

		// Token: 0x04006B62 RID: 27490
		private UIState _goBackTarget;

		// Token: 0x04006B63 RID: 27491
		public UIWorldCreation.SubmitSeedEvent SubmitSeed;

		// Token: 0x04006B64 RID: 27492
		private float ringPoint;

		// Token: 0x04006B65 RID: 27493
		private const int numSteps = 61;

		// Token: 0x04006B66 RID: 27494
		private Vector2[] oldPos = new Vector2[61];

		// Token: 0x04006B67 RID: 27495
		private Vector2[] oldTangent = new Vector2[61];

		// Token: 0x04006B68 RID: 27496
		private int specialSeedIndex;

		// Token: 0x04006B69 RID: 27497
		private static VertexStrip _vertexStrip = new VertexStrip();

		// Token: 0x04006B6A RID: 27498
		private float opacity = 0.6f;

		// Token: 0x04006B6B RID: 27499
		private float opacity2 = 0.5f;

		// Token: 0x04006B6C RID: 27500
		private float trial;

		// Token: 0x04006B6D RID: 27501
		private float animationSpeed = 0.5f;

		// Token: 0x04006B6E RID: 27502
		private float saturation = 0.5f;

		// Token: 0x02000805 RID: 2053
		private enum WorldSizeId
		{
			// Token: 0x04006B70 RID: 27504
			Small,
			// Token: 0x04006B71 RID: 27505
			Medium,
			// Token: 0x04006B72 RID: 27506
			Large
		}

		// Token: 0x02000806 RID: 2054
		private enum WorldDifficultyId
		{
			// Token: 0x04006B74 RID: 27508
			Normal,
			// Token: 0x04006B75 RID: 27509
			Expert,
			// Token: 0x04006B76 RID: 27510
			Master,
			// Token: 0x04006B77 RID: 27511
			Creative
		}

		// Token: 0x02000807 RID: 2055
		private enum WorldEvilId
		{
			// Token: 0x04006B79 RID: 27513
			Random,
			// Token: 0x04006B7A RID: 27514
			Corruption,
			// Token: 0x04006B7B RID: 27515
			Crimson
		}

		// Token: 0x02000808 RID: 2056
		// (Invoke) Token: 0x06003FB6 RID: 16310
		public delegate void SubmitSeedEvent();
	}
}
