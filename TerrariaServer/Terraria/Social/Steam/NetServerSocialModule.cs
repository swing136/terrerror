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
	// Token: 0x020002FA RID: 762
	public class NetServerSocialModule : NetSocialModule
	{
		// Token: 0x060023EF RID: 9199 RVA: 0x005334E4 File Offset: 0x005316E4
		public NetServerSocialModule() : base(1, 2)
		{
		}

		// Token: 0x060023F0 RID: 9200 RVA: 0x005334F0 File Offset: 0x005316F0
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

		// Token: 0x060023F1 RID: 9201 RVA: 0x00533600 File Offset: 0x00531800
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

		// Token: 0x060023F2 RID: 9202 RVA: 0x00533709 File Offset: 0x00531909
		public override ulong GetLobbyId()
		{
			return this._lobby.Id.m_SteamID;
		}

		// Token: 0x060023F3 RID: 9203 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void OpenInviteInterface()
		{
		}

		// Token: 0x060023F4 RID: 9204 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void CancelJoin()
		{
		}

		// Token: 0x060023F5 RID: 9205 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public override bool CanInvite()
		{
			return false;
		}

		// Token: 0x060023F6 RID: 9206 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void LaunchLocalServer(Process process, ServerMode mode)
		{
		}

		// Token: 0x060023F7 RID: 9207 RVA: 0x0053371B File Offset: 0x0053191B
		public override bool StartListening(SocketConnectionAccepted callback)
		{
			this._acceptingClients = true;
			this._connectionAcceptedCallback = callback;
			return true;
		}

		// Token: 0x060023F8 RID: 9208 RVA: 0x0053372C File Offset: 0x0053192C
		public override void StopListening()
		{
			this._acceptingClients = false;
		}

		// Token: 0x060023F9 RID: 9209 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Connect(RemoteAddress address)
		{
		}

		// Token: 0x060023FA RID: 9210 RVA: 0x00533735 File Offset: 0x00531935
		public override void UpdateSessionMetaData()
		{
			this._lobby.WriteLobbyMetaData();
		}

		// Token: 0x060023FB RID: 9211 RVA: 0x00533744 File Offset: 0x00531944
		public override void Close(RemoteAddress address)
		{
			CSteamID user = base.RemoteAddressToSteamId(address);
			this.Close(user, false);
		}

		// Token: 0x060023FC RID: 9212 RVA: 0x00533764 File Offset: 0x00531964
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

		// Token: 0x060023FD RID: 9213 RVA: 0x005337EE File Offset: 0x005319EE
		private void OnLobbyCreated(LobbyCreated_t result, bool failure)
		{
			if (failure)
			{
				return;
			}
			SteamFriends.SetRichPresence("status", Language.GetTextValue("Social.StatusInGame"));
		}

		// Token: 0x060023FE RID: 9214 RVA: 0x0053380C File Offset: 0x00531A0C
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

		// Token: 0x060023FF RID: 9215 RVA: 0x00533950 File Offset: 0x00531B50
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

		// Token: 0x06002400 RID: 9216 RVA: 0x005339C8 File Offset: 0x00531BC8
		public bool ShouldBlockAsNotFriends(RemoteAddress remoteAddress)
		{
			SteamAddress steamAddress = remoteAddress as SteamAddress;
			return steamAddress != null && (this._mode & ServerMode.FriendsOfFriends) == ServerMode.None && SteamFriends.GetFriendRelationship(steamAddress.SteamId) != 3 && steamAddress.SteamId != SteamUser.GetSteamID();
		}

		// Token: 0x04001D54 RID: 7508
		private ServerMode _mode;

		// Token: 0x04001D55 RID: 7509
		private Callback<P2PSessionRequest_t> _p2pSessionRequest;

		// Token: 0x04001D56 RID: 7510
		private bool _acceptingClients;

		// Token: 0x04001D57 RID: 7511
		private SocketConnectionAccepted _connectionAcceptedCallback;
	}
}
