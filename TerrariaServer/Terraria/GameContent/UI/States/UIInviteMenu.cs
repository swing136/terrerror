using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.OS;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Net.Sockets;
using Terraria.Social;
using Terraria.UI;
using Terraria.UI.Gamepad;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x020005EE RID: 1518
	public class UIInviteMenu : UIState, IHaveBackButtonCommand
	{
		// Token: 0x060034FD RID: 13565 RVA: 0x005E3AFC File Offset: 0x005E1CFC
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

		// Token: 0x060034FE RID: 13566 RVA: 0x005E3BB8 File Offset: 0x005E1DB8
		public static bool IsLocalIp(string serverAddress)
		{
			if (UIInviteMenu.lastRequest == serverAddress)
			{
				return UIInviteMenu.lastRequestResult;
			}
			UIInviteMenu.lastRequest = serverAddress;
			IPAddress ipaddress;
			if (!IPAddress.TryParse(serverAddress, out ipaddress))
			{
				UIInviteMenu.lastRequestResult = false;
				return false;
			}
			byte[] addressBytes = ipaddress.GetAddressBytes();
			if (ipaddress.AddressFamily == AddressFamily.InterNetwork)
			{
				UIInviteMenu.lastRequestResult = (addressBytes[0] == 10 || (addressBytes[0] == 172 && addressBytes[1] >= 16 && addressBytes[1] <= 31) || (addressBytes[0] == 192 && addressBytes[1] == 168) || addressBytes[0] == 127 || (addressBytes[0] == 169 && addressBytes[1] == 254));
			}
			else if (ipaddress.AddressFamily == AddressFamily.InterNetworkV6)
			{
				UIInviteMenu.lastRequestResult = (ipaddress.IsIPv6LinkLocal || ipaddress.Equals(IPAddress.IPv6Loopback) || (addressBytes[0] & 254) == 252 || (addressBytes[0] == 254 && (addressBytes[1] & 192) == 128));
			}
			else
			{
				UIInviteMenu.lastRequestResult = false;
			}
			return UIInviteMenu.lastRequestResult;
		}

		// Token: 0x060034FF RID: 13567 RVA: 0x005E3CBC File Offset: 0x005E1EBC
		public bool NetClient_DisplayPortMapping()
		{
			bool flag = Main.ServerHasRemoteIP;
			if (!flag && !(Netplay.Connection.Socket is SocialSocket) && !UIInviteMenu.IsLocalIp(Netplay.ServerIPText))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06003500 RID: 13568 RVA: 0x005E3CF2 File Offset: 0x005E1EF2
		public string GetServerAddress()
		{
			if (Main.ServerHasRemoteIP)
			{
				return Main.ServerRemoteIP.ToString();
			}
			return Netplay.ServerIPText;
		}

		// Token: 0x06003501 RID: 13569 RVA: 0x005E3D0B File Offset: 0x005E1F0B
		public int GetServerPort()
		{
			if (Main.ServerHasRemoteIP)
			{
				return Main.ServerRemotePort;
			}
			return Netplay.ListenPort;
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06003502 RID: 13570 RVA: 0x005E3D1F File Offset: 0x005E1F1F
		private bool HasServerInfo
		{
			get
			{
				return this.NetClient_DisplayPortMapping();
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06003503 RID: 13571 RVA: 0x005E3D27 File Offset: 0x005E1F27
		private bool CanInvite
		{
			get
			{
				return SocialAPI.Network != null && SocialAPI.Network.CanInvite();
			}
		}

		// Token: 0x06003504 RID: 13572 RVA: 0x005E3D3C File Offset: 0x005E1F3C
		public override void PreUpdate()
		{
			base.PreUpdate();
			if (this.hasInviteButton != this.CanInvite)
			{
				this.hasInviteButton = this.CanInvite;
				if (this.hasInviteButton)
				{
					this._outerContainer.Append(this._inviteButton);
					this._backButton.HAlign = 0f;
				}
				else
				{
					this._outerContainer.RemoveChild(this._inviteButton);
					this._backButton.HAlign = 0.5f;
				}
			}
			if (this.hasServerInfo != this.HasServerInfo)
			{
				this.hasServerInfo = this.HasServerInfo;
				if (this.hasServerInfo)
				{
					this._frame.Append(this._copyButton);
				}
				else
				{
					this._frame.RemoveChild(this._copyButton);
				}
				this.UpdateTextAndResize();
			}
			bool flag = Main.HidePassword && (this.hasServerInfo || Main.ServerHasPassword);
			if (this.hidePasswords != flag)
			{
				this.hidePasswords = flag;
				if (flag)
				{
					this._frame.Append(this._visButton);
				}
				else
				{
					this._frame.RemoveChild(this._visButton);
				}
			}
			if (flag)
			{
				if (this.hasServerInfo)
				{
					this._visButton.Left = StyleDimension.FromPixelsAndPercent(-44f, 0f);
					return;
				}
				this._visButton.Left = StyleDimension.FromPixelsAndPercent(-8f, 0f);
			}
		}

		// Token: 0x06003505 RID: 13573 RVA: 0x005E3E94 File Offset: 0x005E2094
		public void RefreshServerText()
		{
			this.CachedString = string.Empty;
			bool flag = false;
			bool flag2 = false;
			if (Main.netMode == 1)
			{
				flag = this.NetClient_DisplayPortMapping();
				flag2 = !flag;
			}
			if (this.CanInvite)
			{
				this.CachedString += Language.GetTextValue("Crossplay.PlatformPlay");
			}
			bool flag3 = Main.countsAsHostForGameplay[Main.myPlayer];
			bool flag4 = false;
			if (flag)
			{
				if (!string.IsNullOrEmpty(this.CachedString))
				{
					this.CachedString += "\n";
				}
				string text = this.GetServerAddress();
				string text2 = this.GetServerPort().ToString();
				if (!this.ShowIPs)
				{
					string text3 = string.Empty;
					for (int i = 0; i < text.Length; i++)
					{
						text3 += "*";
					}
					text = text3;
					text3 = string.Empty;
					for (int j = 0; j < text2.Length; j++)
					{
						text3 += "*";
					}
					text2 = text3;
				}
				this.CachedString += Language.GetTextValue("Crossplay.RemoteServerIPText", text, text2);
			}
			else if (Netplay.UseUPNP && flag2 && flag3)
			{
				if (!flag4)
				{
					if (!string.IsNullOrEmpty(this.CachedString))
					{
						this.CachedString += "\n";
					}
					this.CachedString += Language.GetTextValue("Crossplay.RemoteServerNoIP");
				}
			}
			else if (Netplay.UseUPNP && flag3 && !flag4)
			{
				if (!string.IsNullOrEmpty(this.CachedString))
				{
					this.CachedString += "\n";
				}
				this.CachedString += Language.GetTextValue("Crossplay.RemoteServerRefreshUPNP");
			}
			if (flag3 || Main.LocalModeServer)
			{
				if (!string.IsNullOrEmpty(this.CachedString))
				{
					this.CachedString += "\n";
				}
				this.CachedString += Language.GetTextValue("Crossplay.BroadcastingOnLAN");
			}
			if (Main.ServerHasPassword)
			{
				if (!string.IsNullOrEmpty(this.CachedString))
				{
					this.CachedString += "\n";
				}
				string text4 = Netplay.ServerPassword;
				if (!this.ShowIPs)
				{
					string text5 = string.Empty;
					for (int k = 0; k < text4.Length; k++)
					{
						text5 += "*";
					}
					text4 = text5;
				}
				this.CachedString += Language.GetTextValue("Crossplay.RemoteServerPassword", text4);
			}
		}

		// Token: 0x06003506 RID: 13574 RVA: 0x0001997E File Offset: 0x00017B7E
		private void UpdateText()
		{
		}

		// Token: 0x06003507 RID: 13575 RVA: 0x005E412C File Offset: 0x005E232C
		private void UpdateTextAndResize()
		{
			this.RefreshServerText();
			this._descriptionText.SetText(this.CachedString);
			float num = 104f;
			if (this.HasServerInfo || Main.ServerHasPassword)
			{
				num = 124f;
			}
			this._outerContainer.Height.Set(110f + Math.Min(this._descriptionText.MinHeight.Pixels, 160f) + num, 0f);
		}

		// Token: 0x06003508 RID: 13576 RVA: 0x005E41A4 File Offset: 0x005E23A4
		public override void OnActivate()
		{
			this.ShowIPs = !Main.HidePassword;
			this.InitializePage();
			this.UpdateTextAndResize();
			this._worldName.SetText(Main.worldName);
			string text = string.Empty;
			int num = Main.maxTilesX;
			if (num <= 4200)
			{
				if (num == 1750)
				{
					text = Language.GetTextValue("UI.WorldSizeTiny");
					goto IL_A1;
				}
				if (num == 4200)
				{
					text = Language.GetTextValue("UI.WorldSizeSmall");
					goto IL_A1;
				}
			}
			else
			{
				if (num == 6400)
				{
					text = Language.GetTextValue("UI.WorldSizeMedium");
					goto IL_A1;
				}
				if (num == 8400)
				{
					text = Language.GetTextValue("UI.WorldSizeLarge");
					goto IL_A1;
				}
			}
			text = Language.GetTextValue("UI.WorldSizeUnknown");
			IL_A1:
			Color white = Color.White;
			string textValue;
			if (Main.GameMode == 3)
			{
				textValue = Language.GetTextValue("UI.Creative");
				white = new Color(255, 131, 193);
			}
			else
			{
				int num2 = 1;
				num = Main.GameMode;
				if (num != 1)
				{
					if (num == 2)
					{
						num2 = 3;
					}
				}
				else
				{
					num2 = 2;
				}
				if (Main.getGoodWorld)
				{
					num2++;
				}
				if (num2 == 4)
				{
					textValue = Language.GetTextValue("UI.Legendary");
					white = new Color(50, 205, 50);
				}
				else if (num2 == 3)
				{
					textValue = Language.GetTextValue("UI.Master");
					white = new Color(255, 38, 26);
				}
				else if (num2 == 2)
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
			this._worldSize.SetText(text);
			this._playerCount.SetText(this.GetActivePlayerCount() + "/" + Main.maxNetPlayers);
			if (PlayerInput.UsingGamepadUI)
			{
				if (this.CanInvite)
				{
					UILinkPointNavigator.ChangePoint(3003);
					return;
				}
				UILinkPointNavigator.ChangePoint(3002);
			}
		}

		// Token: 0x06003509 RID: 13577 RVA: 0x005E439C File Offset: 0x005E259C
		public int GetActivePlayerCount()
		{
			int num = 0;
			for (int i = 0; i < 255; i++)
			{
				if (Main.player[i] != null && Main.player[i].active)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x0600350A RID: 13578 RVA: 0x005E43D7 File Offset: 0x005E25D7
		private void OpenInviteOverlay()
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			SocialAPI.Network.OpenInviteInterface();
		}

		// Token: 0x0600350B RID: 13579 RVA: 0x005E43F8 File Offset: 0x005E25F8
		private void CopyInviteInfo()
		{
			if (this.HasServerInfo)
			{
				string value = string.Empty;
				string serverAddress = this.GetServerAddress();
				string arg = this.GetServerPort().ToString();
				if (Main.ServerHasPassword)
				{
					value = LanguageManager.Instance.GetTextValue("Crossplay.InviteRemoteServerIPTextPassword", serverAddress, arg, Netplay.ServerPassword);
				}
				else
				{
					value = LanguageManager.Instance.GetTextValue("Crossplay.InviteRemoteServerIPText", serverAddress, arg);
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				Platform.Get<IClipboard>().Value = value;
			}
		}

		// Token: 0x0600350C RID: 13580 RVA: 0x005E447C File Offset: 0x005E267C
		public void InitializePage()
		{
			this._dividerTexture = Main.Assets.Request<Texture2D>("Images/UI/Divider", 1);
			this._innerPanelTexture = Main.Assets.Request<Texture2D>("Images/UI/InnerPanelBackground", 1);
			UIElement uielement = new UIElement();
			uielement.Width = StyleDimension.FromPixels(500f);
			uielement.Height.Set(374f, 0f);
			uielement.HAlign = 0.5f;
			uielement.VAlign = 0.5f;
			this._outerContainer = uielement;
			UIPanel uipanel = new UIPanel();
			uipanel.Width.Set(0f, 1f);
			uipanel.Height.Set(-110f, 1f);
			uipanel.BackgroundColor = new Color(33, 43, 79) * 0.8f;
			uipanel.SetPadding(8f);
			this._container = uipanel;
			uielement.Append(uipanel);
			float num = 0f;
			this.AddWorldHeader(uipanel, ref num);
			this.AddDescriptionPanel(uipanel, ref num);
			this.MakeBackAndInviteButtons(uielement);
			base.Append(uielement);
		}

		// Token: 0x0600350D RID: 13581 RVA: 0x005E4588 File Offset: 0x005E2788
		protected List<Asset<Texture2D>> GetIcons()
		{
			List<Asset<Texture2D>> list = new List<Asset<Texture2D>>();
			if (Main.drunkWorld)
			{
				list.Add(UIInviteMenu.GetSeedIcon("CorruptionCrimson", true, false));
			}
			if (Main.getGoodWorld)
			{
				list.Add(UIInviteMenu.GetSeedIcon("FTW", true, true));
			}
			if (Main.notTheBeesWorld)
			{
				list.Add(UIInviteMenu.GetSeedIcon("NotTheBees", true, true));
			}
			if (Main.tenthAnniversaryWorld)
			{
				list.Add(UIInviteMenu.GetSeedIcon("Anniversary", true, true));
			}
			if (Main.dontStarveWorld)
			{
				list.Add(UIInviteMenu.GetSeedIcon("DontStarve", true, true));
			}
			if (Main.remixWorld)
			{
				list.Add(UIInviteMenu.GetSeedIcon("Remix", true, true));
			}
			if (Main.noTrapsWorld)
			{
				list.Add(UIInviteMenu.GetSeedIcon("Traps", true, true));
			}
			if (Main.skyblockWorld)
			{
				list.Add(UIInviteMenu.GetSeedIcon("Skyblock", false, false));
			}
			if (list.Count > 0)
			{
				return list;
			}
			list.Add(UIInviteMenu.GetSeedIcon("", true, true));
			return list;
		}

		// Token: 0x0600350E RID: 13582 RVA: 0x005E4684 File Offset: 0x005E2884
		private static Asset<Texture2D> GetSeedIcon(string seed, bool hardmodeVariants = true, bool evilVariants = true)
		{
			string text = "Images/UI/Icon";
			if (hardmodeVariants)
			{
				text += (Main.hardMode ? "Hallow" : "");
			}
			if (evilVariants)
			{
				text += (WorldGen.crimson ? "Corruption" : "Crimson");
			}
			text += seed;
			return Main.Assets.Request<Texture2D>(text, 1);
		}

		// Token: 0x0600350F RID: 13583 RVA: 0x005E46E8 File Offset: 0x005E28E8
		protected UIElement GetIconElement(float accumulatedHeight)
		{
			if (Main.zenithWorld)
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

		// Token: 0x06003510 RID: 13584 RVA: 0x005E4794 File Offset: 0x005E2994
		private void AddWorldHeader(UIElement container, ref float accumulatedHeight)
		{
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
			this._playerCountBacking = new UIPanel(this._innerPanelTexture, null, 6, 12)
			{
				HAlign = 0f,
				VAlign = 0f,
				Top = StyleDimension.FromPixelsAndPercent(this._worldDivider.Top.Pixels + 8f, 0f),
				Left = StyleDimension.FromPixelsAndPercent(this._worldSizeBacking.Width.Pixels + this._worldSizeBacking.Left.Pixels + 8f, 0f),
				Width = StyleDimension.FromPixels(100f),
				Height = StyleDimension.FromPixels(this._worldIcon.Height.Pixels / 2f - 8f)
			};
			this._playerCount = new UIText(string.Empty, 0.82f, false)
			{
				HAlign = 0.5f,
				VAlign = 0.5f,
				Width = StyleDimension.FromPercent(1f),
				Height = StyleDimension.FromPercent(1f)
			};
			this._playerCount.TextOriginY = 0.5f;
			this._playerCountBacking.Append(this._playerCount);
			container.Append(this._worldBacking);
			container.Append(this._worldIcon);
			container.Append(this._worldDivider);
			container.Append(this._worldName);
			container.Append(this._worldModeBacking);
			container.Append(this._worldSizeBacking);
			container.Append(this._playerCountBacking);
			accumulatedHeight += this._worldBacking.Height.Pixels;
		}

		// Token: 0x06003511 RID: 13585 RVA: 0x005E4DC0 File Offset: 0x005E2FC0
		private void AddDescriptionPanel(UIElement container, ref float accumulatedHeight)
		{
			UISlicedImage uislicedImage = new UISlicedImage(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelHighlight", 1))
			{
				HAlign = 0.5f,
				VAlign = 1f,
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Left = StyleDimension.FromPixels(0f),
				Height = StyleDimension.FromPixelsAndPercent(-4f - accumulatedHeight, 1f)
			};
			this._frame = uislicedImage;
			uislicedImage.SetSliceDepths(10);
			uislicedImage.Color = Color.LightGray * 0.7f;
			container.Append(uislicedImage);
			UIText uitext = new UIText(Language.GetText("UI.WorldDescriptionDefault"), 0.82f, false)
			{
				HAlign = 0f,
				VAlign = 0f,
				Width = StyleDimension.FromPixelsAndPercent(-20f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(-10f, 1f),
				Top = StyleDimension.FromPixelsAndPercent(5f, 0f)
			};
			uitext.IsWrapped = true;
			uitext.PaddingLeft = 8f;
			uitext.PaddingRight = 8f;
			uitext.PaddingTop = 6f;
			uislicedImage.Append(uitext);
			this._descriptionText = uitext;
			UIColoredImageButton uicoloredImageButton = new UIColoredImageButton(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/Copy", 1), true)
			{
				VAlign = 1f,
				HAlign = 1f
			};
			uicoloredImageButton.Left = StyleDimension.FromPixelsAndPercent(-8f, 0f);
			uicoloredImageButton.Top = StyleDimension.FromPixelsAndPercent(-8f, 0f);
			uicoloredImageButton.OnLeftMouseDown += this.CopyButton_OnLeftMouseDown;
			uislicedImage.Append(uicoloredImageButton);
			this._copyButton = uicoloredImageButton;
			UIColoredImageButton uicoloredImageButton2 = new UIColoredImageButton(Main.Assets.Request<Texture2D>("Images/Inventory_Tick_On", 1), true)
			{
				VAlign = 1f,
				HAlign = 1f
			};
			uicoloredImageButton2.Left = StyleDimension.FromPixelsAndPercent(-44f, 0f);
			uicoloredImageButton2.Top = StyleDimension.FromPixelsAndPercent(-8f, 0f);
			uicoloredImageButton2.OnLeftMouseDown += this.VisButton_OnLeftMouseDown;
			uislicedImage.Append(uicoloredImageButton2);
			this._visButton = uicoloredImageButton2;
		}

		// Token: 0x06003512 RID: 13586 RVA: 0x005E4FF0 File Offset: 0x005E31F0
		private void CopyButton_OnLeftMouseDown(UIMouseEvent evt, UIElement listeningElement)
		{
			this.CopyInviteInfo();
		}

		// Token: 0x06003513 RID: 13587 RVA: 0x005E4FF8 File Offset: 0x005E31F8
		private void VisButton_OnLeftMouseDown(UIMouseEvent evt, UIElement listeningElement)
		{
			this.ShowIPs = !this.ShowIPs;
			this.UpdateTextAndResize();
		}

		// Token: 0x06003514 RID: 13588 RVA: 0x005E5010 File Offset: 0x005E3210
		private void MakeBackAndInviteButtons(UIElement outerContainer)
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
			this._inviteButton = new UITextPanel<LocalizedText>(Language.GetText("Crossplay.InviteTitle"), 0.7f, true);
			this._inviteButton.CopyStyle(this._backButton);
			this._inviteButton.HAlign = 1f;
			this._inviteButton.OnMouseOver += this.FadedMouseOver;
			this._inviteButton.OnMouseOut += this.FadedMouseOut;
			this._inviteButton.OnLeftClick += this._inviteButton_OnLeftClick;
			outerContainer.Append(this._inviteButton);
		}

		// Token: 0x06003515 RID: 13589 RVA: 0x005E5184 File Offset: 0x005E3384
		private void _inviteButton_OnLeftClick(UIMouseEvent evt, UIElement listeningElement)
		{
			this.OpenInviteOverlay();
		}

		// Token: 0x06003516 RID: 13590 RVA: 0x005E518C File Offset: 0x005E338C
		private void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BackgroundColor = new Color(73, 94, 171);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x06003517 RID: 13591 RVA: 0x005E51E1 File Offset: 0x005E33E1
		private void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BackgroundColor = new Color(63, 82, 151) * 0.7f;
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x06003518 RID: 13592 RVA: 0x005E5220 File Offset: 0x005E3420
		public override void Draw(SpriteBatch spriteBatch)
		{
			base.Draw(spriteBatch);
			string text = null;
			if (this.HasServerInfo && this._copyButton.IsMouseHovering)
			{
				text = Language.GetTextValue("Crossplay.CopyInviteToClipboard");
			}
			if ((this.HasServerInfo || Main.ServerHasPassword) && Main.HidePassword && this._visButton.IsMouseHovering)
			{
				if (this.ShowIPs)
				{
					text = Language.GetTextValue("Crossplay.HideSessionInfo");
				}
				else
				{
					text = Language.GetTextValue("Crossplay.ShowSessionInfo");
				}
			}
			if (text != null)
			{
				float x = FontAssets.MouseText.Value.MeasureString(text).X;
				Vector2 vector = new Vector2((float)Main.mouseX, (float)Main.mouseY) + new Vector2(16f);
				if (vector.Y > (float)(Main.screenHeight - 30))
				{
					vector.Y = (float)(Main.screenHeight - 30);
				}
				if (vector.X > (float)Main.screenWidth - x)
				{
					vector.X = (float)Main.screenWidth - x;
				}
				Utils.DrawBorderStringFourWay(spriteBatch, FontAssets.MouseText.Value, text, vector.X, vector.Y, new Color((int)Main.mouseTextColor, (int)Main.mouseTextColor, (int)Main.mouseTextColor, (int)Main.mouseTextColor), Color.Black, Vector2.Zero, 1f);
			}
			this.SetupGamepadPoints(spriteBatch);
		}

		// Token: 0x06003519 RID: 13593 RVA: 0x005E5364 File Offset: 0x005E3564
		private void SetupGamepadPoints(SpriteBatch spriteBatch)
		{
			UILinkPointNavigator.Shortcuts.BackButtonCommand = 7;
			int pointID = 3003;
			bool canInvite = this.CanInvite;
			bool flag = this.HasServerInfo;
			bool flag2 = Main.HidePassword && (flag || Main.ServerHasPassword);
			if (!flag)
			{
				pointID = 3002;
			}
			if ((UILinkPointNavigator.CurrentPoint == 3003 && !canInvite) || (UILinkPointNavigator.CurrentPoint == 3001 && !flag) || (UILinkPointNavigator.CurrentPoint == 3000 && !flag2))
			{
				UILinkPointNavigator.ChangePoint(pointID);
			}
			UILinkPointNavigator.SetPosition(3002, this._backButton.GetDimensions().ToRectangle().Center.ToVector2());
			if (canInvite)
			{
				UILinkPointNavigator.SetPosition(3003, this._inviteButton.GetDimensions().ToRectangle().Center.ToVector2());
			}
			if (flag)
			{
				UILinkPointNavigator.SetPosition(3001, this._copyButton.GetDimensions().ToRectangle().Center.ToVector2());
			}
			if (flag2)
			{
				UILinkPointNavigator.SetPosition(3000, this._visButton.GetDimensions().ToRectangle().Center.ToVector2());
			}
			int up = flag ? 3001 : (flag2 ? 3000 : -1);
			int down = canInvite ? 3003 : 3002;
			UILinkPointNavigator.Points[3002].SetLinks(-3, canInvite ? 3003 : -4, up, -2);
			UILinkPointNavigator.Points[3003].SetLinks(3002, -4, up, -2);
			UILinkPointNavigator.Points[3001].SetLinks(flag2 ? 3000 : -3, -4, -1, down);
			UILinkPointNavigator.Points[3000].SetLinks(-3, flag ? 3001 : -4, -1, down);
		}

		// Token: 0x0600351A RID: 13594 RVA: 0x005E554D File Offset: 0x005E374D
		private void Click_GoBack(UIMouseEvent evt, UIElement listeningElement)
		{
			this.GoBack();
		}

		// Token: 0x0600351B RID: 13595 RVA: 0x005E257C File Offset: 0x005E077C
		private void GoBack()
		{
			IngameFancyUI.Close(false);
		}

		// Token: 0x0600351C RID: 13596 RVA: 0x005E554D File Offset: 0x005E374D
		public void HandleBackButtonUsage()
		{
			this.GoBack();
		}

		// Token: 0x040064EF RID: 25839
		private UITextPanel<LocalizedText> _inviteButton;

		// Token: 0x040064F0 RID: 25840
		private UITextPanel<LocalizedText> _backButton;

		// Token: 0x040064F1 RID: 25841
		private UIText _descriptionText;

		// Token: 0x040064F2 RID: 25842
		private UIColoredImageButton _copyButton;

		// Token: 0x040064F3 RID: 25843
		private UIColoredImageButton _visButton;

		// Token: 0x040064F4 RID: 25844
		private UIPanel _worldBacking;

		// Token: 0x040064F5 RID: 25845
		private UIImage _worldDivider;

		// Token: 0x040064F6 RID: 25846
		private UIText _worldName;

		// Token: 0x040064F7 RID: 25847
		private UIElement _worldIcon;

		// Token: 0x040064F8 RID: 25848
		private UIPanel _worldModeBacking;

		// Token: 0x040064F9 RID: 25849
		private UIPanel _worldSizeBacking;

		// Token: 0x040064FA RID: 25850
		private UIPanel _playerCountBacking;

		// Token: 0x040064FB RID: 25851
		private UIText _worldMode;

		// Token: 0x040064FC RID: 25852
		private UIText _worldSize;

		// Token: 0x040064FD RID: 25853
		private UIText _playerCount;

		// Token: 0x040064FE RID: 25854
		private Asset<Texture2D> _dividerTexture;

		// Token: 0x040064FF RID: 25855
		private Asset<Texture2D> _innerPanelTexture;

		// Token: 0x04006500 RID: 25856
		private string CachedString;

		// Token: 0x04006501 RID: 25857
		public bool ShowIPs = true;

		// Token: 0x04006502 RID: 25858
		public bool DisplayInvite;

		// Token: 0x04006503 RID: 25859
		public bool DisplayHideShow;

		// Token: 0x04006504 RID: 25860
		private UISlicedImage _frame;

		// Token: 0x04006505 RID: 25861
		private static string lastRequest;

		// Token: 0x04006506 RID: 25862
		private static bool lastRequestResult;

		// Token: 0x04006507 RID: 25863
		protected int _glitchFrameCounter;

		// Token: 0x04006508 RID: 25864
		protected int _glitchFrame;

		// Token: 0x04006509 RID: 25865
		protected int _glitchVariation;

		// Token: 0x0400650A RID: 25866
		private bool hasInviteButton = true;

		// Token: 0x0400650B RID: 25867
		private bool hasServerInfo = true;

		// Token: 0x0400650C RID: 25868
		private bool hidePasswords = true;

		// Token: 0x0400650D RID: 25869
		private UIElement _outerContainer;

		// Token: 0x0400650E RID: 25870
		private UIElement _backPanel;

		// Token: 0x0400650F RID: 25871
		private UIElement _container;

		// Token: 0x04006510 RID: 25872
		private UIList _list;

		// Token: 0x04006511 RID: 25873
		private UIScrollbar _scrollBar;

		// Token: 0x04006512 RID: 25874
		private bool _isScrollbarAttached;

		// Token: 0x04006513 RID: 25875
		private const int ShowButtonIndex = 3000;

		// Token: 0x04006514 RID: 25876
		private const int CopyButtonIndex = 3001;

		// Token: 0x04006515 RID: 25877
		private const int BackButtonIndex = 3002;

		// Token: 0x04006516 RID: 25878
		private const int InviteButtonIndex = 3003;
	}
}
