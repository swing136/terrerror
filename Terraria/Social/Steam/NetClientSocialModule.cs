using System;
using System.Diagnostics;
using Steamworks;
using Terraria.Localization;
using Terraria.Net;
using Terraria.Net.Sockets;
using Terraria.Social.WeGame;

namespace Terraria.Social.Steam
{
	// Token: 0x0200034C RID: 844
	public class NetClientSocialModule : NetSocialModule
	{
		// Token: 0x06002798 RID: 10136 RVA: 0x0055A6F5 File Offset: 0x005588F5
		public NetClientSocialModule() : base(2, 1)
		{
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x0055A71C File Offset: 0x0055891C
		public override void Initialize()
		{
			base.Initialize();
			this._gameLobbyJoinRequested = Callback<GameLobbyJoinRequested_t>.Create(new Callback<GameLobbyJoinRequested_t>.DispatchDelegate(this.OnLobbyJoinRequest));
			this._p2pSessionRequest = Callback<P2PSessionRequest_t>.Create(new Callback<P2PSessionRequest_t>.DispatchDelegate(this.OnP2PSessionRequest));
			this._p2pSessionConnectfail = Callback<P2PSessionConnectFail_t>.Create(new Callback<P2PSessionConnectFail_t>.DispatchDelegate(this.OnSessionConnectFail));
			Main.OnEngineLoad += this.CheckParameters;
		}

		// Token: 0x0600279A RID: 10138 RVA: 0x0055A788 File Offset: 0x00558988
		private void CheckParameters()
		{
			ulong lobbyId;
			if (Program.LaunchParameters.ContainsKey("+connect_lobby") && ulong.TryParse(Program.LaunchParameters["+connect_lobby"], out lobbyId))
			{
				this.ConnectToLobby(lobbyId, true);
			}
		}

		// Token: 0x0600279B RID: 10139 RVA: 0x0055A7C8 File Offset: 0x005589C8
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

		// Token: 0x0600279C RID: 10140 RVA: 0x0055A848 File Offset: 0x00558A48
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

		// Token: 0x0600279D RID: 10141 RVA: 0x0052C8C3 File Offset: 0x0052AAC3
		public override ulong GetLobbyId()
		{
			return 0UL;
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void UpdateSessionMetaData()
		{
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public override bool StartListening(SocketConnectionAccepted callback)
		{
			return false;
		}

		// Token: 0x060027A0 RID: 10144 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void StopListening()
		{
		}

		// Token: 0x060027A1 RID: 10145 RVA: 0x0055A940 File Offset: 0x00558B40
		public override void Close(RemoteAddress address)
		{
			SteamFriends.ClearRichPresence();
			CSteamID user = base.RemoteAddressToSteamId(address);
			this.Close(user);
		}

		// Token: 0x060027A2 RID: 10146 RVA: 0x0055A961 File Offset: 0x00558B61
		public override bool CanInvite()
		{
			return (this._hasLocalHost || this._lobby.State == LobbyState.Active || Main.LobbyId != 0UL) && Main.netMode != 0;
		}

		// Token: 0x060027A3 RID: 10147 RVA: 0x0055A98A File Offset: 0x00558B8A
		public override void OpenInviteInterface()
		{
			this._lobby.OpenInviteOverlay();
		}

		// Token: 0x060027A4 RID: 10148 RVA: 0x0055A998 File Offset: 0x00558B98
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

		// Token: 0x060027A5 RID: 10149 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Connect(RemoteAddress address)
		{
		}

		// Token: 0x060027A6 RID: 10150 RVA: 0x0055A9E5 File Offset: 0x00558BE5
		public override void CancelJoin()
		{
			if (this._lobby.State != LobbyState.Inactive)
			{
				this._lobby.Leave();
			}
		}

		// Token: 0x060027A7 RID: 10151 RVA: 0x0055AA00 File Offset: 0x00558C00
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

		// Token: 0x060027A8 RID: 10152 RVA: 0x0055AA90 File Offset: 0x00558C90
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

		// Token: 0x060027A9 RID: 10153 RVA: 0x0055ABD4 File Offset: 0x00558DD4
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

		// Token: 0x060027AA RID: 10154 RVA: 0x0055AC8C File Offset: 0x00558E8C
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

		// Token: 0x060027AB RID: 10155 RVA: 0x0055ACE4 File Offset: 0x00558EE4
		private void OnDisconnect()
		{
			SteamFriends.ClearRichPresence();
			this._hasLocalHost = false;
			Netplay.OnDisconnect -= this.OnDisconnect;
		}

		// Token: 0x060027AC RID: 10156 RVA: 0x0055AD03 File Offset: 0x00558F03
		private void OnSessionConnectFail(P2PSessionConnectFail_t result)
		{
			WeGameHelper.WriteDebugString(" OnSessionConnectFail", new object[0]);
			this.Close(result.m_steamIDRemote);
		}

		// Token: 0x060027AD RID: 10157 RVA: 0x0055AD24 File Offset: 0x00558F24
		private void OnP2PSessionRequest(P2PSessionRequest_t result)
		{
			WeGameHelper.WriteDebugString(" OnP2PSessionRequest", new object[0]);
			CSteamID steamIDRemote = result.m_steamIDRemote;
			if (this._connectionStateMap.ContainsKey(steamIDRemote) && this._connectionStateMap[steamIDRemote] != NetSocialModule.ConnectionState.Inactive)
			{
				SteamNetworking.AcceptP2PSessionWithUser(steamIDRemote);
			}
		}

		// Token: 0x04001FC1 RID: 8129
		private Callback<GameLobbyJoinRequested_t> _gameLobbyJoinRequested;

		// Token: 0x04001FC2 RID: 8130
		private Callback<P2PSessionRequest_t> _p2pSessionRequest;

		// Token: 0x04001FC3 RID: 8131
		private Callback<P2PSessionConnectFail_t> _p2pSessionConnectfail;

		// Token: 0x04001FC4 RID: 8132
		private HAuthTicket _authTicket = HAuthTicket.Invalid;

		// Token: 0x04001FC5 RID: 8133
		private byte[] _authData = new byte[1021];

		// Token: 0x04001FC6 RID: 8134
		private uint _authDataLength;

		// Token: 0x04001FC7 RID: 8135
		private bool _hasLocalHost;
	}
}
