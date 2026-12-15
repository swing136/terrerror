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
	// Token: 0x020005EF RID: 1519
	public class UIMultiplayerConnectOptions : UIState, IHaveBackButtonCommand
	{
		// Token: 0x0600351E RID: 13598 RVA: 0x005E557C File Offset: 0x005E377C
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

		// Token: 0x0600351F RID: 13599 RVA: 0x005E5C60 File Offset: 0x005E3E60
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

		// Token: 0x06003520 RID: 13600 RVA: 0x005E5CCC File Offset: 0x005E3ECC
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

		// Token: 0x06003521 RID: 13601 RVA: 0x005E5D38 File Offset: 0x005E3F38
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

		// Token: 0x06003522 RID: 13602 RVA: 0x005E5DA4 File Offset: 0x005E3FA4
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

		// Token: 0x06003523 RID: 13603 RVA: 0x005E6030 File Offset: 0x005E4230
		private string MaskString(string src, bool forceShow)
		{
			if (Main.HidePassword && !forceShow)
			{
				return new string('*', src.Length);
			}
			return src;
		}

		// Token: 0x06003524 RID: 13604 RVA: 0x005E604B File Offset: 0x005E424B
		public override void OnActivate()
		{
			if (PlayerInput.UsingGamepadUI)
			{
				UILinkPointNavigator.ChangePoint(3000);
			}
			base.OnActivate();
		}

		// Token: 0x06003525 RID: 13605 RVA: 0x005E6064 File Offset: 0x005E4264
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

		// Token: 0x06003526 RID: 13606 RVA: 0x005E6200 File Offset: 0x005E4400
		public override void PreUpdate()
		{
			base.PreUpdate();
		}

		// Token: 0x06003527 RID: 13607 RVA: 0x005E6208 File Offset: 0x005E4408
		private void Click_GoBack(UIMouseEvent evt, UIElement listeningElement)
		{
			this.GoBack();
		}

		// Token: 0x06003528 RID: 13608 RVA: 0x005E6210 File Offset: 0x005E4410
		private void GoBack()
		{
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			this.SetEditEntry(null);
			Main.OpenMPLobbyUI();
		}

		// Token: 0x06003529 RID: 13609 RVA: 0x005E6234 File Offset: 0x005E4434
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

		// Token: 0x0600352A RID: 13610 RVA: 0x005E63A8 File Offset: 0x005E45A8
		private void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BackgroundColor = new Color(73, 94, 171);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x0600352B RID: 13611 RVA: 0x005E51E1 File Offset: 0x005E33E1
		private void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BackgroundColor = new Color(63, 82, 151) * 0.7f;
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x0600352C RID: 13612 RVA: 0x005E6400 File Offset: 0x005E4600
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

		// Token: 0x0600352D RID: 13613 RVA: 0x005E6208 File Offset: 0x005E4408
		public void HandleBackButtonUsage()
		{
			this.GoBack();
		}

		// Token: 0x0600352E RID: 13614 RVA: 0x005E64BC File Offset: 0x005E46BC
		private void Click_IP(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.clrInput();
			UIVirtualKeyboard uivirtualKeyboard = new UIVirtualKeyboard(Lang.menu[89].Value, Main.getIP, new UIVirtualKeyboard.KeyboardSubmitEvent(this.OnFinishedIP), new Action(this.OnCanceledInput), 0, true, 200);
			uivirtualKeyboard.HideContents = Main.HidePassword;
			Main.MenuUI.SetState(uivirtualKeyboard);
		}

		// Token: 0x0600352F RID: 13615 RVA: 0x005E6530 File Offset: 0x005E4730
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

		// Token: 0x06003530 RID: 13616 RVA: 0x005E658D File Offset: 0x005E478D
		private void OnCanceledInput()
		{
			this.forceServerinput = false;
			Main.MenuUI.SetState(this);
		}

		// Token: 0x06003531 RID: 13617 RVA: 0x005E65A4 File Offset: 0x005E47A4
		private void ForceServerInput()
		{
			this.forceServerinput = true;
			Main.clrInput();
			UIVirtualKeyboard uivirtualKeyboard = new UIVirtualKeyboard(Lang.menu[89].Value, Main.getIP, new UIVirtualKeyboard.KeyboardSubmitEvent(this.OnFinishedIP), new Action(this.OnCanceledInput), 0, true, 200);
			uivirtualKeyboard.HideContents = Main.HidePassword;
			Main.MenuUI.SetState(uivirtualKeyboard);
		}

		// Token: 0x06003532 RID: 13618 RVA: 0x005E660C File Offset: 0x005E480C
		private void Click_Port(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.clrInput();
			UIVirtualKeyboard uivirtualKeyboard = new UIVirtualKeyboard(Lang.menu[90].Value, Main.getPort, new UIVirtualKeyboard.KeyboardSubmitEvent(this.OnFinishedPort), new Action(this.OnCanceledInput), 0, true, 20);
			uivirtualKeyboard.HideContents = Main.HidePassword;
			Main.MenuUI.SetState(uivirtualKeyboard);
		}

		// Token: 0x06003533 RID: 13619 RVA: 0x005E667D File Offset: 0x005E487D
		private void OnFinishedPort(string port)
		{
			if (Main.IsGoodPortAddress(port))
			{
				Main.getPort = port;
			}
			this._portPlate.SetContents(this.MaskString(Main.getPort, this.showPort));
			Main.MenuUI.SetState(this);
		}

		// Token: 0x06003534 RID: 13620 RVA: 0x005E66B4 File Offset: 0x005E48B4
		private void Click_Password(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.clrInput();
			UIVirtualKeyboard uivirtualKeyboard = new UIVirtualKeyboard(Lang.menu[7].Value, Netplay.ServerPassword, new UIVirtualKeyboard.KeyboardSubmitEvent(this.OnFinishedPassword), new Action(this.OnCanceledInput), 0, true, 20);
			uivirtualKeyboard.HideContents = Main.HidePassword;
			Main.MenuUI.SetState(uivirtualKeyboard);
		}

		// Token: 0x06003535 RID: 13621 RVA: 0x005E6724 File Offset: 0x005E4924
		private void OnFinishedPassword(string password)
		{
			Netplay.ServerPassword = password;
			this._passwordPlate.SetContents(this.MaskString(Netplay.ServerPassword, this.showPassword));
			Main.MenuUI.SetState(this);
		}

		// Token: 0x06003536 RID: 13622 RVA: 0x005E6753 File Offset: 0x005E4953
		public override void Draw(SpriteBatch spriteBatch)
		{
			base.Draw(spriteBatch);
			this.SetupGamepadPoints(spriteBatch);
		}

		// Token: 0x06003537 RID: 13623 RVA: 0x005E6764 File Offset: 0x005E4964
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

		// Token: 0x04006517 RID: 25879
		private UIMultiplayerLobby.ServerInformation EditEntry;

		// Token: 0x04006518 RID: 25880
		private UITextPanel<LocalizedText> _connectButton;

		// Token: 0x04006519 RID: 25881
		private UITextPanel<LocalizedText> _backButton;

		// Token: 0x0400651A RID: 25882
		private UICharacterNameButton _ipPlate;

		// Token: 0x0400651B RID: 25883
		private UICharacterNameButton _portPlate;

		// Token: 0x0400651C RID: 25884
		private UICharacterNameButton _passwordPlate;

		// Token: 0x0400651D RID: 25885
		private UIColoredImageButton _ipvisButton;

		// Token: 0x0400651E RID: 25886
		private UIColoredImageButton _portvisButton;

		// Token: 0x0400651F RID: 25887
		private UIColoredImageButton _passwordvisButton;

		// Token: 0x04006520 RID: 25888
		private UITextPanel<LocalizedText> _title;

		// Token: 0x04006521 RID: 25889
		private UIPanel _container;

		// Token: 0x04006522 RID: 25890
		private UIElement _outerContainer;

		// Token: 0x04006523 RID: 25891
		public static bool RememberConnection;

		// Token: 0x04006524 RID: 25892
		private bool showIP;

		// Token: 0x04006525 RID: 25893
		private bool showPort;

		// Token: 0x04006526 RID: 25894
		private bool showPassword;

		// Token: 0x04006527 RID: 25895
		private string backupIP;

		// Token: 0x04006528 RID: 25896
		private string backupPort;

		// Token: 0x04006529 RID: 25897
		private string backupPassword;

		// Token: 0x0400652A RID: 25898
		private bool displayWithPassHidden = true;

		// Token: 0x0400652B RID: 25899
		private bool forceServerinput;

		// Token: 0x0400652C RID: 25900
		private const int AddressButtonIndex = 3000;

		// Token: 0x0400652D RID: 25901
		private const int PortButtonIndex = 3001;

		// Token: 0x0400652E RID: 25902
		private const int PasswordButtonIndex = 3002;

		// Token: 0x0400652F RID: 25903
		private const int BackButtonIndex = 3003;

		// Token: 0x04006530 RID: 25904
		private const int AddButtonIndex = 3004;
	}
}
