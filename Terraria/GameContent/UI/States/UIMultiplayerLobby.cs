using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Steamworks;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.Map;
using Terraria.Social;
using Terraria.Social.Steam;
using Terraria.UI;
using Terraria.UI.Chat;
using Terraria.UI.Gamepad;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x020007BF RID: 1983
	public class UIMultiplayerLobby : UIState, IHaveBackButtonCommand
	{
		// Token: 0x06003CD7 RID: 15575 RVA: 0x0061084C File Offset: 0x0060EA4C
		private UIMultiplayerLobby.ServerInformation NewServerInformation(string worldName, string hostName, string serverIPText, int port, int players, int maxPlayers, int worldWidth, bool corruption, short gameMode, bool hardMode, bool active, bool favorite, int realID, bool isCrossplay, bool isSkyWorld, string password, ulong existingSession, UIMultiplayerLobby.ServerInformation.EntryType typeId)
		{
			UIMultiplayerLobby.ServerInformation serverInformation = null;
			if (this.avaiableList.Count > 0)
			{
				for (int i = 0; i < this.avaiableList.Count; i++)
				{
					UIMultiplayerLobby.ServerInformation serverInformation2 = this.avaiableList[i];
					if (serverInformation2.IsSame(worldName, hostName, serverIPText, port, players, maxPlayers, worldWidth, corruption, gameMode, hardMode, active, favorite, realID, isCrossplay, isSkyWorld, password, existingSession, typeId))
					{
						this.avaiableList.RemoveAt(i);
						return serverInformation2;
					}
				}
			}
			if (serverInformation == null)
			{
				serverInformation = new UIMultiplayerLobby.ServerInformation();
			}
			serverInformation.Setup(worldName, hostName, serverIPText, port, players, maxPlayers, worldWidth, corruption, gameMode, hardMode, active, favorite, realID, isCrossplay, isSkyWorld, password, existingSession, typeId);
			return serverInformation;
		}

		// Token: 0x06003CD8 RID: 15576 RVA: 0x006108F4 File Offset: 0x0060EAF4
		private UIMultiplayerLobby.ServerInformation NewServerInformation(UIMultiplayerLobby.ServerInformation.EntryType typeId)
		{
			UIMultiplayerLobby.ServerInformation serverInformation = new UIMultiplayerLobby.ServerInformation();
			serverInformation.Setup(typeId);
			return serverInformation;
		}

		// Token: 0x06003CD9 RID: 15577 RVA: 0x00610904 File Offset: 0x0060EB04
		private void AddPlatformFriendGames()
		{
			this.avaiableList.AddRange(this.FriendGames);
			this.FriendGames.Clear();
			if (this.FriendsHeader == null)
			{
				this.FriendsHeader = this.NewServerInformation(UIMultiplayerLobby.ServerInformation.EntryType.FriendHeader);
				this.FriendsSearching = this.NewServerInformation(UIMultiplayerLobby.ServerInformation.EntryType.FriendSearching);
			}
			this.serverList.Add(this.FriendsHeader);
			if (!this.FriendsHeader.Collapsed)
			{
				for (int i = 0; i < ServerAutoFinder.DisplayFriendResults.Count; i++)
				{
					ServerAutoFinder.SearchServerResult searchServerResult = ServerAutoFinder.DisplayFriendResults[i];
					string serverIPText = (searchServerResult.ServerAddress != null) ? searchServerResult.ServerAddress.ToString() : string.Empty;
					int serverPort = searchServerResult.ServerPort;
					UIMultiplayerLobby.ServerInformation serverInformation = this.NewServerInformation(searchServerResult.WorldName, searchServerResult.HostName, serverIPText, serverPort, searchServerResult.NumberOfPlayers, searchServerResult.MaxPlayers, (int)searchServerResult.WorldXSize, searchServerResult.Corruption, searchServerResult.GameMode, searchServerResult.HardMode, true, false, i, true, searchServerResult.SkyWorld, string.Empty, searchServerResult.SourceSession, UIMultiplayerLobby.ServerInformation.EntryType.FriendGame);
					serverInformation.FriendsPlayingCount = searchServerResult.FriendsPlayingCount;
					Array.Copy(searchServerResult.FriendsPlaying, serverInformation.FriendsPlaying, serverInformation.FriendsPlayingCount);
					this.FriendGames.Add(serverInformation);
				}
				if (ServerAutoFinder.DisplayFriendResults.Count == 0)
				{
					this.serverList.Add(this.FriendsSearching);
				}
				this.serverList.AddRange(this.FriendGames);
			}
		}

		// Token: 0x06003CDA RID: 15578 RVA: 0x00610A6C File Offset: 0x0060EC6C
		private void AddLANGames()
		{
			this.avaiableList.AddRange(this.LanGames);
			this.LanGames.Clear();
			if (this.LanHeader == null)
			{
				this.LanHeader = this.NewServerInformation(UIMultiplayerLobby.ServerInformation.EntryType.LANHeader);
				this.LanSearching = this.NewServerInformation(UIMultiplayerLobby.ServerInformation.EntryType.LANSearching);
			}
			this.serverList.Add(this.LanHeader);
			if (!this.LanHeader.Collapsed)
			{
				if (ServerAutoFinder.Results.Count == 0)
				{
					this.serverList.Add(this.LanSearching);
				}
				for (int i = 0; i < ServerAutoFinder.Results.Count; i++)
				{
					ServerAutoFinder.SearchServerResult searchServerResult = ServerAutoFinder.Results[i];
					string serverIPText = searchServerResult.ServerAddress.ToString();
					int serverPort = searchServerResult.ServerPort;
					this.LanGames.Add(this.NewServerInformation(searchServerResult.WorldName, searchServerResult.HostName, serverIPText, serverPort, searchServerResult.NumberOfPlayers, searchServerResult.MaxPlayers, (int)searchServerResult.WorldXSize, searchServerResult.Corruption, searchServerResult.GameMode, searchServerResult.HardMode, true, false, i, true, searchServerResult.SkyWorld, string.Empty, 0UL, UIMultiplayerLobby.ServerInformation.EntryType.LANGame));
				}
				this.serverList.AddRange(this.LanGames);
			}
		}

		// Token: 0x06003CDB RID: 15579 RVA: 0x00610B94 File Offset: 0x0060ED94
		private void AddServerGames()
		{
			this.avaiableList.AddRange(this.ServerGames);
			this.ServerGames.Clear();
			bool flag = false;
			for (int i = 0; i < 10; i++)
			{
				if (!string.IsNullOrEmpty(Main.RecentServer[i].World))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
			if (this.ServerHeader == null)
			{
				this.ServerHeader = this.NewServerInformation(UIMultiplayerLobby.ServerInformation.EntryType.DedicatedHeader);
				this.ServerNoGames = this.NewServerInformation(UIMultiplayerLobby.ServerInformation.EntryType.DedicatedMissing);
			}
			this.serverList.Add(this.ServerHeader);
			if (!this.ServerHeader.Collapsed)
			{
				bool flag2 = false;
				for (int j = 0; j < 10; j++)
				{
					if (!string.IsNullOrEmpty(Main.RecentServer[j].World))
					{
						flag2 = true;
						this.ServerGames.Add(this.NewServerInformation(Main.RecentServer[j].World, Main.RecentServer[j].IP, Main.RecentServer[j].IP, Main.RecentServer[j].Port, 0, 16, Main.RecentServer[j].SizeX, !Main.RecentServer[j].Crimson, Main.RecentServer[j].GameMode, Main.RecentServer[j].HardMode, true, Main.RecentServer[j].Favorite, j, true, Main.RecentServer[j].SkyWorldSeed, Main.RecentServer[j].Password, 0UL, UIMultiplayerLobby.ServerInformation.EntryType.DedicatedGame));
					}
				}
				if (!flag2)
				{
					this.serverList.Add(this.ServerNoGames);
					return;
				}
				this.serverList.AddRange(this.ServerGames);
			}
		}

		// Token: 0x06003CDC RID: 15580 RVA: 0x00610D54 File Offset: 0x0060EF54
		private void RefreshGames()
		{
			this._contentList.Clear();
			this.serverList.Clear();
			ServerAutoFinder.UpdateResults();
			this.AddLANGames();
			if (SocialAPI.Mode == SocialMode.Steam)
			{
				this.AddPlatformFriendGames();
			}
			this.AddServerGames();
			this.serverList.Sort(new Comparison<UIMultiplayerLobby.ServerInformation>(this.SortEntry));
			foreach (UIMultiplayerLobby.ServerInformation serverInformation in this.serverList)
			{
				if (serverInformation.UIListEntry != null)
				{
					foreach (SnapPoint snapPoint in serverInformation.UIListEntry.GetSnapPoints())
					{
						snapPoint.ThisIsAHackThatChangesTheSnapPointsInfo(Vector2.Zero, Vector2.Zero, this._contentList.Count);
					}
					this._contentList.Add(serverInformation.UIListEntry);
				}
			}
			if (this.serverList.Count == 0)
			{
				this._noServerJoinText.SetText(Language.GetText("Crossplay.NoGameToJoin"));
			}
			else
			{
				this._noServerJoinText.SetText(string.Empty);
			}
			this._contentList.Recalculate();
			this.avaiableList.Clear();
		}

		// Token: 0x06003CDD RID: 15581 RVA: 0x00610EA8 File Offset: 0x0060F0A8
		private int SortEntry(UIMultiplayerLobby.ServerInformation a, UIMultiplayerLobby.ServerInformation b)
		{
			int num = a.TypeId.CompareTo(b.TypeId);
			if (num != 0)
			{
				return num;
			}
			if (a.Favorite && !b.Favorite)
			{
				return -1;
			}
			if (!a.Favorite && b.Favorite)
			{
				return 1;
			}
			return a.RealID.CompareTo(b.RealID);
		}

		// Token: 0x06003CDE RID: 15582 RVA: 0x00610F0C File Offset: 0x0060F10C
		public void SetCategory(UIMultiplayerLobby.CatergorySelection newCat)
		{
			this.ClickCategoryOption(null, this._categoryButtons[(int)newCat]);
			if (this._selectedCategory == UIMultiplayerLobby.CatergorySelection.Join)
			{
				UILinkPointNavigator.ChangePoint(3000);
				return;
			}
			UILinkPointNavigator.ChangePoint(3001);
		}

		// Token: 0x06003CDF RID: 15583 RVA: 0x00610F3A File Offset: 0x0060F13A
		public void TryMovingCategory(int direction)
		{
			if (this._selectedCategory == UIMultiplayerLobby.CatergorySelection.Join)
			{
				this.ClickCategoryOption(null, this._categoryButtons[1]);
				UILinkPointNavigator.ChangePoint(3001);
				return;
			}
			this.ClickCategoryOption(null, this._categoryButtons[0]);
			UILinkPointNavigator.ChangePoint(3000);
		}

		// Token: 0x06003CE0 RID: 15584 RVA: 0x00610F78 File Offset: 0x0060F178
		private void AddCategoryOptions(UIElement container, float accumualtedHeight)
		{
			LocalizedText[] array = new LocalizedText[]
			{
				Language.GetText("UI.LobbyCategoryJoin"),
				Language.GetText("UI.LobbyCategoryHost")
			};
			LocalizedText[] array2 = new LocalizedText[2];
			Color[] array3 = new Color[]
			{
				Color.White,
				Color.White
			};
			string[] array4 = new string[]
			{
				"Images/UI/MultiplayerLobby/JoinHeader",
				"Images/UI/MultiplayerLobby/HostHeader"
			};
			GroupOptionButton<UIMultiplayerLobby.CatergorySelection>[] array5 = new GroupOptionButton<UIMultiplayerLobby.CatergorySelection>[2];
			for (int i = 0; i < array5.Length; i++)
			{
				GroupOptionButton<UIMultiplayerLobby.CatergorySelection> groupOptionButton = new GroupOptionButton<UIMultiplayerLobby.CatergorySelection>((UIMultiplayerLobby.CatergorySelection)i, array[i], array2[i], array3[i], array4[i], 1f, 1f, 16f);
				groupOptionButton.IconScale = 0.6875f;
				groupOptionButton.IconOffset = new Vector2(8f, 7f);
				groupOptionButton.Width = StyleDimension.FromPixels(184f);
				groupOptionButton.Height = StyleDimension.FromPixels(38f);
				groupOptionButton.Left = StyleDimension.FromPixelsAndPercent((float)((i == 0) ? -188 : 4), 0.5f);
				groupOptionButton.HAlign = 0f;
				groupOptionButton.Top.Set(accumualtedHeight, 0f);
				groupOptionButton.OnLeftMouseDown += this.ClickCategoryOption;
				groupOptionButton.SetSnapPoint("category", i, null, null);
				container.Append(groupOptionButton);
				array5[i] = groupOptionButton;
			}
			this._categoryButtons = array5;
			GroupOptionButton<UIMultiplayerLobby.CatergorySelection>[] categoryButtons = this._categoryButtons;
			for (int j = 0; j < categoryButtons.Length; j++)
			{
				categoryButtons[j].SetCurrentOption(this._selectedCategory);
			}
			this._helpGlyphLeft = new UIText(PlayerInput.GenerateInputTag_ForCurrentGamemode(false, "HotbarMinus"), 1f, false)
			{
				TextOriginX = 1f,
				Left = StyleDimension.FromPixelsAndPercent(-182f, 0.5f),
				HAlign = 0f,
				Top = new StyleDimension(accumualtedHeight, 0f)
			};
			container.Append(this._helpGlyphLeft);
			this._helpGlyphRight = new UIText(PlayerInput.GenerateInputTag_ForCurrentGamemode(false, "HotbarMinus"), 1f, false)
			{
				TextOriginX = 0f,
				Left = StyleDimension.FromPixelsAndPercent(156f, 0.5f),
				HAlign = 0f,
				Top = new StyleDimension(accumualtedHeight, 0f)
			};
			container.Append(this._helpGlyphRight);
			container.OnUpdate += this.UpdateHelpGlyphs;
			UIHorizontalSeparator element = new UIHorizontalSeparator(2, true)
			{
				Width = StyleDimension.FromPixelsAndPercent(-25f, 1f),
				Top = StyleDimension.FromPixels(accumualtedHeight + 6f + 38f),
				Left = new StyleDimension(-2.5f, 0f),
				VAlign = 0f,
				HAlign = 0.5f,
				Color = Color.Lerp(Color.White, new Color(63, 65, 151, 255), 0.85f) * 0.9f
			};
			container.Append(element);
		}

		// Token: 0x06003CE1 RID: 15585 RVA: 0x0061129C File Offset: 0x0060F49C
		private void ClickCategoryOption(UIMouseEvent evt, UIElement listeningElement)
		{
			GroupOptionButton<UIMultiplayerLobby.CatergorySelection> groupOptionButton = (GroupOptionButton<UIMultiplayerLobby.CatergorySelection>)listeningElement;
			this._selectedCategory = groupOptionButton.OptionValue;
			GroupOptionButton<UIMultiplayerLobby.CatergorySelection>[] categoryButtons = this._categoryButtons;
			for (int i = 0; i < categoryButtons.Length; i++)
			{
				categoryButtons[i].SetCurrentOption(groupOptionButton.OptionValue);
			}
		}

		// Token: 0x06003CE2 RID: 15586 RVA: 0x006112E0 File Offset: 0x0060F4E0
		private void RefreshListDisplay()
		{
			this._contentList.Remove();
			this._worldList.Remove();
			this._newbutton.Remove();
			this._connectButton.Remove();
			this._noServerJoinText.Remove();
			this._visualCategory = this._selectedCategory;
			if (this._selectedCategory == UIMultiplayerLobby.CatergorySelection.Join)
			{
				this._outerContainer.Append(this._connectButton);
				this._containerPanel.Append(this._contentList);
				this._containerPanel.Append(this._noServerJoinText);
				return;
			}
			this._outerContainer.Append(this._newbutton);
			this._containerPanel.Append(this._worldList);
		}

		// Token: 0x06003CE3 RID: 15587 RVA: 0x00611390 File Offset: 0x0060F590
		public override void OnInitialize()
		{
			UIElement uielement = new UIElement();
			uielement.Width.Set(0f, 0.8f);
			uielement.MaxWidth.Set(650f, 0f);
			uielement.Top.Set(220f, 0f);
			uielement.Height.Set(-220f, 1f);
			uielement.HAlign = 0.5f;
			this._outerContainer = uielement;
			UIPanel uipanel = new UIPanel();
			uipanel.Width.Set(0f, 1f);
			uipanel.Height.Set(-110f, 1f);
			uipanel.BackgroundColor = new Color(33, 43, 79) * 0.8f;
			uipanel.SetPadding(0f);
			uielement.Append(uipanel);
			this._containerPanel = uipanel;
			this.AddCategoryOptions(uipanel, 20f);
			this._contentList = new UIList();
			this._contentList.Width.Set(0f, 1f);
			this._contentList.Height.Set(-74f, 1f);
			this._contentList.Top.Set(72f, 0f);
			this._contentList.ListPadding = 5f;
			this._contentList.ManualSortMethod = delegate(List<UIElement> elements)
			{
			};
			uipanel.Append(this._contentList);
			this._noServerJoinText = new UIText(Language.GetText("Crossplay.NoGameToJoin"), 1f, false);
			this._noServerJoinText.VAlign = 1f;
			this._noServerJoinText.HAlign = 0.5f;
			this._noServerJoinText.TextOriginY = 1f;
			this._noServerJoinText.Left.Set(0f, 0f);
			this._noServerJoinText.Top.Set(-12f, 0f);
			this._noServerJoinText.IgnoresMouseInteraction = true;
			this._worldList = new UIList();
			this._worldList.Width.Set(-24f, 1f);
			this._worldList.Height.Set(-74f, 1f);
			this._worldList.Top.Set(72f, 0f);
			this._worldList.Left.Set(12f, 0f);
			this._worldList.ListPadding = 5f;
			this._scrollbar = new UIScrollbar(UIScrollbar.ColorTheme.Blue);
			this._scrollbar.SetView(100f, 1000f);
			this._scrollbar.Height.Set(-84f, 1f);
			this._scrollbar.HAlign = 1f;
			this._scrollbar.Left = new StyleDimension(-6f, 0f);
			this._scrollbar.Top.Set(76f, 0f);
			this._contentList.SetScrollbar(this._scrollbar);
			this._scrollbar2 = new UIScrollbar(UIScrollbar.ColorTheme.Blue);
			this._scrollbar2.SetView(100f, 1000f);
			this._scrollbar2.Height.Set(-84f, 1f);
			this._scrollbar2.HAlign = 1f;
			this._scrollbar2.Left = new StyleDimension(-6f, 0f);
			this._scrollbar2.Top.Set(76f, 0f);
			this._worldList.SetScrollbar(this._scrollbar2);
			UITextPanel<LocalizedText> uitextPanel = new UITextPanel<LocalizedText>(Lang.menu[13], 0.8f, true);
			uitextPanel.HAlign = 0.5f;
			uitextPanel.Top.Set(-40f, 0f);
			uitextPanel.SetPadding(15f);
			uitextPanel.BackgroundColor = new Color(73, 94, 171);
			uielement.Append(uitextPanel);
			UITextPanel<LocalizedText> uitextPanel2 = new UITextPanel<LocalizedText>(Language.GetText("UI.Back"), 0.7f, true);
			uitextPanel2.Width.Set(-10f, 0.5f);
			uitextPanel2.Height.Set(50f, 0f);
			uitextPanel2.VAlign = 1f;
			uitextPanel2.HAlign = 0f;
			uitextPanel2.Top.Set(-45f, 0f);
			uitextPanel2.OnMouseOver += this.FadedMouseOver;
			uitextPanel2.OnMouseOut += this.FadedMouseOut;
			uitextPanel2.OnLeftClick += this.GoBackClick;
			uielement.Append(uitextPanel2);
			this._backPanel = uitextPanel2;
			this._connectButton = new UITextPanel<LocalizedText>(Language.GetText("UI.Connect"), 0.7f, true);
			this._connectButton.CopyStyle(uitextPanel2);
			this._connectButton.HAlign = 1f;
			this._connectButton.OnMouseOver += this.FadedMouseOver;
			this._connectButton.OnMouseOut += this.FadedMouseOut;
			this._connectButton.OnLeftClick += this.ConnectClick;
			uielement.Append(this._connectButton);
			this._newbutton = new UITextPanel<LocalizedText>(Language.GetText("UI.New"), 0.7f, true);
			this._newbutton.CopyStyle(uitextPanel2);
			this._newbutton.HAlign = 1f;
			this._newbutton.OnMouseOver += this.FadedMouseOver;
			this._newbutton.OnMouseOut += this.FadedMouseOut;
			this._newbutton.OnLeftClick += this.NewWorldClick;
			base.Append(uielement);
		}

		// Token: 0x06003CE4 RID: 15588 RVA: 0x0061195A File Offset: 0x0060FB5A
		private void ConnectClick(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.getIP = string.Empty;
			Main.getPort = "7777";
			Netplay.ServerPassword = string.Empty;
			Main.OpenMPConnect();
		}

		// Token: 0x06003CE5 RID: 15589 RVA: 0x00611994 File Offset: 0x0060FB94
		private void NewWorldClick(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.newWorldName = Lang.gen[57].Value + " " + (Main.WorldList.Count + 1);
			Main.menuMode = 888;
			Main.MenuUI.SetState(new UIWorldCreation());
		}

		// Token: 0x06003CE6 RID: 15590 RVA: 0x006119FC File Offset: 0x0060FBFC
		public void HandleBackButtonUsage()
		{
			this.GoBackClick(null, null);
		}

		// Token: 0x06003CE7 RID: 15591 RVA: 0x00611A06 File Offset: 0x0060FC06
		private void GoBackClick(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			Main.LoadPlayers();
			Main.menuMultiplayer = true;
			Main.ClearPendingPlayerSelectCallbacks();
			Main._pendingCharacterSelect = new Action(Main.OpenMPLobbyUI_SetJoinPage);
			Main.menuMode = 1;
		}

		// Token: 0x06003CE8 RID: 15592 RVA: 0x00611A44 File Offset: 0x0060FC44
		private void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BackgroundColor = new Color(73, 94, 171);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x06003CE9 RID: 15593 RVA: 0x0060D739 File Offset: 0x0060B939
		private void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BackgroundColor = new Color(63, 82, 151) * 0.7f;
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x06003CEA RID: 15594 RVA: 0x00611A9C File Offset: 0x0060FC9C
		public override void PreUpdate()
		{
			base.PreUpdate();
			this.RefreshListDisplay();
			UIMultiplayerLobby._frame++;
			if (this._selectedCategory == UIMultiplayerLobby.CatergorySelection.Join)
			{
				this.RefreshGames();
			}
			if (this._scrollbar != null)
			{
				bool flag = this._scrollbar.CanScroll && this._selectedCategory == UIMultiplayerLobby.CatergorySelection.Join;
				if (this._isScrollbarAttached && !flag)
				{
					this._containerPanel.RemoveChild(this._scrollbar);
					this._isScrollbarAttached = false;
					this._contentList.Width.Set(0f, 1f);
				}
				else if (!this._isScrollbarAttached && flag)
				{
					this._containerPanel.Append(this._scrollbar);
					this._isScrollbarAttached = true;
					this._contentList.Width.Set(-25f, 1f);
				}
			}
			if (this._scrollbar2 != null)
			{
				bool flag2 = this._scrollbar2.CanScroll && this._selectedCategory == UIMultiplayerLobby.CatergorySelection.Host;
				if (this._isScrollbarAttached2 && !flag2)
				{
					this._containerPanel.RemoveChild(this._scrollbar2);
					this._isScrollbarAttached2 = false;
					this._worldList.Width.Set(-24f, 1f);
					return;
				}
				if (!this._isScrollbarAttached2 && flag2)
				{
					this._containerPanel.Append(this._scrollbar2);
					this._isScrollbarAttached2 = true;
					this._worldList.Width.Set(-49f, 1f);
				}
			}
		}

		// Token: 0x06003CEB RID: 15595 RVA: 0x00611C14 File Offset: 0x0060FE14
		public override void Draw(SpriteBatch spriteBatch)
		{
			base.Draw(spriteBatch);
			this.SetupGamepadPoints(spriteBatch);
		}

		// Token: 0x06003CEC RID: 15596 RVA: 0x00611C24 File Offset: 0x0060FE24
		public override void OnActivate()
		{
			ServerAutoFinder.StartSearching();
			Main.LoadWorlds();
			this.UpdateWorldsList();
			if (PlayerInput.UsingGamepadUI)
			{
				UILinkPointNavigator.ChangePoint(3000);
			}
		}

		// Token: 0x06003CED RID: 15597 RVA: 0x00611C48 File Offset: 0x0060FE48
		private void UpdateWorldsList()
		{
			this._worldList.Clear();
			IEnumerable<WorldFileData> enumerable = Main.WorldList.OrderByDescending(new Func<WorldFileData, bool>(UIMultiplayerLobby.CanWorldBeJoinedByActivePlayer)).ThenByDescending(new Func<WorldFileData, bool>(UIMultiplayerLobby.IsNewlyGenerated)).ThenByDescending((WorldFileData x) => x.IsFavorite).ThenByDescending(new Func<WorldFileData, bool>(UIMultiplayerLobby.HasWorldBeenPlayedByActivePlayer)).ThenByDescending((WorldFileData x) => x.LastPlayed).ThenBy((WorldFileData x) => x.Name).ThenBy((WorldFileData x) => x.GetFileName(true));
			int num = 0;
			foreach (WorldFileData worldFileData in enumerable)
			{
				this._worldList.Add(new UIWorldListItem(worldFileData, num++, UIMultiplayerLobby.CanWorldBeJoinedByActivePlayer(worldFileData), UIMultiplayerLobby.HasWorldBeenPlayedByActivePlayer(worldFileData), UIMultiplayerLobby.IsNewlyGenerated(worldFileData)));
			}
		}

		// Token: 0x06003CEE RID: 15598 RVA: 0x00611D88 File Offset: 0x0060FF88
		private static bool IsNewlyGenerated(WorldFileData file)
		{
			return UIWorldSelect.NewlyGeneratedWorld != null && file.Path == UIWorldSelect.NewlyGeneratedWorld.Path && file.IsCloudSave == UIWorldSelect.NewlyGeneratedWorld.IsCloudSave;
		}

		// Token: 0x06003CEF RID: 15599 RVA: 0x00611DBC File Offset: 0x0060FFBC
		private static bool CanWorldBeJoinedByActivePlayer(WorldFileData file)
		{
			bool flag = Main.ActivePlayerFileData.Player.difficulty == 3;
			bool flag2 = file.GameMode == 3;
			return flag == flag2;
		}

		// Token: 0x06003CF0 RID: 15600 RVA: 0x00611DE8 File Offset: 0x0060FFE8
		private static bool HasWorldBeenPlayedByActivePlayer(WorldFileData file)
		{
			string text;
			return WorldMap.TryGetMapPath(Main.ActivePlayerFileData, file, out text);
		}

		// Token: 0x06003CF1 RID: 15601 RVA: 0x00611E04 File Offset: 0x00610004
		private void UpdateHelpGlyphs(UIElement element)
		{
			string text = "";
			string text2 = "";
			if (PlayerInput.UsingGamepad)
			{
				text = PlayerInput.GenerateInputTag_ForCurrentGamemode(false, "HotbarMinus");
				text2 = PlayerInput.GenerateInputTag_ForCurrentGamemode(false, "HotbarPlus");
			}
			this._helpGlyphLeft.SetText(text);
			this._helpGlyphRight.SetText(text2);
		}

		// Token: 0x06003CF2 RID: 15602 RVA: 0x00611E54 File Offset: 0x00610054
		private void SetupGamepadPoints(SpriteBatch spriteBatch)
		{
			UILinkPointNavigator.Shortcuts.BackButtonCommand = 7;
			int num;
			if (this._selectedCategory == UIMultiplayerLobby.CatergorySelection.Join)
			{
				UILinkPointNavigator.SetPosition(3003, this._connectButton.GetInnerDimensions().ToRectangle().Center.ToVector2());
				num = 3000;
			}
			else
			{
				UILinkPointNavigator.SetPosition(3003, this._newbutton.GetInnerDimensions().ToRectangle().Center.ToVector2());
				num = 3001;
			}
			UILinkPointNavigator.SetPosition(3002, this._backPanel.GetDimensions().ToRectangle().Center.ToVector2());
			UILinkPointNavigator.SetPosition(3000, this._categoryButtons[0].GetDimensions().ToRectangle().Center.ToVector2());
			UILinkPointNavigator.SetPosition(3001, this._categoryButtons[1].GetDimensions().ToRectangle().Center.ToVector2());
			float scaleFactor = 1f / Main.UIScale;
			Rectangle clippingRectangle = this._containerPanel.GetClippingRectangle(spriteBatch);
			Vector2 minimum = clippingRectangle.TopLeft() * scaleFactor;
			Vector2 maximum = clippingRectangle.BottomRight() * scaleFactor;
			List<SnapPoint> snapPoints = this._outerContainer.GetSnapPoints();
			for (int i = 0; i < snapPoints.Count; i++)
			{
				if (!snapPoints[i].Position.Between(minimum, maximum))
				{
					snapPoints.Remove(snapPoints[i]);
					i--;
				}
			}
			int num2 = (this._visualCategory == UIMultiplayerLobby.CatergorySelection.Join) ? this.serverList.Count : this._worldList.Count;
			SnapPoint[,] array = new SnapPoint[num2, 6];
			foreach (SnapPoint snapPoint in from a in snapPoints
			where a.Name == "Play"
			select a)
			{
				array[snapPoint.Id, 0] = snapPoint;
			}
			foreach (SnapPoint snapPoint2 in from a in snapPoints
			where a.Name == "Favorite"
			select a)
			{
				array[snapPoint2.Id, 1] = snapPoint2;
			}
			foreach (SnapPoint snapPoint3 in from a in snapPoints
			where a.Name == "Cloud"
			select a)
			{
				array[snapPoint3.Id, 2] = snapPoint3;
			}
			foreach (SnapPoint snapPoint4 in from a in snapPoints
			where a.Name == "Seed"
			select a)
			{
				array[snapPoint4.Id, 3] = snapPoint4;
			}
			foreach (SnapPoint snapPoint5 in from a in snapPoints
			where a.Name == "Rename"
			select a)
			{
				array[snapPoint5.Id, 4] = snapPoint5;
			}
			foreach (SnapPoint snapPoint6 in from a in snapPoints
			where a.Name == "Delete"
			select a)
			{
				array[snapPoint6.Id, 5] = snapPoint6;
			}
			int num3 = int.MaxValue;
			int num4 = -1;
			for (int j = 0; j < num2; j++)
			{
				if (array[j, 0] != null)
				{
					num3 = Math.Min(num3, j);
					num4 = Math.Max(num4, j + 1);
				}
			}
			for (int k = num3; k < num4; k++)
			{
				int num5 = k - num3;
				int num6 = num5 * 6 + 3004;
				int num7 = num5 - 1;
				int num8 = num5 + 1;
				if (this._visualCategory == UIMultiplayerLobby.CatergorySelection.Join && num7 >= 0 && (this.serverList[num7].TypeId == UIMultiplayerLobby.ServerInformation.EntryType.LANSearching || this.serverList[num7].TypeId == UIMultiplayerLobby.ServerInformation.EntryType.FriendSearching))
				{
					num7--;
				}
				if (this._visualCategory == UIMultiplayerLobby.CatergorySelection.Join && num8 < num4 && (this.serverList[num8].TypeId == UIMultiplayerLobby.ServerInformation.EntryType.LANSearching || this.serverList[num8].TypeId == UIMultiplayerLobby.ServerInformation.EntryType.FriendSearching))
				{
					num8++;
				}
				int num9 = (num5 == 0) ? num : (num7 * 6 + 3004);
				int num10 = (num8 >= num4) ? 3003 : (num8 * 6 + 3004);
				int left = -3;
				for (int l = 0; l < 6; l++)
				{
					if (array[k, l] != null)
					{
						UILinkPointNavigator.SetPosition(num6 + l, array[k, l].Position);
						int right = -4;
						for (int m = l + 1; m < 6; m++)
						{
							if (array[k, m] != null)
							{
								right = num6 + m;
								break;
							}
						}
						int num11 = num9;
						int num12 = num10;
						if (k > 0 && array[k - 1, l] != null)
						{
							num11 += l;
						}
						if (k < num4 - 1 && array[k + 1, l] != null)
						{
							num12 += l;
						}
						UILinkPointNavigator.Points[num6 + l].SetLinks(left, right, num11, num12);
						left = num6 + l;
					}
				}
			}
			if (UILinkPointNavigator.CurrentPoint >= 3004)
			{
				if (num3 > -1)
				{
					int num13 = (UILinkPointNavigator.CurrentPoint - 3004) / 6 + num3;
					int num14 = (UILinkPointNavigator.CurrentPoint - 3004) % 6;
					int num15 = num13;
					int num16 = num14;
					if (num15 < num3)
					{
						num15 = num3;
					}
					else if (num15 >= num4)
					{
						num15 = num4 - 1;
					}
					while (num16 > 0 && array[num15, num16] == null)
					{
						num16--;
					}
					if (num15 != num13 || num14 != num16)
					{
						UILinkPointNavigator.ChangePoint(3004 + (num15 - num3) * 6 + num16);
					}
				}
				else
				{
					UILinkPointNavigator.ChangePoint(3003);
				}
			}
			UILinkPointNavigator.Points[3002].SetLinks(-3, 3003, (num2 > 0) ? (3004 + (num4 - 1 - num3) * 6) : num, -2);
			UILinkPointNavigator.Points[3003].SetLinks(3002, -4, (num2 > 0) ? (3004 + (num4 - 1 - num3) * 6) : num, -2);
			UILinkPointNavigator.Points[3000].SetLinks(-3, 3001, -1, (num2 > 0) ? 3004 : 3003);
			UILinkPointNavigator.Points[3001].SetLinks(3000, -4, -1, (num2 > 0) ? 3004 : 3003);
		}

		// Token: 0x06003CF3 RID: 15603 RVA: 0x006125E0 File Offset: 0x006107E0
		public override void OnDeactivate()
		{
			ServerAutoFinder.StopSearching();
			base.OnDeactivate();
			UIWorldSelect.NewlyGeneratedWorld = null;
		}

		// Token: 0x0400697F RID: 27007
		private UIMultiplayerLobby.ServerInformation FriendsHeader;

		// Token: 0x04006980 RID: 27008
		private UIMultiplayerLobby.ServerInformation FriendsSearching;

		// Token: 0x04006981 RID: 27009
		private UIMultiplayerLobby.ServerInformation LanHeader;

		// Token: 0x04006982 RID: 27010
		private UIMultiplayerLobby.ServerInformation LanSearching;

		// Token: 0x04006983 RID: 27011
		private UIMultiplayerLobby.ServerInformation ServerHeader;

		// Token: 0x04006984 RID: 27012
		private UIMultiplayerLobby.ServerInformation ServerNoGames;

		// Token: 0x04006985 RID: 27013
		private List<UIMultiplayerLobby.ServerInformation> FriendGames = new List<UIMultiplayerLobby.ServerInformation>();

		// Token: 0x04006986 RID: 27014
		private List<UIMultiplayerLobby.ServerInformation> LanGames = new List<UIMultiplayerLobby.ServerInformation>();

		// Token: 0x04006987 RID: 27015
		private List<UIMultiplayerLobby.ServerInformation> ServerGames = new List<UIMultiplayerLobby.ServerInformation>();

		// Token: 0x04006988 RID: 27016
		private static int _frame;

		// Token: 0x04006989 RID: 27017
		public List<UIMultiplayerLobby.ServerInformation> avaiableList = new List<UIMultiplayerLobby.ServerInformation>();

		// Token: 0x0400698A RID: 27018
		public List<UIMultiplayerLobby.ServerInformation> serverList = new List<UIMultiplayerLobby.ServerInformation>();

		// Token: 0x0400698B RID: 27019
		private UIText _noServerJoinText;

		// Token: 0x0400698C RID: 27020
		private UIList _worldList;

		// Token: 0x0400698D RID: 27021
		private UIList _contentList;

		// Token: 0x0400698E RID: 27022
		private UITextPanel<LocalizedText> _backPanel;

		// Token: 0x0400698F RID: 27023
		private UIPanel _containerPanel;

		// Token: 0x04006990 RID: 27024
		private UIScrollbar _scrollbar;

		// Token: 0x04006991 RID: 27025
		private UIElement _outerContainer;

		// Token: 0x04006992 RID: 27026
		private bool _isScrollbarAttached;

		// Token: 0x04006993 RID: 27027
		private UIScrollbar _scrollbar2;

		// Token: 0x04006994 RID: 27028
		private bool _isScrollbarAttached2;

		// Token: 0x04006995 RID: 27029
		private GroupOptionButton<UIMultiplayerLobby.CatergorySelection>[] _categoryButtons;

		// Token: 0x04006996 RID: 27030
		private UIMultiplayerLobby.CatergorySelection _selectedCategory;

		// Token: 0x04006997 RID: 27031
		private UIMultiplayerLobby.CatergorySelection _visualCategory;

		// Token: 0x04006998 RID: 27032
		private UIText _helpGlyphLeft;

		// Token: 0x04006999 RID: 27033
		private UIText _helpGlyphRight;

		// Token: 0x0400699A RID: 27034
		private UITextPanel<LocalizedText> _connectButton;

		// Token: 0x0400699B RID: 27035
		private UITextPanel<LocalizedText> _newbutton;

		// Token: 0x0400699C RID: 27036
		private const int NewButtonIndex = 3003;

		// Token: 0x0400699D RID: 27037
		private const int BackButtonIndex = 3002;

		// Token: 0x0400699E RID: 27038
		private const int JoinButtonIndex = 3000;

		// Token: 0x0400699F RID: 27039
		private const int HostButtonIndex = 3001;

		// Token: 0x040069A0 RID: 27040
		private const int ListStartIndex = 3004;

		// Token: 0x020007C0 RID: 1984
		public class UIServerHeader : UIPanel
		{
			// Token: 0x06003CF5 RID: 15605 RVA: 0x00612634 File Offset: 0x00610834
			public UIServerHeader(UIMultiplayerLobby.ServerInformation data) : base(null, null, 4, 28)
			{
				this._data = data;
				this.packButtons = Main.Assets.Request<Texture2D>("Images/UI/TexturePackButtons", 1);
				this._collapseIcon = new UIImage(this.packButtons);
				this._collapseIcon.ImageScale = 0.6875f;
				this._collapseIcon.Frame = new Rectangle?(this.packButtons.Value.Frame(2, 2, 1, 0, 0, 0));
				this._collapseIcon.Left = new StyleDimension(6f, 0f);
				this._collapseIcon.Top = new StyleDimension(0f, 0f);
				this._collapseIcon.IgnoresMouseInteraction = true;
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/TexturePackButtonsOutline", 1);
				this._collapseIconOutline = new UIImage(asset);
				this._collapseIconOutline.ImageScale = 0.6875f;
				this._collapseIconOutline.Frame = new Rectangle?(asset.Value.Frame(2, 2, 1, 0, 0, 0));
				this._collapseIconOutline.Left = new StyleDimension(6f, 0f);
				this._collapseIconOutline.Top = new StyleDimension(0f, 0f);
				this._collapseIconOutline.IgnoresMouseInteraction = true;
				this._collapseIconOutline.Color = new Color(0, 0, 0, 0);
				this.InitializeAppearance();
				base.Append(this._collapseIcon);
				base.Append(this._collapseIconOutline);
			}

			// Token: 0x06003CF6 RID: 15606 RVA: 0x006127BC File Offset: 0x006109BC
			private void InitializeAppearance()
			{
				this.Height.Set(38f, 0f);
				this.Width.Set(0f, 1f);
				base.SetPadding(0f);
				this.SetColorsToNotHovered();
				base.SetSnapPoint("Play", 0, null, null);
			}

			// Token: 0x06003CF7 RID: 15607 RVA: 0x00612824 File Offset: 0x00610A24
			private void SetColorsToHovered()
			{
				this.BackgroundColor = new Color(73, 94, 171);
				this.BorderColor = new Color(89, 116, 213);
				this.TextColor = new Color(255, 240, 20);
				this._collapseIconOutline.Color = new Color(255, 240, 20);
			}

			// Token: 0x06003CF8 RID: 15608 RVA: 0x0061288C File Offset: 0x00610A8C
			private void SetColorsToNotHovered()
			{
				this.BackgroundColor = new Color(63, 82, 151) * 0.7f;
				this.BorderColor = new Color(89, 116, 213) * 0.7f;
				this.TextColor = Color.White;
				this._collapseIconOutline.Color = new Color(0, 0, 0, 0);
			}

			// Token: 0x06003CF9 RID: 15609 RVA: 0x006128F4 File Offset: 0x00610AF4
			public override void MouseOver(UIMouseEvent evt)
			{
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				base.MouseOver(evt);
				this.SetColorsToHovered();
			}

			// Token: 0x06003CFA RID: 15610 RVA: 0x00612918 File Offset: 0x00610B18
			public override void MouseOut(UIMouseEvent evt)
			{
				base.MouseOut(evt);
				this.SetColorsToNotHovered();
			}

			// Token: 0x06003CFB RID: 15611 RVA: 0x00612927 File Offset: 0x00610B27
			public override void LeftClick(UIMouseEvent evt)
			{
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				base.LeftClick(evt);
				this._data.Collapsed = !this._data.Collapsed;
			}

			// Token: 0x06003CFC RID: 15612 RVA: 0x00612960 File Offset: 0x00610B60
			protected override void DrawSelf(SpriteBatch spriteBatch)
			{
				if (this._data.Collapsed)
				{
					this._collapseIcon.Frame = new Rectangle?(this.packButtons.Value.Frame(2, 2, 1, 1, 0, 0));
					this._collapseIconOutline.Frame = new Rectangle?(this.packButtons.Value.Frame(2, 2, 1, 1, 0, 0));
				}
				else
				{
					Rectangle value = this.packButtons.Value.Frame(2, 2, 1, 0, 0, 0);
					value.Height--;
					this._collapseIcon.Frame = new Rectangle?(value);
					this._collapseIconOutline.Frame = new Rectangle?(value);
				}
				base.DrawSelf(spriteBatch);
				CalculatedStyle innerDimensions = base.GetInnerDimensions();
				CalculatedStyle innerDimensions2 = this._collapseIcon.GetInnerDimensions();
				string text = string.Empty;
				if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.DedicatedHeader)
				{
					text = Language.GetTextValue("UI.ServerHeaderDedicated");
				}
				else if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.FriendHeader)
				{
					text = Language.GetTextValue("UI.ServerHeaderFriends");
				}
				else if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.LANHeader)
				{
					text = Language.GetTextValue("UI.ServerHeaderLAN");
				}
				if (this._data.Collapsed)
				{
					int num = 0;
					if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.DedicatedHeader)
					{
						for (int i = 0; i < 10; i++)
						{
							if (!string.IsNullOrEmpty(Main.RecentServer[i].World))
							{
								num++;
							}
						}
					}
					else if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.LANHeader)
					{
						num = ServerAutoFinder.Results.Count;
					}
					else if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.FriendHeader)
					{
						num = ServerAutoFinder.DisplayFriendResults.Count;
					}
					if (num > 0)
					{
						text += string.Format(" ({0})", num);
					}
				}
				Utils.DrawBorderString(spriteBatch, text, new Vector2(innerDimensions2.X + innerDimensions2.Width / 2f + 4f, innerDimensions.Y + 10f), this.TextColor, 1f, 0f, 0f, -1);
			}

			// Token: 0x040069A1 RID: 27041
			private UIMultiplayerLobby.ServerInformation _data;

			// Token: 0x040069A2 RID: 27042
			private UIImage _collapseIcon;

			// Token: 0x040069A3 RID: 27043
			private UIImage _collapseIconOutline;

			// Token: 0x040069A4 RID: 27044
			private Asset<Texture2D> packButtons;

			// Token: 0x040069A5 RID: 27045
			private Color TextColor = Color.White;
		}

		// Token: 0x020007C1 RID: 1985
		public class UIServerSearching : UIPanel
		{
			// Token: 0x06003CFD RID: 15613 RVA: 0x00612B68 File Offset: 0x00610D68
			public UIServerSearching(UIMultiplayerLobby.ServerInformation data) : base(Main.Assets.Request<Texture2D>("Images/UI/MultiplayerLobby/HeaderBacking", 1), null, 4, 28)
			{
				this._data = data;
				this.InitializeAppearance();
			}

			// Token: 0x06003CFE RID: 15614 RVA: 0x00612B94 File Offset: 0x00610D94
			private void InitializeAppearance()
			{
				this.Height.Set(96f, 0f);
				this.Width.Set(0f, 1f);
				base.SetPadding(0f);
				this.BackgroundColor = new Color(0, 0, 0);
				this.BorderColor = new Color(0, 0, 0);
				base.SetSnapPoint("Play", 0, null, null);
			}

			// Token: 0x06003CFF RID: 15615 RVA: 0x00612C10 File Offset: 0x00610E10
			protected override void DrawSelf(SpriteBatch spriteBatch)
			{
				CalculatedStyle innerDimensions = base.GetInnerDimensions();
				string text = string.Empty;
				if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.FriendSearching)
				{
					text = Language.GetTextValue("UI.SearchingFriends");
				}
				else if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.LANSearching)
				{
					if (ServerAutoFinder.Stage == ServerAutoFinder.ServerAutoFinderStage.SettingUp)
					{
						text = Language.GetTextValue("UI.LANOccupied");
					}
					else
					{
						text = Language.GetTextValue("UI.SearchingLAN");
					}
				}
				else if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.DedicatedMissing)
				{
					text = Language.GetTextValue("UI.DedicatedMissing");
				}
				int num = 3;
				int num2 = 19;
				int num3 = UIMultiplayerLobby._frame % (num * num2) / num;
				Texture2D value = TextureAssets.LoadingSunflower.Value;
				Rectangle rectangle = value.Frame(1, num2, 0, (num3 + 10) % num2, 0, 0);
				float num4 = 0.5f;
				float num5 = FontAssets.MouseText.Value.MeasureString(text).X;
				float num6 = 0f;
				if (this._data.TypeId != UIMultiplayerLobby.ServerInformation.EntryType.DedicatedMissing)
				{
					num6 = (float)rectangle.Width * num4 + 4f;
					num5 += num6;
				}
				float num7 = innerDimensions.X + innerDimensions.Width / 2f;
				float num8 = num5 / 2f;
				Vector2 zero = Vector2.Zero;
				if (this._data.TypeId != UIMultiplayerLobby.ServerInformation.EntryType.DedicatedMissing)
				{
					Utils.DrawBorderString(spriteBatch, text, new Vector2(num7 - num8 + num6, innerDimensions.Y + innerDimensions.Height / 2f - 10f), Color.White, 1f, 0f, 0f, -1);
				}
				spriteBatch.Draw(value, new Vector2(num7 - num8, innerDimensions.Y + innerDimensions.Height / 2f - 14f), new Rectangle?(rectangle), Color.White, 0f, zero, num4, SpriteEffects.None, 0f);
			}

			// Token: 0x040069A6 RID: 27046
			private UIMultiplayerLobby.ServerInformation _data;
		}

		// Token: 0x020007C2 RID: 1986
		public class UIServerEntry : UIPanel
		{
			// Token: 0x170004B4 RID: 1204
			// (get) Token: 0x06003D00 RID: 15616 RVA: 0x00612DCD File Offset: 0x00610FCD
			public bool IsFavorite
			{
				get
				{
					return this._data.Favorite;
				}
			}

			// Token: 0x06003D01 RID: 15617 RVA: 0x00612DDC File Offset: 0x00610FDC
			public static Asset<Texture2D> GetSeedIcon(bool hardMode, bool corruption, bool skyblock, string seed = "")
			{
				string text;
				if (skyblock)
				{
					text = "Images/UI/IconSkyblock";
				}
				else
				{
					text = "Images/UI/Icon" + (hardMode ? "Hallow" : "") + (corruption ? "Corruption" : "Crimson") + seed;
				}
				return Main.Assets.Request<Texture2D>(text, 1);
			}

			// Token: 0x06003D02 RID: 15618 RVA: 0x00612E2A File Offset: 0x0061102A
			private UIImage GetFriendButtonIcon(int index)
			{
				if (index == 0)
				{
					return this._friend1Image;
				}
				if (index == 1)
				{
					return this._friend2Image;
				}
				if (index == 2)
				{
					return this._friend3Image;
				}
				if (index == 3)
				{
					return this._friend4Image;
				}
				return null;
			}

			// Token: 0x06003D03 RID: 15619 RVA: 0x00612E58 File Offset: 0x00611058
			private UIImageButton GetFriendButton(int index)
			{
				if (index == 0)
				{
					return this._friend1;
				}
				if (index == 1)
				{
					return this._friend2;
				}
				if (index == 2)
				{
					return this._friend3;
				}
				if (index == 3)
				{
					return this._friend4;
				}
				return null;
			}

			// Token: 0x06003D04 RID: 15620 RVA: 0x00612E88 File Offset: 0x00611088
			public void UpdateFriends()
			{
				int num = Math.Min(this._data.FriendsPlayingCount, 4);
				if (this.activeFriendCount != num)
				{
					if (num > this.activeFriendCount)
					{
						for (int i = this.activeFriendCount; i < num; i++)
						{
							base.Append(this.GetFriendButton(i));
						}
					}
					else
					{
						for (int j = this.activeFriendCount - 1; j > num; j--)
						{
							this.GetFriendButton(j).Remove();
						}
					}
					this.activeFriendCount = num;
					this._buttonLabel.Left.Set((float)(32 + 24 * num), 0f);
				}
				for (int k = 0; k < num; k++)
				{
					UIImage friendButtonIcon = this.GetFriendButtonIcon(k);
					friendButtonIcon.Color = Color.White * (this.GetFriendButton(k).IsMouseHovering ? 1f : 0.4f);
					friendButtonIcon.SetImage(ServerAutoFinder.GetFriendData(this._data.FriendsPlaying[k]).Image);
				}
			}

			// Token: 0x06003D05 RID: 15621 RVA: 0x00612F7C File Offset: 0x0061117C
			public UIServerEntry(UIMultiplayerLobby.ServerInformation data)
			{
				this._data = data;
				this.LoadTextures();
				this.InitializeAppearance();
				if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.DedicatedGame && this._data.WorldWidth == 0)
				{
					this._worldIcon = new UIImage(Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/Seed_Secret", 1));
					base.Append(new UIImage(Main.Assets.Request<Texture2D>("Images/UI/PlayerBackground", 1))
					{
						ScaleToFit = true,
						Width = new StyleDimension(60f, 0f),
						Height = new StyleDimension(58f, 0f),
						Left = new StyleDimension(4f, 0f),
						IgnoresMouseInteraction = true
					});
				}
				else
				{
					this._worldIcon = new UIImage(UIMultiplayerLobby.UIServerEntry.GetSeedIcon(this._data.IsHardMode, this._data.HasCorruption, this._data.SkyblockWorld, ""));
				}
				this._worldIcon.Left = new StyleDimension(4f, 0f);
				this._worldIcon.OnLeftDoubleClick += this.PlayGame;
				base.Append(this._worldIcon);
				float num = 4f;
				UIImageButton uiimageButton = new UIImageButton(this._buttonPlayTexture, null);
				uiimageButton.VAlign = 1f;
				uiimageButton.Left.Set(num, 0f);
				uiimageButton.OnLeftClick += this.PlayGame;
				base.OnLeftDoubleClick += this.PlayGame;
				uiimageButton.OnMouseOver += this.PlayMouseOver;
				uiimageButton.OnMouseOut += this.ButtonMouseOut;
				uiimageButton.SetSnapPoint("Play", 0, null, null);
				base.Append(uiimageButton);
				num += 24f;
				if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.DedicatedGame)
				{
					this._favoriteButton = new UIImageButton(this._data.Favorite ? this._buttonFavoriteActiveTexture : this._buttonFavoriteInactiveTexture, null);
					this._favoriteButton.VAlign = 1f;
					this._favoriteButton.Left.Set(num, 0f);
					this._favoriteButton.OnLeftClick += this.FavoriteButtonClick;
					this._favoriteButton.OnMouseOver += this.FavoriteMouseOver;
					this._favoriteButton.OnMouseOut += this.ButtonMouseOut;
					this._favoriteButton.SetVisibility(1f, this._data.Favorite ? 0.8f : 0.4f);
					this._favoriteButton.SetSnapPoint("Favorite", 0, null, null);
					base.Append(this._favoriteButton);
					num += 24f;
					UIImageButton uiimageButton2 = new UIImageButton(this._buttonRenameTexture, null);
					uiimageButton2.VAlign = 1f;
					uiimageButton2.Left.Set(num, 0f);
					uiimageButton2.OnLeftClick += this.RenameButtonClick;
					uiimageButton2.OnMouseOver += this.RenameMouseOver;
					uiimageButton2.OnMouseOut += this.ButtonMouseOut;
					uiimageButton2.SetSnapPoint("Rename", 0, null, null);
					base.Append(uiimageButton2);
					num += 24f;
					UIImageButton uiimageButton3 = new UIImageButton(this._buttonDeleteTexture, null);
					uiimageButton3.VAlign = 1f;
					uiimageButton3.HAlign = 1f;
					if (!this._data.Favorite)
					{
						uiimageButton3.OnLeftClick += this.DeleteButtonClick;
					}
					uiimageButton3.OnMouseOver += this.DeleteMouseOver;
					uiimageButton3.OnMouseOut += this.DeleteMouseOut;
					uiimageButton3.SetSnapPoint("Delete", 0, null, null);
					this._deleteButton = uiimageButton3;
					base.Append(uiimageButton3);
				}
				else if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.FriendGame)
				{
					this._friend1 = new UIImageButton(this._buttonFriendTexture, null);
					this._friend1.VAlign = 1f;
					this._friend1.Left.Set(num, 0f);
					this._friend1.OnLeftClick += this.FriendButtonClick;
					this._friend1.OnMouseOver += this.FriendMouseOver;
					this._friend1.OnMouseOut += this.ButtonMouseOut;
					this._friend1.SetSnapPoint("Favorite", 0, null, null);
					this._friend1Image = new UIImage();
					this._friend1Image.AllowResizingDimensions = false;
					this._friend1Image.ScaleToFit = true;
					this._friend1Image.Width = new StyleDimension(-4f, 1f);
					this._friend1Image.Height = new StyleDimension(-4f, 1f);
					this._friend1Image.VAlign = 0.5f;
					this._friend1Image.HAlign = 0.5f;
					this._friend1Image.Left.Set(0.5f, 0f);
					this._friend1Image.IgnoresMouseInteraction = true;
					this._friend1.Append(this._friend1Image);
					num += 24f;
					this._friend2 = new UIImageButton(this._buttonFriendTexture, null);
					this._friend2.VAlign = 1f;
					this._friend2.Left.Set(num, 0f);
					this._friend2.OnLeftClick += this.FriendButtonClick;
					this._friend2.OnMouseOver += this.FriendMouseOver;
					this._friend2.OnMouseOut += this.ButtonMouseOut;
					this._friend2.SetSnapPoint("Cloud", 0, null, null);
					this._friend2Image = new UIImage();
					this._friend2Image.AllowResizingDimensions = false;
					this._friend2Image.ScaleToFit = true;
					this._friend2Image.Width = new StyleDimension(-4f, 1f);
					this._friend2Image.Height = new StyleDimension(-4f, 1f);
					this._friend2Image.VAlign = 0.5f;
					this._friend2Image.HAlign = 0.5f;
					this._friend2Image.Left.Set(0.5f, 0f);
					this._friend2Image.IgnoresMouseInteraction = true;
					this._friend2.Append(this._friend2Image);
					num += 24f;
					this._friend3 = new UIImageButton(this._buttonFriendTexture, null);
					this._friend3.VAlign = 1f;
					this._friend3.Left.Set(num, 0f);
					this._friend3.OnLeftClick += this.FriendButtonClick;
					this._friend3.OnMouseOver += this.FriendMouseOver;
					this._friend3.OnMouseOut += this.ButtonMouseOut;
					this._friend3.SetSnapPoint("Seed", 0, null, null);
					this._friend3Image = new UIImage();
					this._friend3Image.AllowResizingDimensions = false;
					this._friend3Image.ScaleToFit = true;
					this._friend3Image.Width = new StyleDimension(-4f, 1f);
					this._friend3Image.Height = new StyleDimension(-4f, 1f);
					this._friend3Image.VAlign = 0.5f;
					this._friend3Image.HAlign = 0.5f;
					this._friend3Image.Left.Set(0.5f, 0f);
					this._friend3Image.IgnoresMouseInteraction = true;
					this._friend3.Append(this._friend3Image);
					num += 24f;
					this._friend4 = new UIImageButton(this._buttonFriendTexture, null);
					this._friend4.VAlign = 1f;
					this._friend4.Left.Set(num, 0f);
					this._friend4.OnLeftClick += this.FriendButtonClick;
					this._friend4.OnMouseOver += this.FriendMouseOver;
					this._friend4.OnMouseOut += this.ButtonMouseOut;
					this._friend4.SetSnapPoint("Rename", 0, null, null);
					this._friend4Image = new UIImage();
					this._friend4Image.AllowResizingDimensions = false;
					this._friend4Image.ScaleToFit = true;
					this._friend4Image.Width = new StyleDimension(-4f, 1f);
					this._friend4Image.Height = new StyleDimension(-4f, 1f);
					this._friend4Image.VAlign = 0.5f;
					this._friend4Image.HAlign = 0.5f;
					this._friend4Image.Left.Set(0.5f, 0f);
					this._friend4Image.IgnoresMouseInteraction = true;
					this._friend4.Append(this._friend4Image);
					num -= 72f;
				}
				num += 4f;
				this._buttonLabel = new UIText("", 1f, false);
				this._buttonLabel.VAlign = 1f;
				this._buttonLabel.Left.Set(num, 0f);
				this._buttonLabel.Top.Set(-3f, 0f);
				base.Append(this._buttonLabel);
				if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.DedicatedGame)
				{
					this._deleteButtonLabel = new UIText("", 1f, false);
					this._deleteButtonLabel.VAlign = 1f;
					this._deleteButtonLabel.HAlign = 1f;
					this._deleteButtonLabel.Left.Set(-30f, 0f);
					this._deleteButtonLabel.Top.Set(-3f, 0f);
					base.Append(this._deleteButtonLabel);
				}
			}

			// Token: 0x06003D06 RID: 15622 RVA: 0x00613A40 File Offset: 0x00611C40
			private void LoadTextures()
			{
				this._dividerTexture = Main.Assets.Request<Texture2D>("Images/UI/Divider", 1);
				this._innerPanelTexture = Main.Assets.Request<Texture2D>("Images/UI/InnerPanelBackground", 1);
				this._buttonCloudActiveTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonCloudActive", 1);
				this._buttonCloudInactiveTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonCloudInactive", 1);
				this._buttonFavoriteActiveTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonFavoriteActive", 1);
				this._buttonFavoriteInactiveTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonFavoriteInactive", 1);
				this._buttonPlayTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonPlay", 1);
				this._buttonSeedTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonSeed", 1);
				this._buttonRenameTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonRename", 1);
				this._buttonDeleteTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonDelete", 1);
				this._hasBeenPlayedByActivePlayerTexture = Main.Assets.Request<Texture2D>("Images/UI/IconPlayedBefore", 1);
				this._isNewlyGeneratedTexture = Main.Assets.Request<Texture2D>("Images/UI/IconNewlyGenerated", 1);
				this._buttonFriendTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonBacking", 1);
			}

			// Token: 0x06003D07 RID: 15623 RVA: 0x00613B6C File Offset: 0x00611D6C
			private void InitializeAppearance()
			{
				this.Height.Set(96f, 0f);
				this.Width.Set(-24f, 1f);
				this.Left = new StyleDimension(12f, 0f);
				base.SetPadding(6f);
				this.SetColorsToNotHovered();
			}

			// Token: 0x06003D08 RID: 15624 RVA: 0x00613BC9 File Offset: 0x00611DC9
			private void SetColorsToHovered()
			{
				this.BackgroundColor = new Color(73, 94, 171);
				this.BorderColor = new Color(89, 116, 213);
			}

			// Token: 0x06003D09 RID: 15625 RVA: 0x00613BF3 File Offset: 0x00611DF3
			private void SetColorsToNotHovered()
			{
				this.BackgroundColor = new Color(63, 82, 151) * 0.7f;
				this.BorderColor = new Color(89, 116, 213) * 0.7f;
			}

			// Token: 0x06003D0A RID: 15626 RVA: 0x00613C31 File Offset: 0x00611E31
			private void RenameMouseOver(UIMouseEvent evt, UIElement listeningElement)
			{
				this._buttonLabel.SetText(Language.GetTextValue("UI.EditRemote"));
			}

			// Token: 0x06003D0B RID: 15627 RVA: 0x00613C48 File Offset: 0x00611E48
			private void FriendButtonClick(UIMouseEvent evt, UIElement listeningElement)
			{
				SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
				if (listeningElement == this._friend1)
				{
					SteamFriends.ActivateGameOverlayToUser("steamid", this._data.FriendsPlaying[0]);
				}
				if (listeningElement == this._friend2)
				{
					SteamFriends.ActivateGameOverlayToUser("steamid", this._data.FriendsPlaying[1]);
				}
				if (listeningElement == this._friend3)
				{
					SteamFriends.ActivateGameOverlayToUser("steamid", this._data.FriendsPlaying[2]);
				}
				if (listeningElement == this._friend4)
				{
					SteamFriends.ActivateGameOverlayToUser("steamid", this._data.FriendsPlaying[3]);
				}
			}

			// Token: 0x06003D0C RID: 15628 RVA: 0x00613CFC File Offset: 0x00611EFC
			private void FriendMouseOver(UIMouseEvent evt, UIElement listeningElement)
			{
				if (listeningElement == this._friend1)
				{
					this._buttonLabel.SetText(ServerAutoFinder.GetFriendData(this._data.FriendsPlaying[0]).Name);
				}
				if (listeningElement == this._friend2)
				{
					this._buttonLabel.SetText(ServerAutoFinder.GetFriendData(this._data.FriendsPlaying[1]).Name);
				}
				if (listeningElement == this._friend3)
				{
					this._buttonLabel.SetText(ServerAutoFinder.GetFriendData(this._data.FriendsPlaying[2]).Name);
				}
				if (listeningElement == this._friend4)
				{
					this._buttonLabel.SetText(ServerAutoFinder.GetFriendData(this._data.FriendsPlaying[3]).Name);
				}
			}

			// Token: 0x06003D0D RID: 15629 RVA: 0x00613DC5 File Offset: 0x00611FC5
			private void FavoriteMouseOver(UIMouseEvent evt, UIElement listeningElement)
			{
				if (this._data.Favorite)
				{
					this._buttonLabel.SetText(Language.GetTextValue("UI.Unfavorite"));
					return;
				}
				this._buttonLabel.SetText(Language.GetTextValue("UI.Favorite"));
			}

			// Token: 0x06003D0E RID: 15630 RVA: 0x00613DFF File Offset: 0x00611FFF
			private void PlayMouseOver(UIMouseEvent evt, UIElement listeningElement)
			{
				this._buttonLabel.SetText(Language.GetTextValue("UI.Join"));
			}

			// Token: 0x06003D0F RID: 15631 RVA: 0x00613E16 File Offset: 0x00612016
			private void DeleteMouseOver(UIMouseEvent evt, UIElement listeningElement)
			{
				if (this._data.Favorite)
				{
					this._deleteButtonLabel.SetText(Language.GetTextValue("UI.CannotDeleteFavorited"));
					return;
				}
				this._deleteButtonLabel.SetText(Language.GetTextValue("UI.Delete"));
			}

			// Token: 0x06003D10 RID: 15632 RVA: 0x00613E50 File Offset: 0x00612050
			private void DeleteMouseOut(UIMouseEvent evt, UIElement listeningElement)
			{
				this._deleteButtonLabel.SetText("");
			}

			// Token: 0x06003D11 RID: 15633 RVA: 0x00613E62 File Offset: 0x00612062
			private void ButtonMouseOut(UIMouseEvent evt, UIElement listeningElement)
			{
				this._buttonLabel.SetText("");
			}

			// Token: 0x06003D12 RID: 15634 RVA: 0x00613E74 File Offset: 0x00612074
			private void DeleteButtonClick(UIMouseEvent evt, UIElement listeningElement)
			{
				if (!this._data.Favorite && this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.DedicatedGame)
				{
					Main.DeleteMPConnect(this._data.RealID);
				}
			}

			// Token: 0x06003D13 RID: 15635 RVA: 0x00613EA4 File Offset: 0x006120A4
			private void PlayGame(UIMouseEvent evt, UIElement listeningElement)
			{
				if (listeningElement != evt.Target)
				{
					return;
				}
				Main.autoPass = !string.IsNullOrEmpty(this._data.SavedPassword);
				Netplay.ServerPassword = this._data.SavedPassword;
				Netplay.ListenPort = this._data.ServerPort;
				Main.getIP = this._data.ServerIPText;
				Main.ServerHasRemoteIP = false;
				Main.ServerHasPassword = false;
				if (this._data.ExistingSession != 0UL)
				{
					NetClientSocialModule netClientSocialModule = SocialAPI.Network as NetClientSocialModule;
					if (netClientSocialModule != null)
					{
						netClientSocialModule.ConnectToLobby(this._data.ExistingSession, false);
						return;
					}
				}
				else
				{
					Main.LocalModeServer = (this._data.TypeId != UIMultiplayerLobby.ServerInformation.EntryType.DedicatedGame);
					Netplay.SetRemoteIPAsync(Main.getIP);
					Main.menuMode = 14;
					Main.statusText = Language.GetTextValue("Net.ConnectingTo", Main.getIP);
				}
			}

			// Token: 0x06003D14 RID: 15636 RVA: 0x00613F78 File Offset: 0x00612178
			private void RenameButtonClick(UIMouseEvent evt, UIElement listeningElement)
			{
				SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
				Main.EditMPConnect(this._data);
				UIList uilist = base.Parent.Parent as UIList;
				if (uilist != null)
				{
					uilist.UpdateOrder();
				}
			}

			// Token: 0x06003D15 RID: 15637 RVA: 0x00613FBF File Offset: 0x006121BF
			private void OnFinishedSettingName(string name)
			{
				name.Trim();
				Main.menuMode = 10;
			}

			// Token: 0x06003D16 RID: 15638 RVA: 0x00613FCF File Offset: 0x006121CF
			private void GoBackHere()
			{
				Main.GoToWorldSelect();
			}

			// Token: 0x06003D17 RID: 15639 RVA: 0x00613FD6 File Offset: 0x006121D6
			private void FavoriteButtonClick(UIMouseEvent evt, UIElement listeningElement)
			{
				Main.RecentServer[this._data.RealID].Favorite = !Main.RecentServer[this._data.RealID].Favorite;
				Main.SaveRecent();
			}

			// Token: 0x06003D18 RID: 15640 RVA: 0x00614014 File Offset: 0x00612214
			public override void MouseOver(UIMouseEvent evt)
			{
				base.MouseOver(evt);
				this.SetColorsToHovered();
			}

			// Token: 0x06003D19 RID: 15641 RVA: 0x00614023 File Offset: 0x00612223
			public override void MouseOut(UIMouseEvent evt)
			{
				base.MouseOut(evt);
				this.SetColorsToNotHovered();
			}

			// Token: 0x06003D1A RID: 15642 RVA: 0x00614034 File Offset: 0x00612234
			private void DrawPanel(SpriteBatch spriteBatch, Vector2 position, float width)
			{
				spriteBatch.Draw(this._innerPanelTexture.Value, position, new Rectangle?(new Rectangle(0, 0, 8, this._innerPanelTexture.Height())), Color.White);
				spriteBatch.Draw(this._innerPanelTexture.Value, new Vector2(position.X + 8f, position.Y), new Rectangle?(new Rectangle(8, 0, 8, this._innerPanelTexture.Height())), Color.White, 0f, Vector2.Zero, new Vector2((width - 16f) / 8f, 1f), SpriteEffects.None, 0f);
				spriteBatch.Draw(this._innerPanelTexture.Value, new Vector2(position.X + width - 8f, position.Y), new Rectangle?(new Rectangle(16, 0, 8, this._innerPanelTexture.Height())), Color.White);
			}

			// Token: 0x06003D1B RID: 15643 RVA: 0x00614124 File Offset: 0x00612324
			protected override void DrawSelf(SpriteBatch spriteBatch)
			{
				if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.DedicatedGame)
				{
					this._favoriteButton.SetImage(this._data.Favorite ? this._buttonFavoriteActiveTexture : this._buttonFavoriteInactiveTexture, null);
					this._favoriteButton.SetVisibility(1f, this._data.Favorite ? 0.8f : 0.4f);
				}
				if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.FriendGame)
				{
					this.UpdateFriends();
				}
				base.DrawSelf(spriteBatch);
				CalculatedStyle innerDimensions = base.GetInnerDimensions();
				CalculatedStyle dimensions = this._worldIcon.GetDimensions();
				float num = dimensions.X + dimensions.Width;
				Color white = Color.White;
				string text;
				if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.DedicatedGame)
				{
					if (this._data.WorldWidth == 0)
					{
						text = Language.GetTextValue("Crossplay.NewServerEntryWorldName");
						white = new Color(155, 155, 155, 255);
					}
					else
					{
						text = this._data.WorldName;
					}
				}
				else
				{
					text = string.Concat(new object[]
					{
						this._data.WorldName,
						" (",
						this._data.CurrentPlayers,
						"/",
						this._data.MaxPlayers,
						")"
					});
				}
				Utils.DrawBorderString(spriteBatch, text, new Vector2(num + 6f, dimensions.Y - 2f), white, 1f, 0f, 0f, -1);
				spriteBatch.Draw(this._dividerTexture.Value, new Vector2(num, innerDimensions.Y + 21f), null, Color.White, 0f, Vector2.Zero, new Vector2(((float)((int)base.GetDimensions().X + (int)base.GetDimensions().Width) - num) / 8f, 1f), SpriteEffects.None, 0f);
				Vector2 vector = new Vector2(num + 6f, innerDimensions.Y + 29f);
				float num2 = base.GetDimensions().X + base.GetDimensions().Width - num - 133f;
				num2 -= 125f;
				num2 -= 5f;
				float num3 = 120f;
				float num4 = num3 - 6f;
				this.DrawPanel(spriteBatch, vector, num3);
				Color white2 = Color.White;
				string text2;
				if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.DedicatedGame && this._data.WorldWidth == 0)
				{
					text2 = "?";
					white2 = new Color(155, 155, 155, 255);
				}
				else if (this._data.GameMode == 3)
				{
					text2 = Language.GetTextValue("UI.Creative");
					white2 = new Color(255, 131, 193);
				}
				else if (this._data.GameMode == 2)
				{
					text2 = Language.GetTextValue("UI.Master");
					white2 = new Color(255, 38, 26);
				}
				else if (this._data.GameMode == 1)
				{
					text2 = Language.GetTextValue("UI.Expert");
					white2 = new Color(255, 153, 0);
				}
				else
				{
					text2 = Language.GetTextValue("UI.Normal");
				}
				float x = ChatManager.GetStringSize(FontAssets.MouseText.Value, text2, Vector2.One, -1f).X;
				float num5 = (x > num4) ? (num4 / x) : 1f;
				float x2 = num3 * 0.5f - x * num5 * 0.5f;
				Utils.DrawBorderString(spriteBatch, text2, vector + new Vector2(x2, 3f), white2, num5, 0f, 0f, -1);
				vector.X += num3 + 5f;
				float num6 = 120f;
				this.DrawPanel(spriteBatch, vector, num6);
				string text3 = this._data.WorldSize;
				Color white3 = Color.White;
				if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.DedicatedGame && this._data.WorldWidth == 0)
				{
					text3 = "?";
					white3 = new Color(155, 155, 155, 255);
				}
				float x3 = FontAssets.MouseText.Value.MeasureString(text3).X;
				float x4 = num6 * 0.5f - x3 * 0.5f;
				Utils.DrawBorderString(spriteBatch, text3, vector + new Vector2(x4, 3f), white3, 1f, 0f, 0f, -1);
				vector.X += num6 + 5f;
				float num7 = num2;
				this.DrawPanel(spriteBatch, vector, num7);
				string text4 = string.Empty;
				if (this._data.TypeId != UIMultiplayerLobby.ServerInformation.EntryType.DedicatedGame)
				{
					if (this._data.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.LANGame)
					{
						text4 = this._data.HostName + ":" + this._data.ServerPort.ToString();
					}
					else
					{
						text4 = this._data.HostName;
					}
				}
				else
				{
					text4 = this._data.DisplayHostName + ":" + this._data.DisplayServerPort.ToString();
				}
				float x5 = FontAssets.MouseText.Value.MeasureString(text4).X;
				if (x5 > num2 - 8f)
				{
					string text5 = "...";
					int num8 = 0;
					text4 = Utils.WordwrapString(text4, FontAssets.MouseText.Value, (int)(num2 - 8f - FontAssets.MouseText.Value.MeasureString(text5).X), 1, out num8)[0];
					text4 += text5;
					x5 = FontAssets.MouseText.Value.MeasureString(text4).X;
				}
				float x6 = num7 * 0.5f - x5 * 0.5f;
				Utils.DrawBorderString(spriteBatch, text4, vector + new Vector2(x6, 3f), Color.White, 1f, 0f, 0f, -1);
				vector.X += num7 + 5f;
			}

			// Token: 0x040069A7 RID: 27047
			private Asset<Texture2D> _dividerTexture;

			// Token: 0x040069A8 RID: 27048
			private Asset<Texture2D> _innerPanelTexture;

			// Token: 0x040069A9 RID: 27049
			private UIElement _worldIcon;

			// Token: 0x040069AA RID: 27050
			private UIText _buttonLabel;

			// Token: 0x040069AB RID: 27051
			private UIText _deleteButtonLabel;

			// Token: 0x040069AC RID: 27052
			private Asset<Texture2D> _buttonCloudActiveTexture;

			// Token: 0x040069AD RID: 27053
			private Asset<Texture2D> _buttonCloudInactiveTexture;

			// Token: 0x040069AE RID: 27054
			private Asset<Texture2D> _buttonFavoriteActiveTexture;

			// Token: 0x040069AF RID: 27055
			private Asset<Texture2D> _buttonFavoriteInactiveTexture;

			// Token: 0x040069B0 RID: 27056
			private Asset<Texture2D> _buttonPlayTexture;

			// Token: 0x040069B1 RID: 27057
			private Asset<Texture2D> _buttonSeedTexture;

			// Token: 0x040069B2 RID: 27058
			private Asset<Texture2D> _buttonRenameTexture;

			// Token: 0x040069B3 RID: 27059
			private Asset<Texture2D> _buttonFriendTexture;

			// Token: 0x040069B4 RID: 27060
			private Asset<Texture2D> _buttonDeleteTexture;

			// Token: 0x040069B5 RID: 27061
			private Asset<Texture2D> _hasBeenPlayedByActivePlayerTexture;

			// Token: 0x040069B6 RID: 27062
			private Asset<Texture2D> _isNewlyGeneratedTexture;

			// Token: 0x040069B7 RID: 27063
			private UIImageButton _deleteButton;

			// Token: 0x040069B8 RID: 27064
			private UIImageButton _favoriteButton;

			// Token: 0x040069B9 RID: 27065
			private UIImageButton _friend1;

			// Token: 0x040069BA RID: 27066
			private UIImageButton _friend2;

			// Token: 0x040069BB RID: 27067
			private UIImageButton _friend3;

			// Token: 0x040069BC RID: 27068
			private UIImageButton _friend4;

			// Token: 0x040069BD RID: 27069
			private UIImage _friend1Image;

			// Token: 0x040069BE RID: 27070
			private UIImage _friend2Image;

			// Token: 0x040069BF RID: 27071
			private UIImage _friend3Image;

			// Token: 0x040069C0 RID: 27072
			private UIImage _friend4Image;

			// Token: 0x040069C1 RID: 27073
			private UIMultiplayerLobby.ServerInformation _data;

			// Token: 0x040069C2 RID: 27074
			private int activeFriendCount;
		}

		// Token: 0x020007C3 RID: 1987
		public class ServerInformation
		{
			// Token: 0x06003D1C RID: 15644 RVA: 0x00614748 File Offset: 0x00612948
			public void Setup(UIMultiplayerLobby.ServerInformation.EntryType typeId)
			{
				this.WorldName = string.Empty;
				this.CurrentPlayers = 0;
				this.MaxPlayers = 0;
				this.WorldWidth = 0;
				this.ServerIPText = string.Empty;
				this.HostName = string.Empty;
				this.RealID = 0;
				this.ExistingSession = 0UL;
				this.HasCorruption = false;
				this.SkyblockWorld = false;
				this.GameMode = 0;
				this.IsHardMode = false;
				this.ServerPort = 0;
				this.Active = false;
				this.Favorite = false;
				this.SavedPassword = string.Empty;
				this.IsCrossplay = false;
				if (this.TypeId != typeId)
				{
					this.TypeId = typeId;
					this.SetupUI();
				}
			}

			// Token: 0x06003D1D RID: 15645 RVA: 0x006147F4 File Offset: 0x006129F4
			public bool IsSame(string worldName, string hostName, string serverIPText, int port, int players, int maxPlayers, int worldWidth, bool corruption, short gameMode, bool hardMode, bool active, bool favorite, int realID, bool isCrossplay, bool skyblockWorld, string password, ulong existingSession, UIMultiplayerLobby.ServerInformation.EntryType typeId)
			{
				return this.TypeId == typeId && this.WorldName == worldName && this.CurrentPlayers == players && this.MaxPlayers == maxPlayers && this.WorldWidth == worldWidth && this.HasCorruption == corruption && this.GameMode == gameMode && this.IsHardMode == hardMode && this.ServerIPText == serverIPText && this.ServerPort == port && this.Active == active && this.HostName == hostName && this.Favorite == favorite && this.RealID == realID && this.ExistingSession == existingSession && this.IsCrossplay == isCrossplay && this.SkyblockWorld == skyblockWorld && this.SavedPassword == ((password != null) ? password : string.Empty);
			}

			// Token: 0x06003D1E RID: 15646 RVA: 0x006148E8 File Offset: 0x00612AE8
			public void Setup(string worldName, string hostName, string serverIPText, int port, int players, int maxPlayers, int worldWidth, bool corruption, short gameMode, bool hardMode, bool active, bool favorite, int realID, bool isCrossplay, bool skyblockWorld, string password, ulong existingSession, UIMultiplayerLobby.ServerInformation.EntryType typeId)
			{
				this.WorldName = worldName;
				this.CurrentPlayers = players;
				this.MaxPlayers = maxPlayers;
				this.WorldWidth = worldWidth;
				this.HasCorruption = corruption;
				this.GameMode = gameMode;
				this.IsHardMode = hardMode;
				this.ServerIPText = serverIPText;
				this.ServerPort = port;
				this.Active = active;
				this.HostName = hostName;
				this.Favorite = favorite;
				this.RealID = realID;
				this.ExistingSession = existingSession;
				this.IsCrossplay = isCrossplay;
				this.SkyblockWorld = skyblockWorld;
				this.SavedPassword = ((password != null) ? password : string.Empty);
				if (this.TypeId != typeId)
				{
					this.TypeId = typeId;
					this.SetupUI();
				}
			}

			// Token: 0x06003D1F RID: 15647 RVA: 0x0061499D File Offset: 0x00612B9D
			private void OnCanceledInput()
			{
				Main.OpenMPLobbyUI();
			}

			// Token: 0x06003D20 RID: 15648 RVA: 0x006149A4 File Offset: 0x00612BA4
			private void SetupUI()
			{
				if (this.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.DedicatedGame || this.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.FriendGame || this.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.LANGame)
				{
					this.UIListEntry = new UIMultiplayerLobby.UIServerEntry(this);
					return;
				}
				if (this.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.DedicatedHeader || this.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.FriendHeader || this.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.LANHeader)
				{
					this.UIListEntry = new UIMultiplayerLobby.UIServerHeader(this);
					return;
				}
				this.UIListEntry = new UIMultiplayerLobby.UIServerSearching(this);
			}

			// Token: 0x06003D21 RID: 15649 RVA: 0x00614A10 File Offset: 0x00612C10
			public void UpdateSavedInfo(string serverAddress, int serverPort, string savedPassword)
			{
				if (this.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.DedicatedGame)
				{
					Main.RecentServer[this.RealID].IP = serverAddress;
					Main.RecentServer[this.RealID].Port = serverPort;
					Main.RecentServer[this.RealID].Password = savedPassword;
					Main.SaveRecent();
				}
				this.SavedPassword = savedPassword;
				this.ServerIPText = serverAddress;
				this.ServerPort = serverPort;
			}

			// Token: 0x06003D22 RID: 15650 RVA: 0x00614A84 File Offset: 0x00612C84
			public void RestoreSavedInfo()
			{
				if (this.TypeId == UIMultiplayerLobby.ServerInformation.EntryType.DedicatedGame)
				{
					this.ServerIPText = Main.RecentServer[this.RealID].IP;
					this.ServerPort = Main.RecentServer[this.RealID].Port;
					this.SavedPassword = Main.RecentServer[this.RealID].Password;
				}
			}

			// Token: 0x170004B5 RID: 1205
			// (get) Token: 0x06003D23 RID: 15651 RVA: 0x00614AEC File Offset: 0x00612CEC
			public string DisplayHostName
			{
				get
				{
					if (Main.HidePassword)
					{
						if (this._maskedHostName == null || this._maskedHostName.Length != this.HostName.Length)
						{
							this._maskedHostName = new string('*', this.HostName.Length);
						}
						return this._maskedHostName;
					}
					return this.HostName;
				}
			}

			// Token: 0x170004B6 RID: 1206
			// (get) Token: 0x06003D24 RID: 15652 RVA: 0x00614B48 File Offset: 0x00612D48
			public string DisplayServerPort
			{
				get
				{
					if (Main.HidePassword)
					{
						if (this._maskedServerPort == null || this._maskedServerPort.Length != this.ServerPort.ToString().Length)
						{
							this._maskedServerPort = new string('*', this.ServerPort.ToString().Length);
						}
						return this._maskedServerPort;
					}
					return this.ServerPort.ToString();
				}
			}

			// Token: 0x170004B7 RID: 1207
			// (get) Token: 0x06003D25 RID: 15653 RVA: 0x00614BB0 File Offset: 0x00612DB0
			public string WorldSize
			{
				get
				{
					int worldWidth = this.WorldWidth;
					if (worldWidth <= 4200)
					{
						if (worldWidth == 1750)
						{
							return Language.GetTextValue("UI.WorldSizeTiny");
						}
						if (worldWidth == 4200)
						{
							return Language.GetTextValue("UI.WorldSizeSmall");
						}
					}
					else
					{
						if (worldWidth == 6400)
						{
							return Language.GetTextValue("UI.WorldSizeMedium");
						}
						if (worldWidth == 8400)
						{
							return Language.GetTextValue("UI.WorldSizeLarge");
						}
					}
					return Language.GetTextValue("UI.WorldSizeUnknown");
				}
			}

			// Token: 0x040069C3 RID: 27075
			private static Dictionary<string, string> filteredData = new Dictionary<string, string>();

			// Token: 0x040069C4 RID: 27076
			public bool Collapsed;

			// Token: 0x040069C5 RID: 27077
			public UIMultiplayerLobby.ServerInformation.EntryType TypeId;

			// Token: 0x040069C6 RID: 27078
			public int RealID;

			// Token: 0x040069C7 RID: 27079
			public string WorldName;

			// Token: 0x040069C8 RID: 27080
			public int CurrentPlayers;

			// Token: 0x040069C9 RID: 27081
			public int MaxPlayers;

			// Token: 0x040069CA RID: 27082
			public int WorldWidth;

			// Token: 0x040069CB RID: 27083
			public bool HasCorruption;

			// Token: 0x040069CC RID: 27084
			public short GameMode;

			// Token: 0x040069CD RID: 27085
			public bool IsHardMode;

			// Token: 0x040069CE RID: 27086
			public string ServerIPText;

			// Token: 0x040069CF RID: 27087
			public int ServerPort;

			// Token: 0x040069D0 RID: 27088
			public string HostName;

			// Token: 0x040069D1 RID: 27089
			public bool Active;

			// Token: 0x040069D2 RID: 27090
			public bool Favorite;

			// Token: 0x040069D3 RID: 27091
			public bool IsCrossplay;

			// Token: 0x040069D4 RID: 27092
			public string SavedPassword;

			// Token: 0x040069D5 RID: 27093
			public bool SkyblockWorld;

			// Token: 0x040069D6 RID: 27094
			private string _maskedHostName;

			// Token: 0x040069D7 RID: 27095
			private string _maskedServerPort;

			// Token: 0x040069D8 RID: 27096
			public ulong ExistingSession;

			// Token: 0x040069D9 RID: 27097
			public int FriendsPlayingCount;

			// Token: 0x040069DA RID: 27098
			public readonly CSteamID[] FriendsPlaying = new CSteamID[4];

			// Token: 0x040069DB RID: 27099
			public UIElement UIListEntry;

			// Token: 0x020007C4 RID: 1988
			public enum EntryType
			{
				// Token: 0x040069DD RID: 27101
				None,
				// Token: 0x040069DE RID: 27102
				LANHeader,
				// Token: 0x040069DF RID: 27103
				LANSearching,
				// Token: 0x040069E0 RID: 27104
				LANGame,
				// Token: 0x040069E1 RID: 27105
				FriendHeader,
				// Token: 0x040069E2 RID: 27106
				FriendSearching,
				// Token: 0x040069E3 RID: 27107
				FriendGame,
				// Token: 0x040069E4 RID: 27108
				DedicatedHeader,
				// Token: 0x040069E5 RID: 27109
				DedicatedGame,
				// Token: 0x040069E6 RID: 27110
				DedicatedMissing
			}
		}

		// Token: 0x020007C5 RID: 1989
		public enum CatergorySelection
		{
			// Token: 0x040069E8 RID: 27112
			Join,
			// Token: 0x040069E9 RID: 27113
			Host
		}
	}
}
