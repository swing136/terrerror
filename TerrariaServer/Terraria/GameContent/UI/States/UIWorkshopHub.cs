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
	// Token: 0x02000603 RID: 1539
	public class UIWorkshopHub : UIState, IHaveBackButtonCommand
	{
		// Token: 0x1400004D RID: 77
		// (add) Token: 0x060035E2 RID: 13794 RVA: 0x005EE4A4 File Offset: 0x005EC6A4
		// (remove) Token: 0x060035E3 RID: 13795 RVA: 0x005EE4D8 File Offset: 0x005EC6D8
		public static event Action OnWorkshopHubMenuOpened;

		// Token: 0x060035E4 RID: 13796 RVA: 0x005EE50B File Offset: 0x005EC70B
		public UIWorkshopHub(UIState stateToGoBackTo)
		{
			this._previousUIState = stateToGoBackTo;
		}

		// Token: 0x060035E5 RID: 13797 RVA: 0x005EE51A File Offset: 0x005EC71A
		public void EnterHub()
		{
			UIWorkshopHub.OnWorkshopHubMenuOpened();
		}

		// Token: 0x060035E6 RID: 13798 RVA: 0x005EE528 File Offset: 0x005EC728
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

		// Token: 0x060035E7 RID: 13799 RVA: 0x005EE99C File Offset: 0x005ECB9C
		private UIElement MakeButton_OpenUseResourcePacksMenu()
		{
			UIElement uielement = this.MakeFancyButton("Images/UI/Workshop/HubResourcepacks", "Workshop.HubResourcePacks");
			uielement.OnLeftClick += this.Click_OpenResourcePacksMenu;
			this._buttonUseResourcePacks = uielement;
			return uielement;
		}

		// Token: 0x060035E8 RID: 13800 RVA: 0x005EE9D4 File Offset: 0x005ECBD4
		private void Click_OpenResourcePacksMenu(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.OpenResourcePacksMenu(this);
		}

		// Token: 0x060035E9 RID: 13801 RVA: 0x005EE9F4 File Offset: 0x005ECBF4
		private UIElement MakeButton_OpenWorkshopWorldsImportMenu()
		{
			UIElement uielement = this.MakeFancyButton("Images/UI/Workshop/HubWorlds", "Workshop.HubWorlds");
			uielement.OnLeftClick += this.Click_OpenWorldImportMenu;
			this._buttonImportWorlds = uielement;
			return uielement;
		}

		// Token: 0x060035EA RID: 13802 RVA: 0x005EEA2C File Offset: 0x005ECC2C
		private void Click_OpenWorldImportMenu(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.MenuUI.SetState(new UIWorkshopWorldImport(this));
		}

		// Token: 0x060035EB RID: 13803 RVA: 0x005EEA54 File Offset: 0x005ECC54
		private UIElement MakeButton_OpenPublishResourcePacksMenu()
		{
			UIElement uielement = this.MakeFancyButton("Images/UI/Workshop/HubPublishResourcepacks", "Workshop.HubPublishResourcePacks");
			uielement.OnLeftClick += this.Click_OpenResourcePackPublishMenu;
			this._buttonPublishResourcePacks = uielement;
			return uielement;
		}

		// Token: 0x060035EC RID: 13804 RVA: 0x005EEA8C File Offset: 0x005ECC8C
		private void Click_OpenResourcePackPublishMenu(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.MenuUI.SetState(new UIWorkshopSelectResourcePackToPublish(this));
		}

		// Token: 0x060035ED RID: 13805 RVA: 0x005EEAB4 File Offset: 0x005ECCB4
		private UIElement MakeButton_OpenPublishWorldsMenu()
		{
			UIElement uielement = this.MakeFancyButton("Images/UI/Workshop/HubPublishWorlds", "Workshop.HubPublishWorlds");
			uielement.OnLeftClick += this.Click_OpenWorldPublishMenu;
			this._buttonPublishWorlds = uielement;
			return uielement;
		}

		// Token: 0x060035EE RID: 13806 RVA: 0x005EEAEC File Offset: 0x005ECCEC
		private void Click_OpenWorldPublishMenu(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.MenuUI.SetState(new UIWorkshopSelectWorldToPublish(this));
		}

		// Token: 0x060035EF RID: 13807 RVA: 0x005EEB14 File Offset: 0x005ECD14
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

		// Token: 0x060035F0 RID: 13808 RVA: 0x005EEB84 File Offset: 0x005ECD84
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

		// Token: 0x060035F1 RID: 13809 RVA: 0x005EEBF2 File Offset: 0x005ECDF2
		public void ClearOptionDescription(UIMouseEvent evt, UIElement listeningElement)
		{
			this._descriptionText.SetText(Language.GetText("Workshop.HubDescriptionDefault"));
		}

		// Token: 0x060035F2 RID: 13810 RVA: 0x005EEC0C File Offset: 0x005ECE0C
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

		// Token: 0x060035F3 RID: 13811 RVA: 0x005EED58 File Offset: 0x005ECF58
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

		// Token: 0x060035F4 RID: 13812 RVA: 0x005EEF46 File Offset: 0x005ED146
		private void GoBackClick(UIMouseEvent evt, UIElement listeningElement)
		{
			this.HandleBackButtonUsage();
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x060035F5 RID: 13813 RVA: 0x005EEF63 File Offset: 0x005ED163
		private void GoLogsClick(UIMouseEvent evt, UIElement listeningElement)
		{
			Main.IssueReporterIndicator.Hide();
			Main.OpenReportsMenu();
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x060035F6 RID: 13814 RVA: 0x005EEF8C File Offset: 0x005ED18C
		private void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BackgroundColor = new Color(73, 94, 171);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x060035F7 RID: 13815 RVA: 0x005DE715 File Offset: 0x005DC915
		private void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BackgroundColor = new Color(63, 82, 151) * 0.8f;
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x060035F8 RID: 13816 RVA: 0x005EEFE1 File Offset: 0x005ED1E1
		private void SetColorsToHovered(UIMouseEvent evt, UIElement listeningElement)
		{
			UIPanel uipanel = (UIPanel)evt.Target;
			uipanel.BackgroundColor = new Color(73, 94, 171);
			uipanel.BorderColor = new Color(89, 116, 213);
		}

		// Token: 0x060035F9 RID: 13817 RVA: 0x005EF018 File Offset: 0x005ED218
		private void SetColorsToNotHovered(UIMouseEvent evt, UIElement listeningElement)
		{
			UIPanel uipanel = (UIPanel)evt.Target;
			uipanel.BackgroundColor = new Color(63, 82, 151) * 0.7f;
			uipanel.BorderColor = new Color(89, 116, 213) * 0.7f;
		}

		// Token: 0x060035FA RID: 13818 RVA: 0x005EF06B File Offset: 0x005ED26B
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

		// Token: 0x060035FB RID: 13819 RVA: 0x005EF0AB File Offset: 0x005ED2AB
		public override void Draw(SpriteBatch spriteBatch)
		{
			base.Draw(spriteBatch);
			this.SetupGamepadPoints(spriteBatch);
		}

		// Token: 0x060035FC RID: 13820 RVA: 0x005EF0BC File Offset: 0x005ED2BC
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

		// Token: 0x060035FD RID: 13821 RVA: 0x005EF1D6 File Offset: 0x005ED3D6
		// Note: this type is marked as 'beforefieldinit'.
		static UIWorkshopHub()
		{
			UIWorkshopHub.OnWorkshopHubMenuOpened = delegate()
			{
			};
		}

		// Token: 0x040065F5 RID: 26101
		private UIState _previousUIState;

		// Token: 0x040065F6 RID: 26102
		private UIText _descriptionText;

		// Token: 0x040065F7 RID: 26103
		private UIElement _buttonUseResourcePacks;

		// Token: 0x040065F8 RID: 26104
		private UIElement _buttonPublishResourcePacks;

		// Token: 0x040065F9 RID: 26105
		private UIElement _buttonImportWorlds;

		// Token: 0x040065FA RID: 26106
		private UIElement _buttonPublishWorlds;

		// Token: 0x040065FB RID: 26107
		private UIElement _buttonBack;

		// Token: 0x040065FC RID: 26108
		private UIElement _buttonLogs;

		// Token: 0x040065FD RID: 26109
		private UIGamepadHelper _helper;
	}
}
