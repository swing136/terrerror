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
	// Token: 0x0200031A RID: 794
	public class NetServerSocialModule : NetSocialModule
	{
		// Token: 0x06002653 RID: 9811 RVA: 0x00556538 File Offset: 0x00554738
		public NetServerSocialModule()
		{
			this._lobby._lobbyCreatedExternalCallback = new Action<RailID>(this.OnLobbyCreated);
		}

		// Token: 0x06002654 RID: 9812 RVA: 0x0000B7AA File Offset: 0x000099AA
		private void BroadcastConnectedUsers()
		{
		}

		// Token: 0x06002655 RID: 9813 RVA: 0x00556578 File Offset: 0x00554778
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

		// Token: 0x06002656 RID: 9814 RVA: 0x005565D4 File Offset: 0x005547D4
		private void TerminateRemotePlayerSession(RailID remote_id)
		{
			IRailPlayer railPlayer = rail_api.RailFactory().RailPlayer();
			if (railPlayer != null)
			{
				railPlayer.TerminateSessionOfPlayer(remote_id);
			}
		}

		// Token: 0x06002657 RID: 9815 RVA: 0x005565F8 File Offset: 0x005547F8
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

		// Token: 0x06002658 RID: 9816 RVA: 0x00556628 File Offset: 0x00554828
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

		// Token: 0x06002659 RID: 9817 RVA: 0x00556658 File Offset: 0x00554858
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

		// Token: 0x0600265A RID: 9818 RVA: 0x005566BA File Offset: 0x005548BA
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

		// Token: 0x0600265B RID: 9819 RVA: 0x005566F0 File Offset: 0x005548F0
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

		// Token: 0x0600265C RID: 9820 RVA: 0x005567D0 File Offset: 0x005549D0
		private void OnCreateSessionFailed(CreateSessionFailed data)
		{
			WeGameHelper.WriteDebugString("CreateSessionFailed, local:{0}, remote:{1}", new object[]
			{
				data.local_peer.id_,
				data.remote_peer.id_
			});
			this.CloseAndUpdateUserState(data.remote_peer);
		}

		// Token: 0x0600265D RID: 9821 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void UpdateSessionMetaData()
		{
		}

		// Token: 0x0600265E RID: 9822 RVA: 0x00556820 File Offset: 0x00554A20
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

		// Token: 0x0600265F RID: 9823 RVA: 0x0055684C File Offset: 0x00554A4C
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

		// Token: 0x06002660 RID: 9824 RVA: 0x00556873 File Offset: 0x00554A73
		private void UpdateFriendList(WeGameFriendListInfo friendListInfo)
		{
			this._wegameFriendList = friendListInfo._friendList;
			WeGameHelper.WriteDebugString("On update friend list - " + this.DumpFriendListString(friendListInfo._friendList), new object[0]);
		}

		// Token: 0x06002661 RID: 9825 RVA: 0x005568A4 File Offset: 0x00554AA4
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

		// Token: 0x06002662 RID: 9826 RVA: 0x0055690C File Offset: 0x00554B0C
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

		// Token: 0x06002663 RID: 9827 RVA: 0x005569C4 File Offset: 0x00554BC4
		private bool IsActiveUser(RailID user)
		{
			return this._connectionStateMap.ContainsKey(user) && this._connectionStateMap[user] > NetSocialModule.ConnectionState.Inactive;
		}

		// Token: 0x06002664 RID: 9828 RVA: 0x005569E8 File Offset: 0x00554BE8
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

		// Token: 0x06002665 RID: 9829 RVA: 0x00556A44 File Offset: 0x00554C44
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

		// Token: 0x06002666 RID: 9830 RVA: 0x00556B14 File Offset: 0x00554D14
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

		// Token: 0x06002667 RID: 9831 RVA: 0x00556B70 File Offset: 0x00554D70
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

		// Token: 0x06002668 RID: 9832 RVA: 0x00556BD8 File Offset: 0x00554DD8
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

		// Token: 0x06002669 RID: 9833 RVA: 0x00556C5C File Offset: 0x00554E5C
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

		// Token: 0x0600266A RID: 9834 RVA: 0x00556D14 File Offset: 0x00554F14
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

		// Token: 0x0600266B RID: 9835 RVA: 0x00556D74 File Offset: 0x00554F74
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

		// Token: 0x0600266C RID: 9836 RVA: 0x00556EC3 File Offset: 0x005550C3
		public override ulong GetLobbyId()
		{
			return this._serverID.id_;
		}

		// Token: 0x0600266D RID: 9837 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void OpenInviteInterface()
		{
		}

		// Token: 0x0600266E RID: 9838 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void CancelJoin()
		{
		}

		// Token: 0x0600266F RID: 9839 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public override bool CanInvite()
		{
			return false;
		}

		// Token: 0x06002670 RID: 9840 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void LaunchLocalServer(Process process, ServerMode mode)
		{
		}

		// Token: 0x06002671 RID: 9841 RVA: 0x00556ED0 File Offset: 0x005550D0
		public override bool StartListening(SocketConnectionAccepted callback)
		{
			this._acceptingClients = true;
			this._connectionAcceptedCallback = callback;
			return false;
		}

		// Token: 0x06002672 RID: 9842 RVA: 0x00556EE1 File Offset: 0x005550E1
		public override void StopListening()
		{
			this._acceptingClients = false;
		}

		// Token: 0x06002673 RID: 9843 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Connect(RemoteAddress address)
		{
		}

		// Token: 0x06002674 RID: 9844 RVA: 0x00556EEC File Offset: 0x005550EC
		public override void Close(RemoteAddress address)
		{
			RailID remote_peer = base.RemoteAddressToRailId(address);
			this.CloseAndUpdateUserState(remote_peer);
		}

		// Token: 0x04001F2D RID: 7981
		private SocketConnectionAccepted _connectionAcceptedCallback;

		// Token: 0x04001F2E RID: 7982
		private bool _acceptingClients;

		// Token: 0x04001F2F RID: 7983
		private ServerMode _mode;

		// Token: 0x04001F30 RID: 7984
		private RailCallBackHelper _callbackHelper = new RailCallBackHelper();

		// Token: 0x04001F31 RID: 7985
		private MessageDispatcherClient _client = new MessageDispatcherClient();

		// Token: 0x04001F32 RID: 7986
		private bool _serverConnected;

		// Token: 0x04001F33 RID: 7987
		private RailID _serverID = new RailID();

		// Token: 0x04001F34 RID: 7988
		private Action _ipcConnetedAction;

		// Token: 0x04001F35 RID: 7989
		private List<RailFriendInfo> _wegameFriendList;
	}
}
