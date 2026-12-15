using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Gamepad;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x020007ED RID: 2029
	public class UIWorkshopHub : UIState, IHaveBackButtonCommand
	{
		// Token: 0x1400004F RID: 79
		// (add) Token: 0x06003E8B RID: 16011 RVA: 0x0061EE24 File Offset: 0x0061D024
		// (remove) Token: 0x06003E8C RID: 16012 RVA: 0x0061EE58 File Offset: 0x0061D058
		public static event Action OnWorkshopHubMenuOpened;

		// Token: 0x06003E8D RID: 16013 RVA: 0x0061EE8B File Offset: 0x0061D08B
		public UIWorkshopHub(UIState stateToGoBackTo)
		{
			this._previousUIState = stateToGoBackTo;
		}

		// Token: 0x06003E8E RID: 16014 RVA: 0x0061EE9A File Offset: 0x0061D09A
		public void EnterHub()
		{
			UIWorkshopHub.OnWorkshopHubMenuOpened();
		}

		// Token: 0x06003E8F RID: 16015 RVA: 0x0061EEA8 File Offset: 0x0061D0A8
		public override void OnInitialize()
		{
			base.OnInitialize();
			bool flag = GameCulture.FromCultureName(GameCulture.CultureName.German).IsActive || GameCulture.FromCultureName(GameCulture.CultureName.Italian).IsActive || GameCulture.FromCultureName(GameCulture.CultureName.French).IsActive || GameCulture.FromCultureName(GameCulture.CultureName.Spanish).IsActive || GameCulture.FromCultureName(GameCulture.CultureName.Russian).IsActive || GameCulture.FromCultureName(GameCulture.CultureName.Polish).IsActive;
			int num = 20;
			int num2 = 250;
			int num3 = 50 + num * 2;
			int num4 = flag ? 625 : 600;
			int num5 = num4 - num2 - num3;
			UIElement uielement = new UIElement();
			uielement.Width.Set(600f, 0f);
			uielement.Top.Set((float)num2, 0f);
			uielement.Height.Set((float)(num4 - num2), 0f);
			uielement.HAlign = 0.5f;
			int num6 = 154;
			UIPanel uipanel = new UIPanel();
			uipanel.Width.Set(0f, 1f);
			uipanel.Height.Set((float)num5, 0f);
			uipanel.BackgroundColor = new Color(33, 43, 79) * 0.8f;
			UIElement uielement2 = new UIElement();
			uielement2.Width.Set(0f, 1f);
			uielement2.Height.Set((float)num6, 0f);
			uielement2.SetPadding(0f);
			UITextPanel<LocalizedText> uitextPanel = new UITextPanel<LocalizedText>(Language.GetText("UI.WorkshopHub"), 0.8f, true);
			uitextPanel.HAlign = 0.5f;
			uitextPanel.Top.Set(-46f, 0f);
			uitextPanel.SetPadding(15f);
			uitextPanel.BackgroundColor = new Color(73, 94, 171);
			UITextPanel<LocalizedText> uitextPanel2 = new UITextPanel<LocalizedText>(Language.GetText("UI.Back"), 0.7f, true);
			uitextPanel2.Width.Set(-10f, 0.5f);
			uitextPanel2.Height.Set(50f, 0f);
			uitextPanel2.VAlign = 1f;
			uitextPanel2.HAlign = 0f;
			uitextPanel2.Top.Set((float)(-(float)num), 0f);
			uitextPanel2.OnMouseOver += this.FadedMouseOver;
			uitextPanel2.OnMouseOut += this.FadedMouseOut;
			uitextPanel2.OnLeftClick += this.GoBackClick;
			uitextPanel2.SetSnapPoint("Back", 0, null, null);
			uielement.Append(uitextPanel2);
			this._buttonBack = uitextPanel2;
			UITextPanel<LocalizedText> uitextPanel3 = new UITextPanel<LocalizedText>(Language.GetText("Workshop.ReportLogsButton"), 0.7f, true);
			uitextPanel3.Width.Set(-10f, 0.5f);
			uitextPanel3.Height.Set(50f, 0f);
			uitextPanel3.VAlign = 1f;
			uitextPanel3.HAlign = 1f;
			uitextPanel3.Top.Set((float)(-(float)num), 0f);
			uitextPanel3.OnMouseOver += this.FadedMouseOver;
			uitextPanel3.OnMouseOut += this.FadedMouseOut;
			uitextPanel3.OnLeftClick += this.GoLogsClick;
			uitextPanel3.SetSnapPoint("Logs", 0, null, null);
			uielement.Append(uitextPanel3);
			this._buttonLogs = uitextPanel3;
			UIElement uielement3 = this.MakeButton_OpenWorkshopWorldsImportMenu();
			uielement3.HAlign = 0f;
			uielement3.VAlign = 0f;
			uielement2.Append(uielement3);
			uielement3 = this.MakeButton_OpenUseResourcePacksMenu();
			uielement3.HAlign = 1f;
			uielement3.VAlign = 0f;
			uielement2.Append(uielement3);
			uielement3 = this.MakeButton_OpenPublishWorldsMenu();
			uielement3.HAlign = 0f;
			uielement3.VAlign = 1f;
			uielement2.Append(uielement3);
			uielement3 = this.MakeButton_OpenPublishResourcePacksMenu();
			uielement3.HAlign = 1f;
			uielement3.VAlign = 1f;
			uielement2.Append(uielement3);
			UIWorkshopHub.AddHorizontalSeparator(uipanel, (float)(num6 + 6 + 6));
			this.AddDescriptionPanel(uipanel, (float)(num6 + 8 + 6 + 6), (float)(num5 - num6 - 12 - 12 - 8), "desc");
			uipanel.Append(uielement2);
			uielement.Append(uipanel);
			uielement.Append(uitextPanel);
			base.Append(uielement);
		}

		// Token: 0x06003E90 RID: 16016 RVA: 0x0061F31C File Offset: 0x0061D51C
		private UIElement MakeButton_OpenUseResourcePacksMenu()
		{
			UIElement uielement = this.MakeFancyButton("Images/UI/Workshop/HubResourcepacks", "Workshop.HubResourcePacks");
			uielement.OnLeftClick += this.Click_OpenResourcePacksMenu;
			this._buttonUseResourcePacks = uielement;
			return uielement;
		}

		// Token: 0x06003E91 RID: 16017 RVA: 0x0061F354 File Offset: 0x0061D554
		private void Click_OpenResourcePacksMenu(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.OpenResourcePacksMenu(this);
		}

		// Token: 0x06003E92 RID: 16018 RVA: 0x0061F374 File Offset: 0x0061D574
		private UIElement MakeButton_OpenWorkshopWorldsImportMenu()
		{
			UIElement uielement = this.MakeFancyButton("Images/UI/Workshop/HubWorlds", "Workshop.HubWorlds");
			uielement.OnLeftClick += this.Click_OpenWorldImportMenu;
			this._buttonImportWorlds = uielement;
			return uielement;
		}

		// Token: 0x06003E93 RID: 16019 RVA: 0x0061F3AC File Offset: 0x0061D5AC
		private void Click_OpenWorldImportMenu(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.MenuUI.SetState(new UIWorkshopWorldImport(this));
		}

		// Token: 0x06003E94 RID: 16020 RVA: 0x0061F3D4 File Offset: 0x0061D5D4
		private UIElement MakeButton_OpenPublishResourcePacksMenu()
		{
			UIElement uielement = this.MakeFancyButton("Images/UI/Workshop/HubPublishResourcepacks", "Workshop.HubPublishResourcePacks");
			uielement.OnLeftClick += this.Click_OpenResourcePackPublishMenu;
			this._buttonPublishResourcePacks = uielement;
			return uielement;
		}

		// Token: 0x06003E95 RID: 16021 RVA: 0x0061F40C File Offset: 0x0061D60C
		private void Click_OpenResourcePackPublishMenu(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.MenuUI.SetState(new UIWorkshopSelectResourcePackToPublish(this));
		}

		// Token: 0x06003E96 RID: 16022 RVA: 0x0061F434 File Offset: 0x0061D634
		private UIElement MakeButton_OpenPublishWorldsMenu()
		{
			UIElement uielement = this.MakeFancyButton("Images/UI/Workshop/HubPublishWorlds", "Workshop.HubPublishWorlds");
			uielement.OnLeftClick += this.Click_OpenWorldPublishMenu;
			this._buttonPublishWorlds = uielement;
			return uielement;
		}

		// Token: 0x06003E97 RID: 16023 RVA: 0x0061F46C File Offset: 0x0061D66C
		private void Click_OpenWorldPublishMenu(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.MenuUI.SetState(new UIWorkshopSelectWorldToPublish(this));
		}

		// Token: 0x06003E98 RID: 16024 RVA: 0x0061F494 File Offset: 0x0061D694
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

		// Token: 0x06003E99 RID: 16025 RVA: 0x0061F504 File Offset: 0x0061D704
		public void ShowOptionDescription(UIMouseEvent evt, UIElement listeningElement)
		{
			LocalizedText localizedText = null;
			if (listeningElement == this._buttonUseResourcePacks)
			{
				localizedText = Language.GetText("Workshop.HubDescriptionUseResourcePacks");
			}
			if (listeningElement == this._buttonPublishResourcePacks)
			{
				localizedText = Language.GetText("Workshop.HubDescriptionPublishResourcePacks");
			}
			if (listeningElement == this._buttonImportWorlds)
			{
				localizedText = Language.GetText("Workshop.HubDescriptionImportWorlds");
			}
			if (listeningElement == this._buttonPublishWorlds)
			{
				localizedText = Language.GetText("Workshop.HubDescriptionPublishWorlds");
			}
			if (localizedText != null)
			{
				this._descriptionText.SetText(localizedText);
			}
		}

		// Token: 0x06003E9A RID: 16026 RVA: 0x0061F572 File Offset: 0x0061D772
		public void ClearOptionDescription(UIMouseEvent evt, UIElement listeningElement)
		{
			this._descriptionText.SetText(Language.GetText("Workshop.HubDescriptionDefault"));
		}

		// Token: 0x06003E9B RID: 16027 RVA: 0x0061F58C File Offset: 0x0061D78C
		private void AddDescriptionPanel(UIElement container, float accumulatedHeight, float height, string tagGroup)
		{
			float num = 0f;
			UISlicedImage uislicedImage = new UISlicedImage(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelHighlight", 1))
			{
				HAlign = 0.5f,
				VAlign = 1f,
				Width = StyleDimension.FromPixelsAndPercent(-num * 2f, 1f),
				Left = StyleDimension.FromPixels(-num),
				Height = StyleDimension.FromPixelsAndPercent(height, 0f),
				Top = StyleDimension.FromPixels(2f)
			};
			uislicedImage.SetSliceDepths(10);
			uislicedImage.Color = Color.LightGray * 0.7f;
			container.Append(uislicedImage);
			UIText uitext = new UIText(Language.GetText("Workshop.HubDescriptionDefault"), 1f, false)
			{
				HAlign = 0f,
				VAlign = 0f,
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Top = StyleDimension.FromPixelsAndPercent(5f, 0f)
			};
			uitext.PaddingLeft = 20f;
			uitext.PaddingRight = 20f;
			uitext.PaddingTop = 6f;
			uitext.IsWrapped = true;
			uislicedImage.Append(uitext);
			this._descriptionText = uitext;
		}

		// Token: 0x06003E9C RID: 16028 RVA: 0x0061F6D8 File Offset: 0x0061D8D8
		private UIElement MakeFancyButton(string iconImagePath, string textKey)
		{
			UIPanel uipanel = new UIPanel();
			int num = -3;
			int num2 = -3;
			uipanel.Width = StyleDimension.FromPixelsAndPercent((float)num, 0.5f);
			uipanel.Height = StyleDimension.FromPixelsAndPercent((float)num2, 0.5f);
			uipanel.OnMouseOver += this.SetColorsToHovered;
			uipanel.OnMouseOut += this.SetColorsToNotHovered;
			uipanel.BackgroundColor = new Color(63, 82, 151) * 0.7f;
			uipanel.BorderColor = new Color(89, 116, 213) * 0.7f;
			uipanel.SetPadding(6f);
			UIImage uiimage = new UIImage(Main.Assets.Request<Texture2D>(iconImagePath, 1))
			{
				IgnoresMouseInteraction = true,
				VAlign = 0.5f
			};
			uiimage.Left.Set(2f, 0f);
			uipanel.Append(uiimage);
			uipanel.OnMouseOver += this.ShowOptionDescription;
			uipanel.OnMouseOut += this.ClearOptionDescription;
			UIText uitext = new UIText(Language.GetText(textKey), 0.45f, true)
			{
				HAlign = 0f,
				VAlign = 0.5f,
				Width = StyleDimension.FromPixelsAndPercent(-80f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Top = StyleDimension.FromPixelsAndPercent(5f, 0f),
				Left = StyleDimension.FromPixels(80f),
				IgnoresMouseInteraction = true,
				TextOriginX = 0f,
				TextOriginY = 0f
			};
			uitext.PaddingLeft = 0f;
			uitext.PaddingRight = 20f;
			uitext.PaddingTop = 10f;
			uitext.IsWrapped = true;
			uipanel.Append(uitext);
			uipanel.SetSnapPoint("Button", 0, null, null);
			return uipanel;
		}

		// Token: 0x06003E9D RID: 16029 RVA: 0x0061F8C6 File Offset: 0x0061DAC6
		private void GoBackClick(UIMouseEvent evt, UIElement listeningElement)
		{
			this.HandleBackButtonUsage();
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x06003E9E RID: 16030 RVA: 0x0061F8E3 File Offset: 0x0061DAE3
		private void GoLogsClick(UIMouseEvent evt, UIElement listeningElement)
		{
			Main.IssueReporterIndicator.Hide();
			Main.OpenReportsMenu();
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x06003E9F RID: 16031 RVA: 0x0061F90C File Offset: 0x0061DB0C
		private void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BackgroundColor = new Color(73, 94, 171);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x06003EA0 RID: 16032 RVA: 0x0061C7B1 File Offset: 0x0061A9B1
		private void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BackgroundColor = new Color(63, 82, 151) * 0.8f;
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x06003EA1 RID: 16033 RVA: 0x0061F961 File Offset: 0x0061DB61
		private void SetColorsToHovered(UIMouseEvent evt, UIElement listeningElement)
		{
			UIPanel uipanel = (UIPanel)evt.Target;
			uipanel.BackgroundColor = new Color(73, 94, 171);
			uipanel.BorderColor = new Color(89, 116, 213);
		}

		// Token: 0x06003EA2 RID: 16034 RVA: 0x0061F998 File Offset: 0x0061DB98
		private void SetColorsToNotHovered(UIMouseEvent evt, UIElement listeningElement)
		{
			UIPanel uipanel = (UIPanel)evt.Target;
			uipanel.BackgroundColor = new Color(63, 82, 151) * 0.7f;
			uipanel.BorderColor = new Color(89, 116, 213) * 0.7f;
		}

		// Token: 0x06003EA3 RID: 16035 RVA: 0x0061F9EB File Offset: 0x0061DBEB
		public void HandleBackButtonUsage()
		{
			if (this._previousUIState == null)
			{
				Main.menuMode = 0;
				return;
			}
			Main.menuMode = 888;
			Main.MenuUI.SetState(this._previousUIState);
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x06003EA4 RID: 16036 RVA: 0x0061FA2B File Offset: 0x0061DC2B
		public override void Draw(SpriteBatch spriteBatch)
		{
			base.Draw(spriteBatch);
			this.SetupGamepadPoints(spriteBatch);
		}

		// Token: 0x06003EA5 RID: 16037 RVA: 0x0061FA3C File Offset: 0x0061DC3C
		private void SetupGamepadPoints(SpriteBatch spriteBatch)
		{
			UILinkPointNavigator.Shortcuts.BackButtonCommand = 7;
			int num = 3000;
			int idRangeEndExclusive = num;
			UILinkPoint linkPoint = this._helper.GetLinkPoint(idRangeEndExclusive++, this._buttonUseResourcePacks);
			UILinkPoint linkPoint2 = this._helper.GetLinkPoint(idRangeEndExclusive++, this._buttonPublishResourcePacks);
			UILinkPoint linkPoint3 = this._helper.GetLinkPoint(idRangeEndExclusive++, this._buttonImportWorlds);
			UILinkPoint linkPoint4 = this._helper.GetLinkPoint(idRangeEndExclusive++, this._buttonPublishWorlds);
			UILinkPoint linkPoint5 = this._helper.GetLinkPoint(idRangeEndExclusive++, this._buttonBack);
			UILinkPoint linkPoint6 = this._helper.GetLinkPoint(idRangeEndExclusive++, this._buttonLogs);
			this._helper.PairLeftRight(linkPoint3, linkPoint);
			this._helper.PairLeftRight(linkPoint4, linkPoint2);
			this._helper.PairLeftRight(linkPoint5, linkPoint6);
			this._helper.PairUpDown(linkPoint3, linkPoint4);
			this._helper.PairUpDown(linkPoint, linkPoint2);
			this._helper.PairUpDown(linkPoint4, linkPoint5);
			this._helper.PairUpDown(linkPoint2, linkPoint6);
			this._helper.MoveToVisuallyClosestPoint(num, idRangeEndExclusive);
		}

		// Token: 0x06003EA6 RID: 16038 RVA: 0x0061FB56 File Offset: 0x0061DD56
		// Note: this type is marked as 'beforefieldinit'.
		static UIWorkshopHub()
		{
			UIWorkshopHub.OnWorkshopHubMenuOpened = delegate()
			{
			};
		}

		// Token: 0x04006AD4 RID: 27348
		private UIState _previousUIState;

		// Token: 0x04006AD5 RID: 27349
		private UIText _descriptionText;

		// Token: 0x04006AD6 RID: 27350
		private UIElement _buttonUseResourcePacks;

		// Token: 0x04006AD7 RID: 27351
		private UIElement _buttonPublishResourcePacks;

		// Token: 0x04006AD8 RID: 27352
		private UIElement _buttonImportWorlds;

		// Token: 0x04006AD9 RID: 27353
		private UIElement _buttonPublishWorlds;

		// Token: 0x04006ADA RID: 27354
		private UIElement _buttonBack;

		// Token: 0x04006ADB RID: 27355
		private UIElement _buttonLogs;

		// Token: 0x04006ADC RID: 27356
		private UIGamepadHelper _helper;
	}
}
