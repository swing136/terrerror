using System;
using System.Diagnostics;
using Steamworks;
using Terraria.Localization;
using Terraria.Net;
using Terraria.Net.Sockets;
using Terraria.Social.WeGame;

namespace Terraria.Social.Steam
{
	// Token: 0x020002F7 RID: 759
	public class NetClientSocialModule : NetSocialModule
	{
		// Token: 0x060023D5 RID: 9173 RVA: 0x00532DC5 File Offset: 0x00530FC5
		public NetClientSocialModule() : base(2, 1)
		{
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x00532DEC File Offset: 0x00530FEC
		public override void Initialize()
		{
			base.Initialize();
			this._gameLobbyJoinRequested = Callback<GameLobbyJoinRequested_t>.Create(new Callback<GameLobbyJoinRequested_t>.DispatchDelegate(this.OnLobbyJoinRequest));
			this._p2pSessionRequest = Callback<P2PSessionRequest_t>.Create(new Callback<P2PSessionRequest_t>.DispatchDelegate(this.OnP2PSessionRequest));
			this._p2pSessionConnectfail = Callback<P2PSessionConnectFail_t>.Create(new Callback<P2PSessionConnectFail_t>.DispatchDelegate(this.OnSessionConnectFail));
			Main.OnEngineLoad += this.CheckParameters;
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x00532E58 File Offset: 0x00531058
		private void CheckParameters()
		{
			ulong lobbyId;
			if (Program.LaunchParameters.ContainsKey("+connect_lobby") && ulong.TryParse(Program.LaunchParameters["+connect_lobby"], out lobbyId))
			{
				this.ConnectToLobby(lobbyId, true);
			}
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x00532E98 File Offset: 0x00531098
		public void ConnectToLobby(ulong lobbyId, bool performPlayerSelect = true)
		{
			CSteamID lobbySteamId = new CSteamID(lobbyId);
			if (lobbySteamId.IsValid())
			{
				if (performPlayerSelect)
				{
					Main.OpenPlayerSelectFromNet(delegate
					{
						Main.menuMode = 882;
						Main.statusText = Language.GetTextValue("Social.Joining");
						this._lobby.Join(lobbySteamId, new CallResult<LobbyEnter_t>.APIDispatchDelegate(this.OnLobbyEntered));
					});
					return;
				}
				Main.menuMode = 882;
				Main.statusText = Language.GetTextValue("Social.Joining");
				this._lobby.Join(lobbySteamId, new CallResult<LobbyEnter_t>.APIDispatchDelegate(this.OnLobbyEntered));
			}
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x00532F18 File Offset: 0x00531118
		public override void LaunchLocalServer(Process process, ServerMode mode)
		{
			WeGameHelper.WriteDebugString("LaunchLocalServer", new object[0]);
			if (this._lobby.State != LobbyState.Inactive)
			{
				this._lobby.Leave();
			}
			ProcessStartInfo startInfo = process.StartInfo;
			startInfo.Arguments = startInfo.Arguments + " -steam -localsteamid " + SteamUser.GetSteamID().m_SteamID;
			if ((mode & ServerMode.Lobby) != ServerMode.None)
			{
				this._hasLocalHost = true;
				if ((mode & ServerMode.FriendsCanJoin) != ServerMode.None)
				{
					ProcessStartInfo startInfo2 = process.StartInfo;
					startInfo2.Arguments += " -lobby friends";
				}
				else
				{
					ProcessStartInfo startInfo3 = process.StartInfo;
					startInfo3.Arguments += " -lobby private";
				}
				if ((mode & ServerMode.FriendsOfFriends) != ServerMode.None)
				{
					ProcessStartInfo startInfo4 = process.StartInfo;
					startInfo4.Arguments += " -friendsoffriends";
				}
			}
			SteamFriends.SetRichPresence("status", Language.GetTextValue("Social.StatusInGame"));
			Netplay.OnDisconnect += this.OnDisconnect;
			process.Start();
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x004F91D3 File Offset: 0x004F73D3
		public override ulong GetLobbyId()
		{
			return 0UL;
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void UpdateSessionMetaData()
		{
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public override bool StartListening(SocketConnectionAccepted callback)
		{
			return false;
		}

		// Token: 0x060023DD RID: 9181 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void StopListening()
		{
		}

		// Token: 0x060023DE RID: 9182 RVA: 0x00533010 File Offset: 0x00531210
		public override void Close(RemoteAddress address)
		{
			SteamFriends.ClearRichPresence();
			CSteamID user = base.RemoteAddressToSteamId(address);
			this.Close(user);
		}

		// Token: 0x060023DF RID: 9183 RVA: 0x00533031 File Offset: 0x00531231
		public override bool CanInvite()
		{
			return (this._hasLocalHost || this._lobby.State == LobbyState.Active || Main.LobbyId != 0UL) && Main.netMode != 0;
		}

		// Token: 0x060023E0 RID: 9184 RVA: 0x0053305A File Offset: 0x0053125A
		public override void OpenInviteInterface()
		{
			this._lobby.OpenInviteOverlay();
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x00533068 File Offset: 0x00531268
		private void Close(CSteamID user)
		{
			if (!this._connectionStateMap.ContainsKey(user))
			{
				return;
			}
			SteamNetworking.CloseP2PSessionWithUser(user);
			this.ClearAuthTicket();
			this._connectionStateMap[user] = NetSocialModule.ConnectionState.Inactive;
			this._lobby.Leave();
			this._reader.ClearUser(user);
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Connect(RemoteAddress address)
		{
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x005330B5 File Offset: 0x005312B5
		public override void CancelJoin()
		{
			if (this._lobby.State != LobbyState.Inactive)
			{
				this._lobby.Leave();
			}
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x005330D0 File Offset: 0x005312D0
		private void OnLobbyJoinRequest(GameLobbyJoinRequested_t result)
		{
			WeGameHelper.WriteDebugString(" OnLobbyJoinRequest", new object[0]);
			if (this._lobby.State != LobbyState.Inactive)
			{
				if (this._lobby.Id == result.m_steamIDLobby)
				{
					return;
				}
				this._lobby.Leave();
			}
			string friendName = SteamFriends.GetFriendPersonaName(result.m_steamIDFriend);
			Main.OpenPlayerSelectFromNet(delegate
			{
				Main.menuMode = 882;
				Main.statusText = Language.GetTextValue("Social.JoiningFriend", friendName);
				this._lobby.Join(result.m_steamIDLobby, new CallResult<LobbyEnter_t>.APIDispatchDelegate(this.OnLobbyEntered));
			});
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x00533160 File Offset: 0x00531360
		private void OnLobbyEntered(LobbyEnter_t result, bool failure)
		{
			WeGameHelper.WriteDebugString(" OnLobbyEntered", new object[0]);
			SteamNetworking.AllowP2PPacketRelay(true);
			this.SendAuthTicket(this._lobby.Owner);
			int num = 0;
			P2PSessionState_t p2PSessionState_t;
			while (SteamNetworking.GetP2PSessionState(this._lobby.Owner, ref p2PSessionState_t) && p2PSessionState_t.m_bConnectionActive != 1)
			{
				switch (p2PSessionState_t.m_eP2PSessionError)
				{
				case 1:
					this.ClearAuthTicket();
					return;
				case 2:
					this.ClearAuthTicket();
					return;
				case 3:
					this.ClearAuthTicket();
					return;
				case 4:
					if (++num > 5)
					{
						this.ClearAuthTicket();
						return;
					}
					SteamNetworking.CloseP2PSessionWithUser(this._lobby.Owner);
					this.SendAuthTicket(this._lobby.Owner);
					break;
				case 5:
					this.ClearAuthTicket();
					return;
				}
			}
			this._connectionStateMap[this._lobby.Owner] = NetSocialModule.ConnectionState.Connected;
			SteamFriends.SetPlayedWith(this._lobby.Owner);
			SteamFriends.SetRichPresence("status", Language.GetTextValue("Social.StatusInGame"));
			Main.clrInput();
			Netplay.ServerPassword = "";
			Main.GetInputText("", false);
			Main.autoPass = false;
			Netplay.OnConnectedToSocialServer(new SocialSocket(new SteamAddress(this._lobby.Owner)));
		}

		// Token: 0x060023E6 RID: 9190 RVA: 0x005332A4 File Offset: 0x005314A4
		private void SendAuthTicket(CSteamID address)
		{
			WeGameHelper.WriteDebugString(" SendAuthTicket", new object[0]);
			if (this._authTicket == HAuthTicket.Invalid)
			{
				SteamNetworkingIdentity steamNetworkingIdentity = default(SteamNetworkingIdentity);
				steamNetworkingIdentity.SetSteamID(address);
				this._authTicket = SteamUser.GetAuthSessionTicket(this._authData, this._authData.Length, ref this._authDataLength, ref steamNetworkingIdentity);
			}
			int num = (int)(this._authDataLength + 3U);
			byte[] array = new byte[num];
			array[0] = (byte)(num & 255);
			array[1] = (byte)(num >> 8 & 255);
			array[2] = 93;
			int num2 = 0;
			while ((long)num2 < (long)((ulong)this._authDataLength))
			{
				array[num2 + 3] = this._authData[num2];
				num2++;
			}
			SteamNetworking.SendP2PPacket(address, array, (uint)num, 2, 1);
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x0053335C File Offset: 0x0053155C
		private void ClearAuthTicket()
		{
			if (this._authTicket != HAuthTicket.Invalid)
			{
				SteamUser.CancelAuthTicket(this._authTicket);
			}
			this._authTicket = HAuthTicket.Invalid;
			for (int i = 0; i < this._authData.Length; i++)
			{
				this._authData[i] = 0;
			}
			this._authDataLength = 0U;
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x005333B4 File Offset: 0x005315B4
		private void OnDisconnect()
		{
			SteamFriends.ClearRichPresence();
			this._hasLocalHost = false;
			Netplay.OnDisconnect -= this.OnDisconnect;
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x005333D3 File Offset: 0x005315D3
		private void OnSessionConnectFail(P2PSessionConnectFail_t result)
		{
			WeGameHelper.WriteDebugString(" OnSessionConnectFail", new object[0]);
			this.Close(result.m_steamIDRemote);
		}

		// Token: 0x060023EA RID: 9194 RVA: 0x005333F4 File Offset: 0x005315F4
		private void OnP2PSessionRequest(P2PSessionRequest_t result)
		{
			WeGameHelper.WriteDebugString(" OnP2PSessionRequest", new object[0]);
			CSteamID steamIDRemote = result.m_steamIDRemote;
			if (this._connectionStateMap.ContainsKey(steamIDRemote) && this._connectionStateMap[steamIDRemote] != NetSocialModule.ConnectionState.Inactive)
			{
				SteamNetworking.AcceptP2PSessionWithUser(steamIDRemote);
			}
		}

		// Token: 0x04001D48 RID: 7496
		private Callback<GameLobbyJoinRequested_t> _gameLobbyJoinRequested;

		// Token: 0x04001D49 RID: 7497
		private Callback<P2PSessionRequest_t> _p2pSessionRequest;

		// Token: 0x04001D4A RID: 7498
		private Callback<P2PSessionConnectFail_t> _p2pSessionConnectfail;

		// Token: 0x04001D4B RID: 7499
		private HAuthTicket _authTicket = HAuthTicket.Invalid;

		// Token: 0x04001D4C RID: 7500
		private byte[] _authData = new byte[1021];

		// Token: 0x04001D4D RID: 7501
		private uint _authDataLength;

		// Token: 0x04001D4E RID: 7502
		private bool _hasLocalHost;
	}
}
