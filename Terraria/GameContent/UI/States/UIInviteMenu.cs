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
	// Token: 0x020007BC RID: 1980
	public class UIInviteMenu : UIState, IHaveBackButtonCommand
	{
		// Token: 0x06003C7D RID: 15485 RVA: 0x0060C054 File Offset: 0x0060A254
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

		// Token: 0x06003C7E RID: 15486 RVA: 0x0060C110 File Offset: 0x0060A310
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

		// Token: 0x06003C7F RID: 15487 RVA: 0x0060C214 File Offset: 0x0060A414
		public bool NetClient_DisplayPortMapping()
		{
			bool flag = Main.ServerHasRemoteIP;
			if (!flag && !(Netplay.Connection.Socket is SocialSocket) && !UIInviteMenu.IsLocalIp(Netplay.ServerIPText))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06003C80 RID: 15488 RVA: 0x0060C24A File Offset: 0x0060A44A
		public string GetServerAddress()
		{
			if (Main.ServerHasRemoteIP)
			{
				return Main.ServerRemoteIP.ToString();
			}
			return Netplay.ServerIPText;
		}

		// Token: 0x06003C81 RID: 15489 RVA: 0x0060C263 File Offset: 0x0060A463
		public int GetServerPort()
		{
			if (Main.ServerHasRemoteIP)
			{
				return Main.ServerRemotePort;
			}
			return Netplay.ListenPort;
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06003C82 RID: 15490 RVA: 0x0060C277 File Offset: 0x0060A477
		private bool HasServerInfo
		{
			get
			{
				return this.NetClient_DisplayPortMapping();
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06003C83 RID: 15491 RVA: 0x0060C27F File Offset: 0x0060A47F
		private bool CanInvite
		{
			get
			{
				return SocialAPI.Network != null && SocialAPI.Network.CanInvite();
			}
		}

		// Token: 0x06003C84 RID: 15492 RVA: 0x0060C294 File Offset: 0x0060A494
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

		// Token: 0x06003C85 RID: 15493 RVA: 0x0060C3EC File Offset: 0x0060A5EC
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

		// Token: 0x06003C86 RID: 15494 RVA: 0x0000B7AA File Offset: 0x000099AA
		private void UpdateText()
		{
		}

		// Token: 0x06003C87 RID: 15495 RVA: 0x0060C684 File Offset: 0x0060A884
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

		// Token: 0x06003C88 RID: 15496 RVA: 0x0060C6FC File Offset: 0x0060A8FC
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

		// Token: 0x06003C89 RID: 15497 RVA: 0x0060C8F4 File Offset: 0x0060AAF4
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

		// Token: 0x06003C8A RID: 15498 RVA: 0x0060C92F File Offset: 0x0060AB2F
		private void OpenInviteOverlay()
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			SocialAPI.Network.OpenInviteInterface();
		}

		// Token: 0x06003C8B RID: 15499 RVA: 0x0060C950 File Offset: 0x0060AB50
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

		// Token: 0x06003C8C RID: 15500 RVA: 0x0060C9D4 File Offset: 0x0060ABD4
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

		// Token: 0x06003C8D RID: 15501 RVA: 0x0060CAE0 File Offset: 0x0060ACE0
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

		// Token: 0x06003C8E RID: 15502 RVA: 0x0060CBDC File Offset: 0x0060ADDC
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

		// Token: 0x06003C8F RID: 15503 RVA: 0x0060CC40 File Offset: 0x0060AE40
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

		// Token: 0x06003C90 RID: 15504 RVA: 0x0060CCEC File Offset: 0x0060AEEC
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

		// Token: 0x06003C91 RID: 15505 RVA: 0x0060D318 File Offset: 0x0060B518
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

		// Token: 0x06003C92 RID: 15506 RVA: 0x0060D548 File Offset: 0x0060B748
		private void CopyButton_OnLeftMouseDown(UIMouseEvent evt, UIElement listeningElement)
		{
			this.CopyInviteInfo();
		}

		// Token: 0x06003C93 RID: 15507 RVA: 0x0060D550 File Offset: 0x0060B750
		private void VisButton_OnLeftMouseDown(UIMouseEvent evt, UIElement listeningElement)
		{
			this.ShowIPs = !this.ShowIPs;
			this.UpdateTextAndResize();
		}

		// Token: 0x06003C94 RID: 15508 RVA: 0x0060D568 File Offset: 0x0060B768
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

		// Token: 0x06003C95 RID: 15509 RVA: 0x0060D6DC File Offset: 0x0060B8DC
		private void _inviteButton_OnLeftClick(UIMouseEvent evt, UIElement listeningElement)
		{
			this.OpenInviteOverlay();
		}

		// Token: 0x06003C96 RID: 15510 RVA: 0x0060D6E4 File Offset: 0x0060B8E4
		private void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BackgroundColor = new Color(73, 94, 171);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x06003C97 RID: 15511 RVA: 0x0060D739 File Offset: 0x0060B939
		private void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BackgroundColor = new Color(63, 82, 151) * 0.7f;
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x06003C98 RID: 15512 RVA: 0x0060D778 File Offset: 0x0060B978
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

		// Token: 0x06003C99 RID: 15513 RVA: 0x0060D8BC File Offset: 0x0060BABC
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

		// Token: 0x06003C9A RID: 15514 RVA: 0x0060DAA5 File Offset: 0x0060BCA5
		private void Click_GoBack(UIMouseEvent evt, UIElement listeningElement)
		{
			this.GoBack();
		}

		// Token: 0x06003C9B RID: 15515 RVA: 0x0060BF14 File Offset: 0x0060A114
		private void GoBack()
		{
			IngameFancyUI.Close(false);
		}

		// Token: 0x06003C9C RID: 15516 RVA: 0x0060DAA5 File Offset: 0x0060BCA5
		public void HandleBackButtonUsage()
		{
			this.GoBack();
		}

		// Token: 0x0400691E RID: 26910
		private UITextPanel<LocalizedText> _inviteButton;

		// Token: 0x0400691F RID: 26911
		private UITextPanel<LocalizedText> _backButton;

		// Token: 0x04006920 RID: 26912
		private UIText _descriptionText;

		// Token: 0x04006921 RID: 26913
		private UIColoredImageButton _copyButton;

		// Token: 0x04006922 RID: 26914
		private UIColoredImageButton _visButton;

		// Token: 0x04006923 RID: 26915
		private UIPanel _worldBacking;

		// Token: 0x04006924 RID: 26916
		private UIImage _worldDivider;

		// Token: 0x04006925 RID: 26917
		private UIText _worldName;

		// Token: 0x04006926 RID: 26918
		private UIElement _worldIcon;

		// Token: 0x04006927 RID: 26919
		private UIPanel _worldModeBacking;

		// Token: 0x04006928 RID: 26920
		private UIPanel _worldSizeBacking;

		// Token: 0x04006929 RID: 26921
		private UIPanel _playerCountBacking;

		// Token: 0x0400692A RID: 26922
		private UIText _worldMode;

		// Token: 0x0400692B RID: 26923
		private UIText _worldSize;

		// Token: 0x0400692C RID: 26924
		private UIText _playerCount;

		// Token: 0x0400692D RID: 26925
		private Asset<Texture2D> _dividerTexture;

		// Token: 0x0400692E RID: 26926
		private Asset<Texture2D> _innerPanelTexture;

		// Token: 0x0400692F RID: 26927
		private string CachedString;

		// Token: 0x04006930 RID: 26928
		public bool ShowIPs = true;

		// Token: 0x04006931 RID: 26929
		public bool DisplayInvite;

		// Token: 0x04006932 RID: 26930
		public bool DisplayHideShow;

		// Token: 0x04006933 RID: 26931
		private UISlicedImage _frame;

		// Token: 0x04006934 RID: 26932
		private static string lastRequest;

		// Token: 0x04006935 RID: 26933
		private static bool lastRequestResult;

		// Token: 0x04006936 RID: 26934
		protected int _glitchFrameCounter;

		// Token: 0x04006937 RID: 26935
		protected int _glitchFrame;

		// Token: 0x04006938 RID: 26936
		protected int _glitchVariation;

		// Token: 0x04006939 RID: 26937
		private bool hasInviteButton = true;

		// Token: 0x0400693A RID: 26938
		private bool hasServerInfo = true;

		// Token: 0x0400693B RID: 26939
		private bool hidePasswords = true;

		// Token: 0x0400693C RID: 26940
		private UIElement _outerContainer;

		// Token: 0x0400693D RID: 26941
		private UIElement _backPanel;

		// Token: 0x0400693E RID: 26942
		private UIElement _container;

		// Token: 0x0400693F RID: 26943
		private UIList _list;

		// Token: 0x04006940 RID: 26944
		private UIScrollbar _scrollBar;

		// Token: 0x04006941 RID: 26945
		private bool _isScrollbarAttached;

		// Token: 0x04006942 RID: 26946
		private const int ShowButtonIndex = 3000;

		// Token: 0x04006943 RID: 26947
		private const int CopyButtonIndex = 3001;

		// Token: 0x04006944 RID: 26948
		private const int BackButtonIndex = 3002;

		// Token: 0x04006945 RID: 26949
		private const int InviteButtonIndex = 3003;
	}
}
