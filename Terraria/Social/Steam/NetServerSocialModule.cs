using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Steamworks;
using Terraria.Localization;
using Terraria.Net;
using Terraria.Net.Sockets;

namespace Terraria.Social.Steam
{
	// Token: 0x0200034F RID: 847
	public class NetServerSocialModule : NetSocialModule
	{
		// Token: 0x060027B2 RID: 10162 RVA: 0x0055AE14 File Offset: 0x00559014
		public NetServerSocialModule() : base(1, 2)
		{
		}

		// Token: 0x060027B3 RID: 10163 RVA: 0x0055AE20 File Offset: 0x00559020
		private void BroadcastConnectedUsers()
		{
			List<ulong> list = new List<ulong>();
			foreach (KeyValuePair<CSteamID, NetSocialModule.ConnectionState> keyValuePair in this._connectionStateMap)
			{
				if (keyValuePair.Value == NetSocialModule.ConnectionState.Connected)
				{
					list.Add(keyValuePair.Key.m_SteamID);
				}
			}
			byte[] array = new byte[list.Count * 8 + 1];
			using (MemoryStream memoryStream = new MemoryStream(array))
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					binaryWriter.Write(1);
					foreach (ulong value in list)
					{
						binaryWriter.Write(value);
					}
				}
			}
			this._lobby.SendMessage(array);
		}

		// Token: 0x060027B4 RID: 10164 RVA: 0x0055AF30 File Offset: 0x00559130
		public override void Initialize()
		{
			base.Initialize();
			this._reader.SetReadEvent(new SteamP2PReader.OnReadEvent(this.OnPacketRead));
			this._p2pSessionRequest = Callback<P2PSessionRequest_t>.Create(new Callback<P2PSessionRequest_t>.DispatchDelegate(this.OnP2PSessionRequest));
			if (Program.LaunchParameters.ContainsKey("-lobby"))
			{
				this._mode |= ServerMode.Lobby;
				string a = Program.LaunchParameters["-lobby"];
				if (!(a == "private"))
				{
					if (!(a == "friends"))
					{
						Console.WriteLine(Language.GetTextValue("Error.InvalidLobbyFlag", "private", "friends"));
					}
					else
					{
						this._mode |= ServerMode.FriendsCanJoin;
						this._lobby.Create(false, new CallResult<LobbyCreated_t>.APIDispatchDelegate(this.OnLobbyCreated));
					}
				}
				else
				{
					this._lobby.Create(true, new CallResult<LobbyCreated_t>.APIDispatchDelegate(this.OnLobbyCreated));
				}
			}
			if (Program.LaunchParameters.ContainsKey("-friendsoffriends"))
			{
				this._mode |= ServerMode.FriendsOfFriends;
			}
		}

		// Token: 0x060027B5 RID: 10165 RVA: 0x0055B039 File Offset: 0x00559239
		public override ulong GetLobbyId()
		{
			return this._lobby.Id.m_SteamID;
		}

		// Token: 0x060027B6 RID: 10166 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void OpenInviteInterface()
		{
		}

		// Token: 0x060027B7 RID: 10167 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void CancelJoin()
		{
		}

		// Token: 0x060027B8 RID: 10168 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public override bool CanInvite()
		{
			return false;
		}

		// Token: 0x060027B9 RID: 10169 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void LaunchLocalServer(Process process, ServerMode mode)
		{
		}

		// Token: 0x060027BA RID: 10170 RVA: 0x0055B04B File Offset: 0x0055924B
		public override bool StartListening(SocketConnectionAccepted callback)
		{
			this._acceptingClients = true;
			this._connectionAcceptedCallback = callback;
			return true;
		}

		// Token: 0x060027BB RID: 10171 RVA: 0x0055B05C File Offset: 0x0055925C
		public override void StopListening()
		{
			this._acceptingClients = false;
		}

		// Token: 0x060027BC RID: 10172 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Connect(RemoteAddress address)
		{
		}

		// Token: 0x060027BD RID: 10173 RVA: 0x0055B065 File Offset: 0x00559265
		public override void UpdateSessionMetaData()
		{
			this._lobby.WriteLobbyMetaData();
		}

		// Token: 0x060027BE RID: 10174 RVA: 0x0055B074 File Offset: 0x00559274
		public override void Close(RemoteAddress address)
		{
			CSteamID user = base.RemoteAddressToSteamId(address);
			this.Close(user, false);
		}

		// Token: 0x060027BF RID: 10175 RVA: 0x0055B094 File Offset: 0x00559294
		private void Close(CSteamID user, bool immediate = false)
		{
			if (!this._connectionStateMap.ContainsKey(user))
			{
				return;
			}
			this._connectionStateMap[user] = NetSocialModule.ConnectionState.Inactive;
			this._reader.ClearUser(user);
			SteamUser.EndAuthSession(user);
			if (immediate)
			{
				SteamNetworking.CloseP2PSessionWithUser(user);
				return;
			}
			Task.Factory.StartNew(delegate()
			{
				Thread.Sleep(2000);
				if (this._connectionStateMap[user] == NetSocialModule.ConnectionState.Inactive)
				{
					SteamNetworking.CloseP2PSessionWithUser(user);
				}
			});
		}

		// Token: 0x060027C0 RID: 10176 RVA: 0x0055B11E File Offset: 0x0055931E
		private void OnLobbyCreated(LobbyCreated_t result, bool failure)
		{
			if (failure)
			{
				return;
			}
			SteamFriends.SetRichPresence("status", Language.GetTextValue("Social.StatusInGame"));
		}

		// Token: 0x060027C1 RID: 10177 RVA: 0x0055B13C File Offset: 0x0055933C
		private bool OnPacketRead(byte[] data, int length, CSteamID userId)
		{
			if (!this._connectionStateMap.ContainsKey(userId) || this._connectionStateMap[userId] == NetSocialModule.ConnectionState.Inactive)
			{
				P2PSessionRequest_t result;
				result.m_steamIDRemote = userId;
				this.OnP2PSessionRequest(result);
				if (!this._connectionStateMap.ContainsKey(userId) || this._connectionStateMap[userId] == NetSocialModule.ConnectionState.Inactive)
				{
					return false;
				}
			}
			NetSocialModule.ConnectionState connectionState = this._connectionStateMap[userId];
			if (connectionState != NetSocialModule.ConnectionState.Authenticating)
			{
				return connectionState == NetSocialModule.ConnectionState.Connected;
			}
			if (length < 3)
			{
				this.Close(userId, true);
				return false;
			}
			if (((int)data[1] << 8 | (int)data[0]) != length)
			{
				this.Close(userId, true);
				return false;
			}
			if (data[2] != 93)
			{
				this.Close(userId, true);
				return false;
			}
			byte[] array = new byte[data.Length - 3];
			Array.Copy(data, 3, array, 0, array.Length);
			switch (SteamUser.BeginAuthSession(array, array.Length, userId))
			{
			case 0:
				this._connectionStateMap[userId] = NetSocialModule.ConnectionState.Connected;
				this.BroadcastConnectedUsers();
				this._connectionAcceptedCallback(new SocialSocket(new SteamAddress(userId)));
				break;
			case 1:
				this.Close(userId, true);
				break;
			case 2:
				this.Close(userId, true);
				break;
			case 3:
				this.Close(userId, true);
				break;
			case 4:
				this.Close(userId, true);
				break;
			case 5:
				this.Close(userId, true);
				break;
			}
			return false;
		}

		// Token: 0x060027C2 RID: 10178 RVA: 0x0055B280 File Offset: 0x00559480
		private void OnP2PSessionRequest(P2PSessionRequest_t result)
		{
			CSteamID steamIDRemote = result.m_steamIDRemote;
			if (this._connectionStateMap.ContainsKey(steamIDRemote) && this._connectionStateMap[steamIDRemote] != NetSocialModule.ConnectionState.Inactive)
			{
				SteamNetworking.AcceptP2PSessionWithUser(steamIDRemote);
				return;
			}
			if (!this._acceptingClients)
			{
				return;
			}
			SteamNetworking.AcceptP2PSessionWithUser(steamIDRemote);
			P2PSessionState_t p2PSessionState_t;
			while (SteamNetworking.GetP2PSessionState(steamIDRemote, ref p2PSessionState_t) && p2PSessionState_t.m_bConnecting == 1)
			{
			}
			if (p2PSessionState_t.m_bConnectionActive == 0)
			{
				this.Close(steamIDRemote, false);
			}
			this._connectionStateMap[steamIDRemote] = NetSocialModule.ConnectionState.Authenticating;
		}

		// Token: 0x060027C3 RID: 10179 RVA: 0x0055B2F8 File Offset: 0x005594F8
		public bool ShouldBlockAsNotFriends(RemoteAddress remoteAddress)
		{
			SteamAddress steamAddress = remoteAddress as SteamAddress;
			return steamAddress != null && (this._mode & ServerMode.FriendsOfFriends) == ServerMode.None && SteamFriends.GetFriendRelationship(steamAddress.SteamId) != 3 && steamAddress.SteamId != SteamUser.GetSteamID();
		}

		// Token: 0x04001FCD RID: 8141
		private ServerMode _mode;

		// Token: 0x04001FCE RID: 8142
		private Callback<P2PSessionRequest_t> _p2pSessionRequest;

		// Token: 0x04001FCF RID: 8143
		private bool _acceptingClients;

		// Token: 0x04001FD0 RID: 8144
		private SocketConnectionAccepted _connectionAcceptedCallback;
	}
}
