using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using rail;
using Terraria.Localization;
using Terraria.Net;
using Terraria.Net.Sockets;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002C7 RID: 711
	public class NetServerSocialModule : NetSocialModule
	{
		// Token: 0x0600229F RID: 8863 RVA: 0x0052EE74 File Offset: 0x0052D074
		public NetServerSocialModule()
		{
			this._lobby._lobbyCreatedExternalCallback = new Action<RailID>(this.OnLobbyCreated);
		}

		// Token: 0x060022A0 RID: 8864 RVA: 0x0001997E File Offset: 0x00017B7E
		private void BroadcastConnectedUsers()
		{
		}

		// Token: 0x060022A1 RID: 8865 RVA: 0x0052EEB4 File Offset: 0x0052D0B4
		private bool AcceptAnUserSession(RailID local_peer, RailID remote_peer)
		{
			bool result = false;
			WeGameHelper.WriteDebugString("AcceptAnUserSession server:" + local_peer.id_.ToString() + " remote:" + remote_peer.id_.ToString(), new object[0]);
			IRailNetwork railNetwork = rail_api.RailFactory().RailNetworkHelper();
			if (railNetwork != null)
			{
				result = (railNetwork.AcceptSessionRequest(local_peer, remote_peer) == 0);
			}
			return result;
		}

		// Token: 0x060022A2 RID: 8866 RVA: 0x0052EF10 File Offset: 0x0052D110
		private void TerminateRemotePlayerSession(RailID remote_id)
		{
			IRailPlayer railPlayer = rail_api.RailFactory().RailPlayer();
			if (railPlayer != null)
			{
				railPlayer.TerminateSessionOfPlayer(remote_id);
			}
		}

		// Token: 0x060022A3 RID: 8867 RVA: 0x0052EF34 File Offset: 0x0052D134
		private bool CloseNetWorkSession(RailID remote_peer)
		{
			bool result = false;
			IRailNetwork railNetwork = rail_api.RailFactory().RailNetworkHelper();
			if (railNetwork != null)
			{
				result = (railNetwork.CloseSession(this._serverID, remote_peer) == 0);
			}
			return result;
		}

		// Token: 0x060022A4 RID: 8868 RVA: 0x0052EF64 File Offset: 0x0052D164
		private RailID GetServerID()
		{
			RailID railID = null;
			IRailGameServer server = this._lobby.GetServer();
			if (server != null)
			{
				railID = server.GetGameServerRailID();
			}
			return railID ?? new RailID();
		}

		// Token: 0x060022A5 RID: 8869 RVA: 0x0052EF94 File Offset: 0x0052D194
		private void CloseAndUpdateUserState(RailID remote_peer)
		{
			if (!this._connectionStateMap.ContainsKey(remote_peer))
			{
				return;
			}
			WeGameHelper.WriteDebugString("CloseAndUpdateUserState, remote:{0}", new object[]
			{
				remote_peer.id_
			});
			this.TerminateRemotePlayerSession(remote_peer);
			this.CloseNetWorkSession(remote_peer);
			this._connectionStateMap[remote_peer] = NetSocialModule.ConnectionState.Inactive;
			this._reader.ClearUser(remote_peer);
		}

		// Token: 0x060022A6 RID: 8870 RVA: 0x0052EFF6 File Offset: 0x0052D1F6
		public void OnConnected()
		{
			this._serverConnected = true;
			if (this._ipcConnetedAction != null)
			{
				this._ipcConnetedAction();
			}
			this._ipcConnetedAction = null;
			WeGameHelper.WriteDebugString("IPC connected", new object[0]);
		}

		// Token: 0x060022A7 RID: 8871 RVA: 0x0052F02C File Offset: 0x0052D22C
		private void OnCreateSessionRequest(CreateSessionRequest data)
		{
			if (!this._acceptingClients)
			{
				WeGameHelper.WriteDebugString(" - Ignoring connection from " + data.remote_peer.id_ + " while _acceptionClients is false.", new object[0]);
				return;
			}
			if ((this._mode & ServerMode.FriendsOfFriends) == ServerMode.None && !this.IsWeGameFriend(data.remote_peer))
			{
				WeGameHelper.WriteDebugString("Ignoring connection from " + data.remote_peer.id_ + ". Friends of friends is disabled.", new object[0]);
				return;
			}
			WeGameHelper.WriteDebugString("pass wegame friend check", new object[0]);
			this.AcceptAnUserSession(data.local_peer, data.remote_peer);
			this._connectionStateMap[data.remote_peer] = NetSocialModule.ConnectionState.Authenticating;
			if (this._connectionAcceptedCallback != null)
			{
				this._connectionAcceptedCallback(new SocialSocket(new WeGameAddress(data.remote_peer, "")));
			}
		}

		// Token: 0x060022A8 RID: 8872 RVA: 0x0052F10C File Offset: 0x0052D30C
		private void OnCreateSessionFailed(CreateSessionFailed data)
		{
			WeGameHelper.WriteDebugString("CreateSessionFailed, local:{0}, remote:{1}", new object[]
			{
				data.local_peer.id_,
				data.remote_peer.id_
			});
			this.CloseAndUpdateUserState(data.remote_peer);
		}

		// Token: 0x060022A9 RID: 8873 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void UpdateSessionMetaData()
		{
		}

		// Token: 0x060022AA RID: 8874 RVA: 0x0052F15C File Offset: 0x0052D35C
		private bool GetRailFriendList(List<RailFriendInfo> list)
		{
			bool result = false;
			IRailFriends railFriends = rail_api.RailFactory().RailFriends();
			if (railFriends != null)
			{
				result = (railFriends.GetFriendsList(list) == 0);
			}
			return result;
		}

		// Token: 0x060022AB RID: 8875 RVA: 0x0052F188 File Offset: 0x0052D388
		private void OnWegameMessage(IPCMessage message)
		{
			IPCMessageType cmd = message.GetCmd();
			if (cmd == IPCMessageType.IPCMessageTypeNotifyFriendList)
			{
				WeGameFriendListInfo friendListInfo;
				message.Parse<WeGameFriendListInfo>(out friendListInfo);
				this.UpdateFriendList(friendListInfo);
			}
		}

		// Token: 0x060022AC RID: 8876 RVA: 0x0052F1AF File Offset: 0x0052D3AF
		private void UpdateFriendList(WeGameFriendListInfo friendListInfo)
		{
			this._wegameFriendList = friendListInfo._friendList;
			WeGameHelper.WriteDebugString("On update friend list - " + this.DumpFriendListString(friendListInfo._friendList), new object[0]);
		}

		// Token: 0x060022AD RID: 8877 RVA: 0x0052F1E0 File Offset: 0x0052D3E0
		private bool IsWeGameFriend(RailID id)
		{
			bool result = false;
			if (this._wegameFriendList != null)
			{
				using (List<RailFriendInfo>.Enumerator enumerator = this._wegameFriendList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.friend_rail_id == id)
						{
							result = true;
							break;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060022AE RID: 8878 RVA: 0x0052F248 File Offset: 0x0052D448
		private string DumpFriendListString(List<RailFriendInfo> list)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (RailFriendInfo railFriendInfo in list)
			{
				stringBuilder.AppendLine(string.Format("friend_id: {0}, type: {1}, online: {2}, playing: {3}", new object[]
				{
					railFriendInfo.friend_rail_id.id_,
					railFriendInfo.friend_type,
					railFriendInfo.online_state.friend_online_state.ToString(),
					railFriendInfo.online_state.game_define_game_playing_state
				}));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x0052F300 File Offset: 0x0052D500
		private bool IsActiveUser(RailID user)
		{
			return this._connectionStateMap.ContainsKey(user) && this._connectionStateMap[user] > NetSocialModule.ConnectionState.Inactive;
		}

		// Token: 0x060022B0 RID: 8880 RVA: 0x0052F324 File Offset: 0x0052D524
		private void UpdateUserStateBySessionAuthResult(GameServerStartSessionWithPlayerResponse data)
		{
			RailID remote_rail_id = data.remote_rail_id;
			RailResult result = data.result;
			if (this._connectionStateMap.ContainsKey(remote_rail_id))
			{
				if (result == null)
				{
					WeGameHelper.WriteDebugString("UpdateUserStateBySessionAuthResult Auth Success", new object[0]);
					this.BroadcastConnectedUsers();
					return;
				}
				WeGameHelper.WriteDebugString("UpdateUserStateBySessionAuthResult Auth Failed", new object[0]);
				this.CloseAndUpdateUserState(remote_rail_id);
			}
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x0052F380 File Offset: 0x0052D580
		private bool TryAuthUserByRecvData(RailID user, byte[] data, int length)
		{
			WeGameHelper.WriteDebugString("TryAuthUserByRecvData user:{0}", new object[]
			{
				user.id_
			});
			if (length < 3)
			{
				WeGameHelper.WriteDebugString("Failed to validate authentication packet: Too short. (Length: " + length + ")", new object[0]);
				return false;
			}
			int num = (int)data[1] << 8 | (int)data[0];
			if (num != length)
			{
				WeGameHelper.WriteDebugString(string.Concat(new object[]
				{
					"Failed to validate authentication packet: Packet size mismatch. (",
					num,
					"!=",
					length,
					")"
				}), new object[0]);
				return false;
			}
			if (data[2] != 93)
			{
				WeGameHelper.WriteDebugString("Failed to validate authentication packet: Packet type is not correct. (Type: " + data[2] + ")", new object[0]);
				return false;
			}
			return true;
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x0052F450 File Offset: 0x0052D650
		private bool OnPacketRead(byte[] data, int size, RailID user)
		{
			if (!this.IsActiveUser(user))
			{
				WeGameHelper.WriteDebugString("OnPacketRead IsActiveUser false", new object[0]);
				return false;
			}
			NetSocialModule.ConnectionState connectionState = this._connectionStateMap[user];
			if (connectionState == NetSocialModule.ConnectionState.Authenticating)
			{
				if (!this.TryAuthUserByRecvData(user, data, size))
				{
					this.CloseAndUpdateUserState(user);
				}
				else
				{
					this.OnAuthSuccess(user);
				}
				return false;
			}
			return connectionState == NetSocialModule.ConnectionState.Connected;
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x0052F4AC File Offset: 0x0052D6AC
		private void OnAuthSuccess(RailID remote_peer)
		{
			if (!this._connectionStateMap.ContainsKey(remote_peer))
			{
				return;
			}
			this._connectionStateMap[remote_peer] = NetSocialModule.ConnectionState.Connected;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = (byte)(num & 255);
			array[1] = (byte)(num >> 8 & 255);
			array[2] = 93;
			rail_api.RailFactory().RailNetworkHelper().SendReliableData(this._serverID, remote_peer, array, (uint)num);
		}

		// Token: 0x060022B4 RID: 8884 RVA: 0x0052F514 File Offset: 0x0052D714
		public void OnRailEvent(RAILEventID event_id, EventBase data)
		{
			WeGameHelper.WriteDebugString("OnRailEvent,id=" + event_id.ToString() + " ,result=" + data.result.ToString(), new object[0]);
			if (event_id == 3006)
			{
				this.UpdateUserStateBySessionAuthResult((GameServerStartSessionWithPlayerResponse)data);
				return;
			}
			if (event_id == 16001)
			{
				this.OnCreateSessionRequest((CreateSessionRequest)data);
				return;
			}
			if (event_id != 16002)
			{
				return;
			}
			this.OnCreateSessionFailed((CreateSessionFailed)data);
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x0052F598 File Offset: 0x0052D798
		private void OnLobbyCreated(RailID lobbyID)
		{
			WeGameHelper.WriteDebugString("SetLocalPeer: {0}", new object[]
			{
				lobbyID.id_
			});
			this._reader.SetLocalPeer(lobbyID);
			this._writer.SetLocalPeer(lobbyID);
			this._serverID = lobbyID;
			Action action = delegate()
			{
				ReportServerID t = new ReportServerID
				{
					_serverID = lobbyID.id_.ToString()
				};
				IPCMessage ipcmessage = new IPCMessage();
				ipcmessage.Build<ReportServerID>(IPCMessageType.IPCMessageTypeReportServerID, t);
				WeGameHelper.WriteDebugString("Send serverID to game client - " + this._client.SendMessage(ipcmessage).ToString(), new object[0]);
			};
			if (this._serverConnected)
			{
				action();
				return;
			}
			this._ipcConnetedAction = (Action)Delegate.Combine(this._ipcConnetedAction, action);
			WeGameHelper.WriteDebugString("report server id fail, no connection", new object[0]);
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x0052F650 File Offset: 0x0052D850
		private void RegisterRailEvent()
		{
			foreach (RAILEventID raileventID in new RAILEventID[]
			{
				16001,
				16002,
				3006,
				3005
			})
			{
				this._callbackHelper.RegisterCallback(raileventID, new RailEventCallBackHandler(this.OnRailEvent));
			}
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x0052F6B0 File Offset: 0x0052D8B0
		public override void Initialize()
		{
			base.Initialize();
			this._mode |= ServerMode.Lobby;
			this.RegisterRailEvent();
			this._reader.SetReadEvent(new WeGameP2PReader.OnReadEvent(this.OnPacketRead));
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
						this._lobby.Create(false);
					}
				}
				else
				{
					this._lobby.Create(true);
				}
			}
			if (Program.LaunchParameters.ContainsKey("-friendsoffriends"))
			{
				this._mode |= ServerMode.FriendsOfFriends;
			}
			this._client.Init("WeGame.Terraria.Message.Client", "WeGame.Terraria.Message.Server");
			this._client.OnConnected += this.OnConnected;
			this._client.OnMessage += this.OnWegameMessage;
			CoreSocialModule.OnTick += this._client.Tick;
			this._client.Start();
		}

		// Token: 0x060022B8 RID: 8888 RVA: 0x0052F7FF File Offset: 0x0052D9FF
		public override ulong GetLobbyId()
		{
			return this._serverID.id_;
		}

		// Token: 0x060022B9 RID: 8889 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void OpenInviteInterface()
		{
		}

		// Token: 0x060022BA RID: 8890 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void CancelJoin()
		{
		}

		// Token: 0x060022BB RID: 8891 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public override bool CanInvite()
		{
			return false;
		}

		// Token: 0x060022BC RID: 8892 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void LaunchLocalServer(Process process, ServerMode mode)
		{
		}

		// Token: 0x060022BD RID: 8893 RVA: 0x0052F80C File Offset: 0x0052DA0C
		public override bool StartListening(SocketConnectionAccepted callback)
		{
			this._acceptingClients = true;
			this._connectionAcceptedCallback = callback;
			return false;
		}

		// Token: 0x060022BE RID: 8894 RVA: 0x0052F81D File Offset: 0x0052DA1D
		public override void StopListening()
		{
			this._acceptingClients = false;
		}

		// Token: 0x060022BF RID: 8895 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Connect(RemoteAddress address)
		{
		}

		// Token: 0x060022C0 RID: 8896 RVA: 0x0052F828 File Offset: 0x0052DA28
		public override void Close(RemoteAddress address)
		{
			RailID remote_peer = base.RemoteAddressToRailId(address);
			this.CloseAndUpdateUserState(remote_peer);
		}

		// Token: 0x04001CBA RID: 7354
		private SocketConnectionAccepted _connectionAcceptedCallback;

		// Token: 0x04001CBB RID: 7355
		private bool _acceptingClients;

		// Token: 0x04001CBC RID: 7356
		private ServerMode _mode;

		// Token: 0x04001CBD RID: 7357
		private RailCallBackHelper _callbackHelper = new RailCallBackHelper();

		// Token: 0x04001CBE RID: 7358
		private MessageDispatcherClient _client = new MessageDispatcherClient();

		// Token: 0x04001CBF RID: 7359
		private bool _serverConnected;

		// Token: 0x04001CC0 RID: 7360
		private RailID _serverID = new RailID();

		// Token: 0x04001CC1 RID: 7361
		private Action _ipcConnetedAction;

		// Token: 0x04001CC2 RID: 7362
		private List<RailFriendInfo> _wegameFriendList;
	}
}
