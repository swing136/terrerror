using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Net;
using Terraria.Social;
using Terraria.UI;
using Terraria.UI.Gamepad;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x020005F0 RID: 1520
	public class UIMultiplayerHostOptions : UIState, IHaveBackButtonCommand
	{
		// Token: 0x0600353A RID: 13626 RVA: 0x005E6920 File Offset: 0x005E4B20
		private void UpdatePanelOptionsPositioning()
		{
			if (this.panelOptions.Count != this.refreshPanelOptions.Count)
			{
				this.panelOptions.Clear();
				this.panelOptions.AddRange(this.refreshPanelOptions);
				this._container.RemoveAllChildren();
				this._container.Append(this._worldBacking);
				this._container.Append(this._worldIcon);
				this._container.Append(this._worldDivider);
				this._container.Append(this._worldName);
				this._container.Append(this._worldModeBacking);
				this._container.Append(this._worldSizeBacking);
				float num = 12f + this._worldBacking.Height.Pixels + 4f;
				for (int i = 0; i < this.panelOptions.Count; i++)
				{
					this.panelOptions[i].Top = StyleDimension.FromPixels(num);
					this._container.Append(this.panelOptions[i]);
					num += 44f;
				}
				this._container.Recalculate();
				this._outerContainer.Height.Pixels = 122f + num;
				this._outerContainer.Recalculate();
			}
		}

		// Token: 0x0600353B RID: 13627 RVA: 0x005E6A6C File Offset: 0x005E4C6C
		private void RefreshOptions()
		{
			this.refreshPanelOptions.Clear();
			if (SocialAPI.Network != null)
			{
				bool flag = (Main.MenuServerMode & ServerMode.Lobby) > ServerMode.None;
				this._steamNeworkingButton.SetContents(this.GetEnabledString(flag));
				this.refreshPanelOptions.Add(this._steamNeworkingButton);
				if (flag)
				{
					bool flag2 = (Main.MenuServerMode & ServerMode.FriendsCanJoin) == ServerMode.None;
					this._inviteOnlyButton.SetContents(Language.GetTextValue(flag2 ? "UI.HostOptionsAllowedUsers_InviteOnly" : "UI.HostOptionsAllowedUsers_Friends"));
					this.refreshPanelOptions.Add(this._inviteOnlyButton);
					this._friendOfFirendsButton.TitleValue.SetText(Language.GetTextValue(flag2 ? "UI.HostOptionsFriendsCanInvite" : "UI.HostOptionsFriendsOfFriends"));
					bool enabled = (Main.MenuServerMode & ServerMode.FriendsOfFriends) > ServerMode.None;
					this._friendOfFirendsButton.SetContents(this.GetEnabledString(enabled));
					this.refreshPanelOptions.Add(this._friendOfFirendsButton);
				}
				this.refreshPanelOptions.Add(this._passwordButton);
				this.RefreshTextWidths();
			}
			else
			{
				this.refreshPanelOptions.Add(this._passwordButton);
			}
			this.UpdatePanelOptionsPositioning();
		}

		// Token: 0x0600353C RID: 13628 RVA: 0x005E6B80 File Offset: 0x005E4D80
		private void RefreshTextWidths()
		{
			this._steamNeworkingButton.TitleValue.Recalculate();
			this._steamNeworkingButton.TextValue.Width = StyleDimension.FromPixelsAndPercent(-this._steamNeworkingButton.TextValue.Left.Pixels - 12f, 1f);
			this._steamNeworkingButton.TextValue.Recalculate();
			this._inviteOnlyButton.TitleValue.Recalculate();
			this._inviteOnlyButton.TextValue.Width = StyleDimension.FromPixelsAndPercent(-this._inviteOnlyButton.TextValue.Left.Pixels - 12f, 1f);
			this._inviteOnlyButton.TextValue.Recalculate();
			this._friendOfFirendsButton.TitleValue.Recalculate();
			this._friendOfFirendsButton.TextValue.Width = StyleDimension.FromPixelsAndPercent(-this._friendOfFirendsButton.TextValue.Left.Pixels - 12f, 1f);
			this._friendOfFirendsButton.TextValue.Recalculate();
			this._passwordButton.TitleValue.Recalculate();
			this._passwordButton.TextValue.Width = StyleDimension.FromPixelsAndPercent(-this._passwordButton.TextValue.Left.Pixels - 12f, 1f);
			this._passwordButton.TextValue.Recalculate();
		}

		// Token: 0x0600353D RID: 13629 RVA: 0x005E6CE5 File Offset: 0x005E4EE5
		private string GetEnabledString(bool enabled)
		{
			return Language.GetTextValue(enabled ? "GameUI.Enabled" : "GameUI.Disabled");
		}

		// Token: 0x0600353E RID: 13630 RVA: 0x005E6CFC File Offset: 0x005E4EFC
		protected List<Asset<Texture2D>> GetIcons()
		{
			List<Asset<Texture2D>> list = new List<Asset<Texture2D>>();
			if (Main.ActiveWorldFileData.DrunkWorld)
			{
				list.Add(UIMultiplayerHostOptions.GetSeedIcon("CorruptionCrimson", true, false));
			}
			if (Main.ActiveWorldFileData.ForTheWorthy)
			{
				list.Add(UIMultiplayerHostOptions.GetSeedIcon("FTW", true, true));
			}
			if (Main.ActiveWorldFileData.NotTheBees)
			{
				list.Add(UIMultiplayerHostOptions.GetSeedIcon("NotTheBees", true, true));
			}
			if (Main.ActiveWorldFileData.Anniversary)
			{
				list.Add(UIMultiplayerHostOptions.GetSeedIcon("Anniversary", true, true));
			}
			if (Main.ActiveWorldFileData.DontStarve)
			{
				list.Add(UIMultiplayerHostOptions.GetSeedIcon("DontStarve", true, true));
			}
			if (Main.ActiveWorldFileData.RemixWorld)
			{
				list.Add(UIMultiplayerHostOptions.GetSeedIcon("Remix", true, true));
			}
			if (Main.ActiveWorldFileData.NoTrapsWorld)
			{
				list.Add(UIMultiplayerHostOptions.GetSeedIcon("Traps", true, true));
			}
			if (Main.ActiveWorldFileData.SkyblockWorld)
			{
				list.Add(UIMultiplayerHostOptions.GetSeedIcon("Skyblock", false, false));
			}
			if (list.Count > 0)
			{
				return list;
			}
			list.Add(UIMultiplayerHostOptions.GetSeedIcon("", true, true));
			return list;
		}

		// Token: 0x0600353F RID: 13631 RVA: 0x005E6E20 File Offset: 0x005E5020
		private static Asset<Texture2D> GetSeedIcon(string seed, bool hardmodeVariants = true, bool evilVariants = true)
		{
			string text = "Images/UI/Icon";
			if (hardmodeVariants)
			{
				text += (Main.ActiveWorldFileData.IsHardMode ? "Hallow" : "");
			}
			if (evilVariants)
			{
				text += (Main.ActiveWorldFileData.HasCorruption ? "Corruption" : "Crimson");
			}
			text += seed;
			return Main.Assets.Request<Texture2D>(text, 1);
		}

		// Token: 0x06003540 RID: 13632 RVA: 0x005E6E8C File Offset: 0x005E508C
		private void UpdateGlitchAnimation(UIElement affectedElement)
		{
			int glitchFrame = this._glitchFrame;
			int minValue = 3;
			int num = 3;
			if (this._glitchFrame == 0)
			{
				minValue = 15;
				num = 120;
			}
			int num2 = this._glitchFrameCounter + 1;
			this._glitchFrameCounter = num2;
			if (num2 >= Main.rand.Next(minValue, num + 1))
			{
				this._glitchFrameCounter = 0;
				this._glitchFrame = (this._glitchFrame + 1) % 16;
				if ((this._glitchFrame == 4 || this._glitchFrame == 8 || this._glitchFrame == 12) && Main.rand.Next(3) == 0)
				{
					this._glitchVariation = Main.rand.Next(7);
				}
			}
			(affectedElement as UIImageFramed).SetFrame(7, 16, this._glitchVariation, this._glitchFrame, 0, 0);
		}

		// Token: 0x06003541 RID: 13633 RVA: 0x005E6F48 File Offset: 0x005E5148
		protected UIElement GetIconElement(float accumulatedHeight)
		{
			if (Main.ActiveWorldFileData.ZenithWorld)
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/IconEverythingAnimated", 1);
				UIImageFramed uiimageFramed = new UIImageFramed(asset, asset.Frame(7, 16, 0, 0, 0, 0));
				uiimageFramed.Top = new StyleDimension(accumulatedHeight + 8f, 0f);
				uiimageFramed.Left = new StyleDimension(8f, 0f);
				uiimageFramed.OnUpdate += this.UpdateGlitchAnimation;
				return uiimageFramed;
			}
			return new UICyclingImage(this.GetIcons())
			{
				Top = new StyleDimension(accumulatedHeight + 8f, 0f),
				Left = new StyleDimension(8f, 0f)
			};
		}

		// Token: 0x06003542 RID: 13634 RVA: 0x005E6FF9 File Offset: 0x005E51F9
		public void RefreshWorldIcon()
		{
			if (this._worldIcon != null)
			{
				this._worldIcon.Remove();
				this._worldIcon = this.GetIconElement(this._worldIconHeight);
				this._container.Append(this._worldIcon);
			}
		}

		// Token: 0x06003543 RID: 13635 RVA: 0x005E7034 File Offset: 0x005E5234
		private void AddWorldHeader(UIElement container, ref float accumulatedHeight)
		{
			this._worldIconHeight = accumulatedHeight;
			this._worldIcon = this.GetIconElement(accumulatedHeight);
			this._worldBacking = new UIPanel
			{
				HAlign = 0.5f,
				VAlign = 0f,
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Top = StyleDimension.FromPixels(this._worldIcon.Top.Pixels - 8f),
				Height = StyleDimension.FromPixelsAndPercent(this._worldIcon.Height.Pixels + 16f, 0f),
				IgnoresMouseInteraction = true
			};
			this._worldDivider = new UIImage(this._dividerTexture)
			{
				ScaleToFit = true,
				HAlign = 0f,
				VAlign = 0f,
				Left = StyleDimension.FromPixelsAndPercent(this._worldIcon.Width.Pixels + this._worldIcon.Left.Pixels, 0f),
				Width = StyleDimension.FromPixelsAndPercent(-this._worldIcon.Width.Pixels - this._worldIcon.Left.Pixels - 2f, 1f),
				Top = StyleDimension.FromPixels(this._worldIcon.Top.Pixels + this._worldIcon.Height.Pixels / 2f - 2f),
				Height = StyleDimension.FromPixels(4f)
			};
			this._worldName = new UIText(string.Empty, 1f, false)
			{
				HAlign = 0f,
				VAlign = 0f,
				Width = this._worldDivider.Width,
				Height = StyleDimension.FromPixelsAndPercent(64f, 0f),
				Top = StyleDimension.FromPixelsAndPercent(this._worldIcon.Top.Pixels + 4f, 0f),
				Left = StyleDimension.FromPixelsAndPercent(this._worldIcon.Width.Pixels + this._worldIcon.Left.Pixels + 8f, 0f)
			};
			this._worldName.TextOriginX = 0f;
			this._worldModeBacking = new UIPanel(this._innerPanelTexture, null, 6, 12)
			{
				HAlign = 0f,
				VAlign = 0f,
				Top = StyleDimension.FromPixelsAndPercent(this._worldDivider.Top.Pixels + 8f, 0f),
				Left = StyleDimension.FromPixelsAndPercent(this._worldIcon.Width.Pixels + this._worldIcon.Left.Pixels + 8f, 0f),
				Width = StyleDimension.FromPixels(140f),
				Height = StyleDimension.FromPixels(this._worldIcon.Height.Pixels / 2f - 8f)
			};
			this._worldMode = new UIText(string.Empty, 0.82f, false)
			{
				HAlign = 0.5f,
				VAlign = 0.5f,
				Width = StyleDimension.FromPercent(1f),
				Height = StyleDimension.FromPercent(1f)
			};
			this._worldMode.TextOriginY = 0.5f;
			this._worldModeBacking.Append(this._worldMode);
			this._worldSizeBacking = new UIPanel(this._innerPanelTexture, null, 6, 12)
			{
				HAlign = 0f,
				VAlign = 0f,
				Top = StyleDimension.FromPixelsAndPercent(this._worldDivider.Top.Pixels + 8f, 0f),
				Left = StyleDimension.FromPixelsAndPercent(this._worldModeBacking.Width.Pixels + this._worldModeBacking.Left.Pixels + 8f, 0f),
				Width = StyleDimension.FromPixels(140f),
				Height = StyleDimension.FromPixels(this._worldIcon.Height.Pixels / 2f - 8f)
			};
			this._worldSize = new UIText(string.Empty, 0.82f, false)
			{
				HAlign = 0.5f,
				VAlign = 0.5f,
				Width = StyleDimension.FromPercent(1f),
				Height = StyleDimension.FromPercent(1f)
			};
			this._worldSize.TextOriginY = 0.5f;
			this._worldSizeBacking.Append(this._worldSize);
			container.Append(this._worldBacking);
			container.Append(this._worldIcon);
			container.Append(this._worldDivider);
			container.Append(this._worldName);
			container.Append(this._worldModeBacking);
			container.Append(this._worldSizeBacking);
			accumulatedHeight += this._worldBacking.Height.Pixels + 4f;
		}

		// Token: 0x06003544 RID: 13636 RVA: 0x005E7534 File Offset: 0x005E5734
		public override void OnInitialize()
		{
			this._dividerTexture = Main.Assets.Request<Texture2D>("Images/UI/Divider", 1);
			this._innerPanelTexture = Main.Assets.Request<Texture2D>("Images/UI/InnerPanelBackground", 1);
			UIElement uielement = new UIElement();
			uielement.Width = StyleDimension.FromPixels(500f);
			uielement.Top.Set(220f, 0f);
			uielement.Height.Set(326f, 0f);
			uielement.HAlign = 0.5f;
			this._outerContainer = uielement;
			UIPanel uipanel = new UIPanel();
			uipanel.Width.Set(0f, 1f);
			uipanel.Height.Set(-110f, 1f);
			uipanel.BackgroundColor = new Color(33, 43, 79) * 0.8f;
			uipanel.SetPadding(8f);
			this._container = uipanel;
			uielement.Append(uipanel);
			UITextPanel<LocalizedText> uitextPanel = new UITextPanel<LocalizedText>(Language.GetText("UI.HostOptionsTitle"), 0.8f, true);
			uitextPanel.HAlign = 0.5f;
			uitextPanel.Top.Set(-40f, 0f);
			uitextPanel.SetPadding(15f);
			uitextPanel.BackgroundColor = new Color(73, 94, 171);
			this._title = uitextPanel;
			uielement.Append(uitextPanel);
			float num = 12f;
			this.AddWorldHeader(this._container, ref num);
			this._steamNeworkingButton = new UICharacterNameButton(Language.GetText("UI.HostOptionsSteamMultiplayer"), Language.GetText("UI.ConnectionPasswordEmpty"), null);
			this._steamNeworkingButton.Width = StyleDimension.FromPixelsAndPercent(0f, 1f);
			this._steamNeworkingButton.HAlign = 0.5f;
			this._steamNeworkingButton.Top = StyleDimension.FromPixels(num);
			this._steamNeworkingButton.OnLeftMouseDown += this.Click_Steam;
			this._steamNeworkingButton.TextValue.TextOriginX = 1f;
			this._steamNeworkingButton.TextValue.Width = StyleDimension.FromPixelsAndPercent(-this._steamNeworkingButton.TextValue.Left.Pixels - 12f, 1f);
			this._steamNeworkingButton.SetContents(this.GetEnabledString(true));
			this._steamNeworkingButton.SetSnapPoint("IP", 0, null, null);
			num += this._steamNeworkingButton.Height.Pixels + 8f;
			this._inviteOnlyButton = new UICharacterNameButton(Language.GetText("UI.HostOptionsAllowedUsers"), Language.GetText("UI.ConnectionPasswordEmpty"), null);
			this._inviteOnlyButton.Width = StyleDimension.FromPixelsAndPercent(0f, 1f);
			this._inviteOnlyButton.HAlign = 0.5f;
			this._inviteOnlyButton.Top = StyleDimension.FromPixels(num);
			this._inviteOnlyButton.OnLeftMouseDown += this.Click_InviteOnly;
			this._inviteOnlyButton.TextValue.TextOriginX = 1f;
			this._inviteOnlyButton.TextValue.Width = StyleDimension.FromPixelsAndPercent(-this._inviteOnlyButton.TextValue.Left.Pixels - 12f, 1f);
			this._inviteOnlyButton.SetContents(string.Empty);
			this._inviteOnlyButton.SetSnapPoint("Port", 0, null, null);
			num += this._inviteOnlyButton.Height.Pixels + 8f;
			this._friendOfFirendsButton = new UICharacterNameButton(Language.GetText("UI.HostOptionsFriendsOfFriends"), Language.GetText("UI.ConnectionPasswordEmpty"), null);
			this._friendOfFirendsButton.Width = StyleDimension.FromPixelsAndPercent(0f, 1f);
			this._friendOfFirendsButton.HAlign = 0.5f;
			this._friendOfFirendsButton.Top = StyleDimension.FromPixels(num);
			this._friendOfFirendsButton.OnLeftMouseDown += this.Click_FriendsOfFriends;
			this._friendOfFirendsButton.TextValue.TextOriginX = 1f;
			this._friendOfFirendsButton.TextValue.Width = StyleDimension.FromPixelsAndPercent(-this._friendOfFirendsButton.TextValue.Left.Pixels - 12f, 1f);
			this._friendOfFirendsButton.SetContents(string.Empty);
			this._friendOfFirendsButton.SetSnapPoint("Port", 0, null, null);
			num += this._friendOfFirendsButton.Height.Pixels + 8f;
			this._passwordButton = new UICharacterNameButton(Language.GetText("UI.ConnectionPassword"), Language.GetText("UI.ConnectionPasswordEmpty"), null);
			this._passwordButton.Width = StyleDimension.FromPixelsAndPercent(0f, 1f);
			this._passwordButton.HAlign = 0.5f;
			this._passwordButton.Top = StyleDimension.FromPixels(num);
			this._passwordButton.OnLeftMouseDown += this.Click_Password;
			this._passwordButton.SetContents(Netplay.ServerPassword);
			this._passwordButton.TextValue.TextOriginX = 1f;
			this._passwordButton.TextValue.Width = StyleDimension.FromPixelsAndPercent(-this._passwordButton.TextValue.Left.Pixels - 12f, 1f);
			this._passwordButton.SetSnapPoint("Password", 0, null, null);
			num += this._passwordButton.Height.Pixels + 8f;
			this.MakeBackAndHostButtons(uielement);
			base.Append(uielement);
		}

		// Token: 0x06003545 RID: 13637 RVA: 0x005E7AD8 File Offset: 0x005E5CD8
		public override void PreUpdate()
		{
			this.RefreshOptions();
			this._worldName.SetText(Main.ActiveWorldFileData.GetWorldName(false));
			string worldSizeName = Main.ActiveWorldFileData.WorldSizeName;
			Color white = Color.White;
			int gameMode = Main.ActiveWorldFileData.GameMode;
			string textValue;
			if (gameMode == 3)
			{
				textValue = Language.GetTextValue("UI.Creative");
				white = new Color(255, 131, 193);
			}
			else
			{
				int num = 1;
				if (gameMode != 1)
				{
					if (gameMode == 2)
					{
						num = 3;
					}
				}
				else
				{
					num = 2;
				}
				if (Main.ActiveWorldFileData.ForTheWorthy)
				{
					num++;
				}
				if (num == 4)
				{
					textValue = Language.GetTextValue("UI.Legendary");
					white = new Color(50, 205, 50);
				}
				else if (num == 3)
				{
					textValue = Language.GetTextValue("UI.Master");
					white = new Color(255, 38, 26);
				}
				else if (num == 2)
				{
					textValue = Language.GetTextValue("UI.Expert");
					white = new Color(255, 153, 0);
				}
				else
				{
					textValue = Language.GetTextValue("UI.Normal");
				}
			}
			this._worldMode.SetText(textValue);
			this._worldMode.TextColor = white;
			this._worldSize.SetText(worldSizeName);
			base.PreUpdate();
		}

		// Token: 0x06003546 RID: 13638 RVA: 0x005E7C11 File Offset: 0x005E5E11
		private void Click_GoBack(UIMouseEvent evt, UIElement listeningElement)
		{
			this.GoBack();
		}

		// Token: 0x06003547 RID: 13639 RVA: 0x005E7C19 File Offset: 0x005E5E19
		private void GoBack()
		{
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			Main.OpenMPLobbyUI();
		}

		// Token: 0x06003548 RID: 13640 RVA: 0x005E7C38 File Offset: 0x005E5E38
		private void MakeBackAndHostButtons(UIElement outerContainer)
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
			this._hostButton = new UITextPanel<LocalizedText>(Language.GetText("UI.Play"), 0.7f, true);
			this._hostButton.CopyStyle(this._backButton);
			this._hostButton.HAlign = 1f;
			this._hostButton.OnMouseOver += this.FadedMouseOver;
			this._hostButton.OnMouseOut += this.FadedMouseOut;
			this._hostButton.OnLeftClick += this.HostClick;
			outerContainer.Append(this._hostButton);
		}

		// Token: 0x06003549 RID: 13641 RVA: 0x005E7DAC File Offset: 0x005E5FAC
		private void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BackgroundColor = new Color(73, 94, 171);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x0600354A RID: 13642 RVA: 0x005E51E1 File Offset: 0x005E33E1
		private void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BackgroundColor = new Color(63, 82, 151) * 0.7f;
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x0600354B RID: 13643 RVA: 0x005E7E01 File Offset: 0x005E6001
		private void HostClick(UIMouseEvent evt, UIElement listeningElement)
		{
			Main.HostAndPlay();
		}

		// Token: 0x0600354C RID: 13644 RVA: 0x005E7C11 File Offset: 0x005E5E11
		public void HandleBackButtonUsage()
		{
			this.GoBack();
		}

		// Token: 0x0600354D RID: 13645 RVA: 0x005E7E08 File Offset: 0x005E6008
		private void Click_Steam(UIMouseEvent evt, UIElement listeningElement)
		{
			Main.MenuServerMode ^= ServerMode.Lobby;
			if ((Main.MenuServerMode & ServerMode.Lobby) == ServerMode.None)
			{
				Main.MenuServerMode = ServerMode.None;
			}
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x0600354E RID: 13646 RVA: 0x005E7E3A File Offset: 0x005E603A
		private void OnCanceledInput()
		{
			Main.MenuUI.SetState(this);
		}

		// Token: 0x0600354F RID: 13647 RVA: 0x005E7E47 File Offset: 0x005E6047
		private void Click_InviteOnly(UIMouseEvent evt, UIElement listeningElement)
		{
			Main.MenuServerMode ^= ServerMode.FriendsCanJoin;
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x06003550 RID: 13648 RVA: 0x005E7E6A File Offset: 0x005E606A
		private void Click_FriendsOfFriends(UIMouseEvent evt, UIElement listeningElement)
		{
			Main.MenuServerMode ^= ServerMode.FriendsOfFriends;
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x06003551 RID: 13649 RVA: 0x005E7E90 File Offset: 0x005E6090
		private void Click_Password(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.clrInput();
			UIVirtualKeyboard state = new UIVirtualKeyboard(Lang.menu[7].Value, Netplay.ServerPassword, new UIVirtualKeyboard.KeyboardSubmitEvent(this.OnFinishedPassword), new Action(this.OnCanceledInput), 0, true, 20);
			Main.MenuUI.SetState(state);
		}

		// Token: 0x06003552 RID: 13650 RVA: 0x005E7EF5 File Offset: 0x005E60F5
		private void OnFinishedPassword(string password)
		{
			Netplay.ServerPassword = password;
			this._passwordButton.SetContents(Netplay.ServerPassword);
			Main.MenuUI.SetState(this);
		}

		// Token: 0x06003553 RID: 13651 RVA: 0x005E7F18 File Offset: 0x005E6118
		public override void OnActivate()
		{
			this._passwordButton.SetContents(Netplay.ServerPassword);
			if (PlayerInput.UsingGamepadUI)
			{
				UILinkPointNavigator.ChangePoint(3000);
			}
			base.OnActivate();
		}

		// Token: 0x06003554 RID: 13652 RVA: 0x005E7F41 File Offset: 0x005E6141
		public override void Draw(SpriteBatch spriteBatch)
		{
			base.Draw(spriteBatch);
			this.SetupGamepadPoints(spriteBatch);
		}

		// Token: 0x06003555 RID: 13653 RVA: 0x005E7F54 File Offset: 0x005E6154
		private void SetupGamepadPoints(SpriteBatch spriteBatch)
		{
			UILinkPointNavigator.Shortcuts.BackButtonCommand = 7;
			if (SocialAPI.Mode != SocialMode.Steam)
			{
				UILinkPointNavigator.SetPosition(3003, this._passwordButton.GetDimensions().ToRectangle().Center.ToVector2());
				UILinkPointNavigator.SetPosition(3004, this._backButton.GetDimensions().ToRectangle().Center.ToVector2());
				UILinkPointNavigator.SetPosition(3005, this._hostButton.GetDimensions().ToRectangle().Center.ToVector2());
				if (UILinkPointNavigator.CurrentPoint < 3003 || UILinkPointNavigator.CurrentPoint > 3005)
				{
					UILinkPointNavigator.ChangePoint(3003);
				}
				UILinkPointNavigator.Points[3003].SetLinks(-3, -4, -1, 3005);
				UILinkPointNavigator.Points[3004].SetLinks(-3, 3005, 3003, -2);
				UILinkPointNavigator.Points[3005].SetLinks(3004, -4, 3003, -2);
				return;
			}
			bool flag = (Main.MenuServerMode & ServerMode.Lobby) > ServerMode.None;
			if (UILinkPointNavigator.CurrentPoint < 3000 || UILinkPointNavigator.CurrentPoint > 3005)
			{
				UILinkPointNavigator.ChangePoint(3000);
			}
			if (!flag && (UILinkPointNavigator.CurrentPoint == 3001 || UILinkPointNavigator.CurrentPoint == 3002))
			{
				UILinkPointNavigator.ChangePoint(3000);
			}
			if (flag)
			{
				UILinkPointNavigator.SetPosition(3001, this._inviteOnlyButton.GetDimensions().ToRectangle().Center.ToVector2());
				UILinkPointNavigator.SetPosition(3002, this._friendOfFirendsButton.GetDimensions().ToRectangle().Center.ToVector2());
			}
			UILinkPointNavigator.SetPosition(3000, this._steamNeworkingButton.GetDimensions().ToRectangle().Center.ToVector2());
			UILinkPointNavigator.SetPosition(3003, this._passwordButton.GetDimensions().ToRectangle().Center.ToVector2());
			UILinkPointNavigator.SetPosition(3004, this._backButton.GetDimensions().ToRectangle().Center.ToVector2());
			UILinkPointNavigator.SetPosition(3005, this._hostButton.GetDimensions().ToRectangle().Center.ToVector2());
			UILinkPointNavigator.Points[3004].SetLinks(-3, 3005, 3003, -2);
			UILinkPointNavigator.Points[3005].SetLinks(3004, -4, 3003, -2);
			if (flag)
			{
				UILinkPointNavigator.Points[3003].SetLinks(-3, -4, 3002, 3005);
				UILinkPointNavigator.Points[3002].SetLinks(-3, -4, 3001, 3003);
				UILinkPointNavigator.Points[3001].SetLinks(-3, -4, 3000, 3002);
				UILinkPointNavigator.Points[3000].SetLinks(-3, -4, -1, 3001);
				return;
			}
			UILinkPointNavigator.Points[3003].SetLinks(-3, -4, 3000, 3005);
			UILinkPointNavigator.Points[3000].SetLinks(-3, -4, -1, 3003);
		}

		// Token: 0x04006531 RID: 25905
		private UITextPanel<LocalizedText> _hostButton;

		// Token: 0x04006532 RID: 25906
		private UITextPanel<LocalizedText> _backButton;

		// Token: 0x04006533 RID: 25907
		private UICharacterNameButton _steamNeworkingButton;

		// Token: 0x04006534 RID: 25908
		private UICharacterNameButton _inviteOnlyButton;

		// Token: 0x04006535 RID: 25909
		private UICharacterNameButton _friendOfFirendsButton;

		// Token: 0x04006536 RID: 25910
		private UICharacterNameButton _passwordButton;

		// Token: 0x04006537 RID: 25911
		private UIPanel _worldBacking;

		// Token: 0x04006538 RID: 25912
		private UIImage _worldDivider;

		// Token: 0x04006539 RID: 25913
		private UIText _worldName;

		// Token: 0x0400653A RID: 25914
		private UIElement _worldIcon;

		// Token: 0x0400653B RID: 25915
		private float _worldIconHeight;

		// Token: 0x0400653C RID: 25916
		private UIPanel _worldModeBacking;

		// Token: 0x0400653D RID: 25917
		private UIPanel _worldSizeBacking;

		// Token: 0x0400653E RID: 25918
		private UIText _worldMode;

		// Token: 0x0400653F RID: 25919
		private UIText _worldSize;

		// Token: 0x04006540 RID: 25920
		private Asset<Texture2D> _dividerTexture;

		// Token: 0x04006541 RID: 25921
		private Asset<Texture2D> _innerPanelTexture;

		// Token: 0x04006542 RID: 25922
		private List<UIElement> panelOptions = new List<UIElement>();

		// Token: 0x04006543 RID: 25923
		private List<UIElement> refreshPanelOptions = new List<UIElement>();

		// Token: 0x04006544 RID: 25924
		private UITextPanel<LocalizedText> _title;

		// Token: 0x04006545 RID: 25925
		private UIPanel _container;

		// Token: 0x04006546 RID: 25926
		private UIElement _outerContainer;

		// Token: 0x04006547 RID: 25927
		protected int _glitchFrameCounter;

		// Token: 0x04006548 RID: 25928
		protected int _glitchFrame;

		// Token: 0x04006549 RID: 25929
		protected int _glitchVariation;

		// Token: 0x0400654A RID: 25930
		private const int PlatformMPButtonIndex = 3000;

		// Token: 0x0400654B RID: 25931
		private const int AllowedUsersButtonIndex = 3001;

		// Token: 0x0400654C RID: 25932
		private const int FriendsButtonIndex = 3002;

		// Token: 0x0400654D RID: 25933
		private const int PasswordButtonIndex = 3003;

		// Token: 0x0400654E RID: 25934
		private const int BackButtonIndex = 3004;

		// Token: 0x0400654F RID: 25935
		private const int PlayButtonIndex = 3005;
	}
}
