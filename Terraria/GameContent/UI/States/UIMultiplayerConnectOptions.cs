using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Gamepad;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x020007BD RID: 1981
	public class UIMultiplayerConnectOptions : UIState, IHaveBackButtonCommand
	{
		// Token: 0x06003C9E RID: 15518 RVA: 0x0060DAD4 File Offset: 0x0060BCD4
		public override void OnInitialize()
		{
			UIElement uielement = new UIElement();
			uielement.Width = StyleDimension.FromPixels(500f);
			uielement.Top.Set(220f, 0f);
			uielement.Height.Set(278f, 0f);
			uielement.HAlign = 0.5f;
			this._outerContainer = uielement;
			UIPanel uipanel = new UIPanel();
			uipanel.Width.Set(0f, 1f);
			uipanel.Height.Set(-110f, 1f);
			uipanel.BackgroundColor = new Color(33, 43, 79) * 0.8f;
			uipanel.SetPadding(8f);
			this._container = uipanel;
			uielement.Append(uipanel);
			UITextPanel<LocalizedText> uitextPanel = new UITextPanel<LocalizedText>(Language.GetText("Crossplay.AddServerTitle"), 0.8f, true);
			uitextPanel.HAlign = 0.5f;
			uitextPanel.Top.Set(-40f, 0f);
			uitextPanel.SetPadding(15f);
			uitextPanel.BackgroundColor = new Color(73, 94, 171);
			this._title = uitextPanel;
			uielement.Append(uitextPanel);
			float num = 16f;
			this._ipPlate = new UICharacterNameButton(Language.GetText("UI.ConnectionServerIP"), Language.GetText("UI.ConnectionEnterServerIP"), null);
			this._ipPlate.Width = StyleDimension.FromPixelsAndPercent(-42f, 1f);
			this._ipPlate.Left = StyleDimension.FromPixelsAndPercent(-21f, 0f);
			this._ipPlate.HAlign = 0.5f;
			this._ipPlate.Top = StyleDimension.FromPixels(num);
			this._ipPlate.OnLeftMouseDown += this.Click_IP;
			this._ipPlate.TextValue.TextOriginX = 1f;
			this._ipPlate.TextValue.Width = StyleDimension.FromPixelsAndPercent(-this._ipPlate.TextValue.Left.Pixels - 12f, 1f);
			this._ipPlate.SetContents(this.MaskString(Main.getIP, false));
			this._ipPlate.SetSnapPoint("IP", 0, null, null);
			this._ipvisButton = new UIColoredImageButton(Main.Assets.Request<Texture2D>("Images/Inventory_Tick_On", 1), true)
			{
				HAlign = 1f
			};
			this._ipvisButton.Width = StyleDimension.FromPixels(40f);
			this._ipvisButton.Height = StyleDimension.FromPixels(40f);
			this._ipvisButton.RescaleToSize = true;
			this._ipvisButton.Left = StyleDimension.FromPixelsAndPercent(0f, 0f);
			this._ipvisButton.Top = StyleDimension.FromPixels(num);
			this._ipvisButton.OnLeftMouseDown += this._ipvisButton_OnLeftMouseDown;
			num += this._ipPlate.Height.Pixels + 8f;
			this._portPlate = new UICharacterNameButton(Language.GetText("UI.ConnectionServerPort"), Language.GetText("UI.ConnectionEnterServerPort"), null);
			this._portPlate.Width = StyleDimension.FromPixelsAndPercent(-42f, 1f);
			this._portPlate.Left = StyleDimension.FromPixelsAndPercent(-21f, 0f);
			this._portPlate.HAlign = 0.5f;
			this._portPlate.Top = StyleDimension.FromPixels(num);
			this._portPlate.OnLeftMouseDown += this.Click_Port;
			this._portPlate.TextValue.TextOriginX = 1f;
			this._portPlate.TextValue.Width = StyleDimension.FromPixelsAndPercent(-this._portPlate.TextValue.Left.Pixels - 12f, 1f);
			this._portPlate.SetContents(this.MaskString(Main.getPort, false));
			this._portPlate.SetSnapPoint("Port", 0, null, null);
			this._portvisButton = new UIColoredImageButton(Main.Assets.Request<Texture2D>("Images/Inventory_Tick_On", 1), true)
			{
				HAlign = 1f
			};
			this._portvisButton.Width = StyleDimension.FromPixels(40f);
			this._portvisButton.Height = StyleDimension.FromPixels(40f);
			this._portvisButton.RescaleToSize = true;
			this._portvisButton.Left = StyleDimension.FromPixelsAndPercent(0f, 0f);
			this._portvisButton.Top = StyleDimension.FromPixels(num);
			this._portvisButton.OnLeftMouseDown += this._portvisButton_OnLeftMouseDown;
			num += this._portPlate.Height.Pixels + 8f;
			this._passwordPlate = new UICharacterNameButton(Language.GetText("UI.ConnectionPassword"), Language.GetText("UI.ConnectionPasswordEmpty"), null);
			this._passwordPlate.Width = StyleDimension.FromPixelsAndPercent(-42f, 1f);
			this._passwordPlate.Left = StyleDimension.FromPixelsAndPercent(-21f, 0f);
			this._passwordPlate.HAlign = 0.5f;
			this._passwordPlate.Top = StyleDimension.FromPixels(num);
			this._passwordPlate.OnLeftMouseDown += this.Click_Password;
			this._passwordPlate.SetContents(this.MaskString(Netplay.ServerPassword, false));
			this._passwordPlate.TextValue.TextOriginX = 1f;
			this._passwordPlate.TextValue.Width = StyleDimension.FromPixelsAndPercent(-this._passwordPlate.TextValue.Left.Pixels - 12f, 1f);
			this._passwordPlate.SetSnapPoint("Password", 0, null, null);
			this._passwordvisButton = new UIColoredImageButton(Main.Assets.Request<Texture2D>("Images/Inventory_Tick_On", 1), true)
			{
				HAlign = 1f
			};
			this._passwordvisButton.Width = StyleDimension.FromPixels(40f);
			this._passwordvisButton.Height = StyleDimension.FromPixels(40f);
			this._passwordvisButton.RescaleToSize = true;
			this._passwordvisButton.Left = StyleDimension.FromPixelsAndPercent(0f, 0f);
			this._passwordvisButton.Top = StyleDimension.FromPixels(num);
			this._passwordvisButton.OnLeftMouseDown += this._passwordvisButton_OnLeftMouseDown;
			num += this._passwordPlate.Height.Pixels + 8f;
			uipanel.Append(this._ipPlate);
			uipanel.Append(this._ipvisButton);
			uipanel.Append(this._portPlate);
			uipanel.Append(this._portvisButton);
			uipanel.Append(this._passwordPlate);
			uipanel.Append(this._passwordvisButton);
			this.MakeBackAndJoinbuttons(uielement);
			base.Append(uielement);
		}

		// Token: 0x06003C9F RID: 15519 RVA: 0x0060E1B8 File Offset: 0x0060C3B8
		private void _ipvisButton_OnLeftMouseDown(UIMouseEvent evt, UIElement listeningElement)
		{
			this.showIP = !this.showIP;
			if (!this.showIP)
			{
				this._ipvisButton.SetColor(Color.White * 0.5f);
			}
			else
			{
				this._ipvisButton.SetColor(Color.White);
			}
			this._ipPlate.SetContents(this.MaskString(Main.getIP, this.showIP));
		}

		// Token: 0x06003CA0 RID: 15520 RVA: 0x0060E224 File Offset: 0x0060C424
		private void _portvisButton_OnLeftMouseDown(UIMouseEvent evt, UIElement listeningElement)
		{
			this.showPort = !this.showPort;
			if (!this.showPort)
			{
				this._portvisButton.SetColor(Color.White * 0.5f);
			}
			else
			{
				this._portvisButton.SetColor(Color.White);
			}
			this._portPlate.SetContents(this.MaskString(Main.getPort, this.showPort));
		}

		// Token: 0x06003CA1 RID: 15521 RVA: 0x0060E290 File Offset: 0x0060C490
		private void _passwordvisButton_OnLeftMouseDown(UIMouseEvent evt, UIElement listeningElement)
		{
			this.showPassword = !this.showPassword;
			if (!this.showPassword)
			{
				this._passwordvisButton.SetColor(Color.White * 0.5f);
			}
			else
			{
				this._passwordvisButton.SetColor(Color.White);
			}
			this._passwordPlate.SetContents(this.MaskString(Netplay.ServerPassword, this.showPassword));
		}

		// Token: 0x06003CA2 RID: 15522 RVA: 0x0060E2FC File Offset: 0x0060C4FC
		public void Refresh()
		{
			this.showIP = false;
			this.showPort = false;
			this.showPassword = false;
			if (this.displayWithPassHidden != Main.HidePassword)
			{
				if (Main.HidePassword)
				{
					this._ipPlate.Width = StyleDimension.FromPixelsAndPercent(-42f, 1f);
					this._ipPlate.Left = StyleDimension.FromPixelsAndPercent(-21f, 0f);
					this._portPlate.Width = StyleDimension.FromPixelsAndPercent(-42f, 1f);
					this._portPlate.Left = StyleDimension.FromPixelsAndPercent(-21f, 0f);
					this._passwordPlate.Width = StyleDimension.FromPixelsAndPercent(-42f, 1f);
					this._passwordPlate.Left = StyleDimension.FromPixelsAndPercent(-21f, 0f);
					this._container.Append(this._ipvisButton);
					this._container.Append(this._portvisButton);
					this._container.Append(this._passwordvisButton);
				}
				else
				{
					this._ipPlate.Width = StyleDimension.FromPixelsAndPercent(0f, 1f);
					this._ipPlate.Left = StyleDimension.FromPixelsAndPercent(0f, 0f);
					this._portPlate.Width = StyleDimension.FromPixelsAndPercent(0f, 1f);
					this._portPlate.Left = StyleDimension.FromPixelsAndPercent(0f, 0f);
					this._passwordPlate.Width = StyleDimension.FromPixelsAndPercent(0f, 1f);
					this._passwordPlate.Left = StyleDimension.FromPixelsAndPercent(0f, 0f);
					this._container.RemoveChild(this._ipvisButton);
					this._container.RemoveChild(this._portvisButton);
					this._container.RemoveChild(this._passwordvisButton);
				}
				this.displayWithPassHidden = Main.HidePassword;
			}
			this._ipvisButton.SetColor(Color.White * 0.5f);
			this._portvisButton.SetColor(Color.White * 0.5f);
			this._passwordvisButton.SetColor(Color.White * 0.5f);
			this._ipPlate.SetContents(this.MaskString(Main.getIP, this.showIP));
			this._portPlate.SetContents(this.MaskString(Main.getPort, this.showPort));
			this._passwordPlate.SetContents(this.MaskString(Netplay.ServerPassword, this.showPassword));
		}

		// Token: 0x06003CA3 RID: 15523 RVA: 0x0060E588 File Offset: 0x0060C788
		private string MaskString(string src, bool forceShow)
		{
			if (Main.HidePassword && !forceShow)
			{
				return new string('*', src.Length);
			}
			return src;
		}

		// Token: 0x06003CA4 RID: 15524 RVA: 0x0060E5A3 File Offset: 0x0060C7A3
		public override void OnActivate()
		{
			if (PlayerInput.UsingGamepadUI)
			{
				UILinkPointNavigator.ChangePoint(3000);
			}
			base.OnActivate();
		}

		// Token: 0x06003CA5 RID: 15525 RVA: 0x0060E5BC File Offset: 0x0060C7BC
		public void SetEditEntry(UIMultiplayerLobby.ServerInformation editEntry)
		{
			if (this.EditEntry != editEntry)
			{
				if (editEntry != null)
				{
					if (this.EditEntry == null)
					{
						this.backupIP = Main.getIP;
						this.backupPort = Main.getPort;
						this.backupPassword = Netplay.ServerPassword;
					}
					Main.getIP = editEntry.ServerIPText;
					Main.getPort = editEntry.ServerPort.ToString();
					Netplay.ServerPassword = editEntry.SavedPassword;
				}
				else
				{
					Main.getIP = this.backupIP;
					Main.getPort = this.backupPort;
					Netplay.ServerPassword = this.backupPassword;
				}
				this._ipPlate.SetContents(this.MaskString(Main.getIP, false));
				this._portPlate.SetContents(this.MaskString(Main.getPort, false));
				this._passwordPlate.SetContents(this.MaskString(Netplay.ServerPassword, false));
				if (editEntry == null && this.EditEntry != null)
				{
					this._title.SetText(Language.GetText("Crossplay.AddServerTitle"));
					this._connectButton.SetText(Language.GetText("Crossplay.AddServerButton"));
					this._backButton.SetText(Language.GetText("UI.Back"));
					this._container.Recalculate();
					this._outerContainer.Recalculate();
				}
				else if (editEntry != null && this.EditEntry == null)
				{
					this._title.SetText(Language.GetText("UI.EditRemoteTitle"));
					this._connectButton.SetText(Language.GetText("UI.Apply"));
					this._backButton.SetText(Language.GetText("Crossplay.DiscardButton"));
					this._container.Recalculate();
					this._outerContainer.Recalculate();
				}
				this.EditEntry = editEntry;
			}
		}

		// Token: 0x06003CA6 RID: 15526 RVA: 0x0060E758 File Offset: 0x0060C958
		public override void PreUpdate()
		{
			base.PreUpdate();
		}

		// Token: 0x06003CA7 RID: 15527 RVA: 0x0060E760 File Offset: 0x0060C960
		private void Click_GoBack(UIMouseEvent evt, UIElement listeningElement)
		{
			this.GoBack();
		}

		// Token: 0x06003CA8 RID: 15528 RVA: 0x0060E768 File Offset: 0x0060C968
		private void GoBack()
		{
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			this.SetEditEntry(null);
			Main.OpenMPLobbyUI();
		}

		// Token: 0x06003CA9 RID: 15529 RVA: 0x0060E78C File Offset: 0x0060C98C
		private void MakeBackAndJoinbuttons(UIElement outerContainer)
		{
			this._backButton = new UITextPanel<LocalizedText>(Language.GetText("UI.Back"), 0.7f, true);
			this._backButton.Width.Set(-10f, 0.5f);
			this._backButton.Height.Set(50f, 0f);
			this._backButton.VAlign = 1f;
			this._backButton.HAlign = 0f;
			this._backButton.Top.Set(-45f, 0f);
			this._backButton.OnMouseOver += this.FadedMouseOver;
			this._backButton.OnMouseOut += this.FadedMouseOut;
			this._backButton.OnLeftClick += this.Click_GoBack;
			outerContainer.Append(this._backButton);
			this._connectButton = new UITextPanel<LocalizedText>(Language.GetText("Crossplay.AddServerButton"), 0.7f, true);
			this._connectButton.CopyStyle(this._backButton);
			this._connectButton.HAlign = 1f;
			this._connectButton.OnMouseOver += this.FadedMouseOver;
			this._connectButton.OnMouseOut += this.FadedMouseOut;
			this._connectButton.OnLeftClick += this.ConnectClick;
			outerContainer.Append(this._connectButton);
		}

		// Token: 0x06003CAA RID: 15530 RVA: 0x0060E900 File Offset: 0x0060CB00
		private void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BackgroundColor = new Color(73, 94, 171);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x06003CAB RID: 15531 RVA: 0x0060D739 File Offset: 0x0060B939
		private void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BackgroundColor = new Color(63, 82, 151) * 0.7f;
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x06003CAC RID: 15532 RVA: 0x0060E958 File Offset: 0x0060CB58
		private void ConnectClick(UIMouseEvent evt, UIElement listeningElement)
		{
			if (!this.forceServerinput)
			{
				SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			}
			if (string.IsNullOrEmpty(Main.getIP))
			{
				this.ForceServerInput();
				return;
			}
			if (this.EditEntry != null)
			{
				this.EditEntry.UpdateSavedInfo(Main.getIP, int.Parse(Main.getPort), Netplay.ServerPassword);
				this.GoBack();
				return;
			}
			Netplay.ServerIPText = Main.getIP;
			Netplay.ListenPort = (int)ushort.Parse(Main.getPort);
			Main.autoPass = !string.IsNullOrEmpty(Netplay.ServerPassword);
			Main.LocalModeServer = !UIMultiplayerConnectOptions.RememberConnection;
			Main.ServerHasRemoteIP = false;
			Main.ServerHasPassword = false;
			Netplay.AddNewServerEntry();
			this.GoBack();
		}

		// Token: 0x06003CAD RID: 15533 RVA: 0x0060E760 File Offset: 0x0060C960
		public void HandleBackButtonUsage()
		{
			this.GoBack();
		}

		// Token: 0x06003CAE RID: 15534 RVA: 0x0060EA14 File Offset: 0x0060CC14
		private void Click_IP(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.clrInput();
			UIVirtualKeyboard uivirtualKeyboard = new UIVirtualKeyboard(Lang.menu[89].Value, Main.getIP, new UIVirtualKeyboard.KeyboardSubmitEvent(this.OnFinishedIP), new Action(this.OnCanceledInput), 0, true, 200);
			uivirtualKeyboard.HideContents = Main.HidePassword;
			Main.MenuUI.SetState(uivirtualKeyboard);
		}

		// Token: 0x06003CAF RID: 15535 RVA: 0x0060EA88 File Offset: 0x0060CC88
		private void OnFinishedIP(string ip)
		{
			Main.getIP = ip;
			this._ipPlate.SetContents(this.MaskString(Main.getIP, this.showIP));
			Main.MenuUI.SetState(this);
			if (this.forceServerinput)
			{
				if (!string.IsNullOrEmpty(Main.getIP))
				{
					this.ConnectClick(null, null);
				}
				this.forceServerinput = false;
			}
		}

		// Token: 0x06003CB0 RID: 15536 RVA: 0x0060EAE5 File Offset: 0x0060CCE5
		private void OnCanceledInput()
		{
			this.forceServerinput = false;
			Main.MenuUI.SetState(this);
		}

		// Token: 0x06003CB1 RID: 15537 RVA: 0x0060EAFC File Offset: 0x0060CCFC
		private void ForceServerInput()
		{
			this.forceServerinput = true;
			Main.clrInput();
			UIVirtualKeyboard uivirtualKeyboard = new UIVirtualKeyboard(Lang.menu[89].Value, Main.getIP, new UIVirtualKeyboard.KeyboardSubmitEvent(this.OnFinishedIP), new Action(this.OnCanceledInput), 0, true, 200);
			uivirtualKeyboard.HideContents = Main.HidePassword;
			Main.MenuUI.SetState(uivirtualKeyboard);
		}

		// Token: 0x06003CB2 RID: 15538 RVA: 0x0060EB64 File Offset: 0x0060CD64
		private void Click_Port(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.clrInput();
			UIVirtualKeyboard uivirtualKeyboard = new UIVirtualKeyboard(Lang.menu[90].Value, Main.getPort, new UIVirtualKeyboard.KeyboardSubmitEvent(this.OnFinishedPort), new Action(this.OnCanceledInput), 0, true, 20);
			uivirtualKeyboard.HideContents = Main.HidePassword;
			Main.MenuUI.SetState(uivirtualKeyboard);
		}

		// Token: 0x06003CB3 RID: 15539 RVA: 0x0060EBD5 File Offset: 0x0060CDD5
		private void OnFinishedPort(string port)
		{
			if (Main.IsGoodPortAddress(port))
			{
				Main.getPort = port;
			}
			this._portPlate.SetContents(this.MaskString(Main.getPort, this.showPort));
			Main.MenuUI.SetState(this);
		}

		// Token: 0x06003CB4 RID: 15540 RVA: 0x0060EC0C File Offset: 0x0060CE0C
		private void Click_Password(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.clrInput();
			UIVirtualKeyboard uivirtualKeyboard = new UIVirtualKeyboard(Lang.menu[7].Value, Netplay.ServerPassword, new UIVirtualKeyboard.KeyboardSubmitEvent(this.OnFinishedPassword), new Action(this.OnCanceledInput), 0, true, 20);
			uivirtualKeyboard.HideContents = Main.HidePassword;
			Main.MenuUI.SetState(uivirtualKeyboard);
		}

		// Token: 0x06003CB5 RID: 15541 RVA: 0x0060EC7C File Offset: 0x0060CE7C
		private void OnFinishedPassword(string password)
		{
			Netplay.ServerPassword = password;
			this._passwordPlate.SetContents(this.MaskString(Netplay.ServerPassword, this.showPassword));
			Main.MenuUI.SetState(this);
		}

		// Token: 0x06003CB6 RID: 15542 RVA: 0x0060ECAB File Offset: 0x0060CEAB
		public override void Draw(SpriteBatch spriteBatch)
		{
			base.Draw(spriteBatch);
			this.SetupGamepadPoints(spriteBatch);
		}

		// Token: 0x06003CB7 RID: 15543 RVA: 0x0060ECBC File Offset: 0x0060CEBC
		private void SetupGamepadPoints(SpriteBatch spriteBatch)
		{
			UILinkPointNavigator.Shortcuts.BackButtonCommand = 7;
			if (UILinkPointNavigator.CurrentPoint < 3000 || UILinkPointNavigator.CurrentPoint > 3004)
			{
				UILinkPointNavigator.ChangePoint(3000);
			}
			UILinkPointNavigator.SetPosition(3003, this._backButton.GetDimensions().ToRectangle().Center.ToVector2());
			UILinkPointNavigator.SetPosition(3004, this._connectButton.GetDimensions().ToRectangle().Center.ToVector2());
			UILinkPointNavigator.SetPosition(3000, this._ipPlate.GetDimensions().ToRectangle().Center.ToVector2());
			UILinkPointNavigator.SetPosition(3001, this._portPlate.GetDimensions().ToRectangle().Center.ToVector2());
			UILinkPointNavigator.SetPosition(3002, this._passwordPlate.GetDimensions().ToRectangle().Center.ToVector2());
			UILinkPointNavigator.Points[3003].SetLinks(-3, 3004, 3002, -2);
			UILinkPointNavigator.Points[3004].SetLinks(3003, -4, 3002, -2);
			UILinkPointNavigator.Points[3002].SetLinks(-3, -4, 3001, 3004);
			UILinkPointNavigator.Points[3001].SetLinks(-3, -4, 3000, 3002);
			UILinkPointNavigator.Points[3000].SetLinks(-3, -4, -1, 3001);
		}

		// Token: 0x04006946 RID: 26950
		private UIMultiplayerLobby.ServerInformation EditEntry;

		// Token: 0x04006947 RID: 26951
		private UITextPanel<LocalizedText> _connectButton;

		// Token: 0x04006948 RID: 26952
		private UITextPanel<LocalizedText> _backButton;

		// Token: 0x04006949 RID: 26953
		private UICharacterNameButton _ipPlate;

		// Token: 0x0400694A RID: 26954
		private UICharacterNameButton _portPlate;

		// Token: 0x0400694B RID: 26955
		private UICharacterNameButton _passwordPlate;

		// Token: 0x0400694C RID: 26956
		private UIColoredImageButton _ipvisButton;

		// Token: 0x0400694D RID: 26957
		private UIColoredImageButton _portvisButton;

		// Token: 0x0400694E RID: 26958
		private UIColoredImageButton _passwordvisButton;

		// Token: 0x0400694F RID: 26959
		private UITextPanel<LocalizedText> _title;

		// Token: 0x04006950 RID: 26960
		private UIPanel _container;

		// Token: 0x04006951 RID: 26961
		private UIElement _outerContainer;

		// Token: 0x04006952 RID: 26962
		public static bool RememberConnection;

		// Token: 0x04006953 RID: 26963
		private bool showIP;

		// Token: 0x04006954 RID: 26964
		private bool showPort;

		// Token: 0x04006955 RID: 26965
		private bool showPassword;

		// Token: 0x04006956 RID: 26966
		private string backupIP;

		// Token: 0x04006957 RID: 26967
		private string backupPort;

		// Token: 0x04006958 RID: 26968
		private string backupPassword;

		// Token: 0x04006959 RID: 26969
		private bool displayWithPassHidden = true;

		// Token: 0x0400695A RID: 26970
		private bool forceServerinput;

		// Token: 0x0400695B RID: 26971
		private const int AddressButtonIndex = 3000;

		// Token: 0x0400695C RID: 26972
		private const int PortButtonIndex = 3001;

		// Token: 0x0400695D RID: 26973
		private const int PasswordButtonIndex = 3002;

		// Token: 0x0400695E RID: 26974
		private const int BackButtonIndex = 3003;

		// Token: 0x0400695F RID: 26975
		private const int AddButtonIndex = 3004;
	}
}
