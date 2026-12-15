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
	// Token: 0x02000317 RID: 791
	public class NetClientSocialModule : NetSocialModule
	{
		// Token: 0x06002622 RID: 9762 RVA: 0x0055564C File Offset: 0x0055384C
		private void OnIPCClientAccess()
		{
			WeGameHelper.WriteDebugString("IPC client access", new object[0]);
			this.SendFriendListToLocalServer();
		}

		// Token: 0x06002623 RID: 9763 RVA: 0x00555668 File Offset: 0x00553868
		private void LazyCreateWeGameMsgServer()
		{
			if (this._msgServer == null)
			{
				this._msgServer = new MessageDispatcherServer();
				this._msgServer.Init("WeGame.Terraria.Message.Server");
				this._msgServer.OnMessage += this.OnWegameMessage;
				this._msgServer.OnIPCClientAccess += this.OnIPCClientAccess;
				CoreSocialModule.OnTick += this._msgServer.Tick;
				this._msgServer.Start();
			}
		}

		// Token: 0x06002624 RID: 9764 RVA: 0x005556E8 File Offset: 0x005538E8
		private void OnWegameMessage(IPCMessage message)
		{
			if (message.GetCmd() == IPCMessageType.IPCMessageTypeReportServerID)
			{
				ReportServerID reportServerID;
				message.Parse<ReportServerID>(out reportServerID);
				this.OnReportServerID(reportServerID);
			}
		}

		// Token: 0x06002625 RID: 9765 RVA: 0x0055570E File Offset: 0x0055390E
		private void OnReportServerID(ReportServerID reportServerID)
		{
			WeGameHelper.WriteDebugString("OnReportServerID - " + reportServerID._serverID, new object[0]);
			this.AsyncSetMyMetaData(this._serverIDMedataKey, reportServerID._serverID);
			this.AsyncSetInviteCommandLine(reportServerID._serverID);
		}

		// Token: 0x06002626 RID: 9766 RVA: 0x0055574C File Offset: 0x0055394C
		public override void Initialize()
		{
			base.Initialize();
			this.RegisterRailEvent();
			this.AsyncGetFriendsInfo();
			this._reader.SetReadEvent(new WeGameP2PReader.OnReadEvent(this.OnPacketRead));
			this._reader.SetLocalPeer(base.GetLocalPeer());
			this._writer.SetLocalPeer(base.GetLocalPeer());
			Main.OnEngineLoad += this.CheckParameters;
		}

		// Token: 0x06002627 RID: 9767 RVA: 0x005557B5 File Offset: 0x005539B5
		private void AsyncSetInviteCommandLine(string cmdline)
		{
			rail_api.RailFactory().RailFriends().AsyncSetInviteCommandLine(cmdline, "");
		}

		// Token: 0x06002628 RID: 9768 RVA: 0x005557D0 File Offset: 0x005539D0
		private void AsyncSetMyMetaData(string key, string value)
		{
			List<RailKeyValue> list = new List<RailKeyValue>();
			list.Add(new RailKeyValue
			{
				key = key,
				value = value
			});
			rail_api.RailFactory().RailFriends().AsyncSetMyMetadata(list, "");
		}

		// Token: 0x06002629 RID: 9769 RVA: 0x00555814 File Offset: 0x00553A14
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

		// Token: 0x0600262A RID: 9770 RVA: 0x005558E4 File Offset: 0x00553AE4
		private bool OnPacketRead(byte[] data, int size, RailID user)
		{
			if (!this._connectionStateMap.ContainsKey(user))
			{
				return false;
			}
			NetSocialModule.ConnectionState connectionState = this._connectionStateMap[user];
			if (connectionState == NetSocialModule.ConnectionState.Authenticating)
			{
				if (!this.TryAuthUserByRecvData(user, data, size))
				{
					WeGameHelper.WriteDebugString(" Auth Server Ticket Failed", new object[0]);
					this.Close(user);
				}
				else
				{
					WeGameHelper.WriteDebugString("OnRailAuthSessionTicket Auth Success..", new object[0]);
					this.OnAuthSuccess(user);
				}
				return false;
			}
			return connectionState == NetSocialModule.ConnectionState.Connected;
		}

		// Token: 0x0600262B RID: 9771 RVA: 0x00555954 File Offset: 0x00553B54
		private void OnAuthSuccess(RailID remote_peer)
		{
			if (!this._connectionStateMap.ContainsKey(remote_peer))
			{
				return;
			}
			this._connectionStateMap[remote_peer] = NetSocialModule.ConnectionState.Connected;
			this.AsyncSetPlayWith(this._inviter_id);
			this.AsyncSetMyMetaData("status", Language.GetTextValue("Social.StatusInGame"));
			this.AsyncSetMyMetaData(this._serverIDMedataKey, remote_peer.id_.ToString());
			Main.clrInput();
			Netplay.ServerPassword = "";
			Main.GetInputText("", false);
			Main.autoPass = false;
			Netplay.OnConnectedToSocialServer(new SocialSocket(new WeGameAddress(remote_peer, this.GetFriendNickname(this._inviter_id))));
			WeGameHelper.WriteDebugString("OnConnectToSocialServer server:" + remote_peer.id_.ToString(), new object[0]);
		}

		// Token: 0x0600262C RID: 9772 RVA: 0x00555A14 File Offset: 0x00553C14
		private bool GetRailConnectIDFromCmdLine(RailID server_id)
		{
			foreach (string text in Environment.GetCommandLineArgs())
			{
				string text2 = "--rail_connect_cmd=";
				int num = text.IndexOf(text2);
				if (num != -1)
				{
					ulong id_ = 0UL;
					if (ulong.TryParse(text.Substring(num + text2.Length), out id_))
					{
						server_id.id_ = id_;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600262D RID: 9773 RVA: 0x00555A74 File Offset: 0x00553C74
		private void CheckParameters()
		{
			RailID server_id = new RailID();
			if (this.GetRailConnectIDFromCmdLine(server_id))
			{
				if (server_id.IsValid())
				{
					Main.OpenPlayerSelectFromNet(delegate
					{
						Main.menuMode = 882;
						Main.statusText = Language.GetTextValue("Social.Joining");
						WeGameHelper.WriteDebugString(" CheckParameters， lobby.join", new object[0]);
						this.JoinServer(server_id);
					});
					return;
				}
				WeGameHelper.WriteDebugString("Invalid RailID passed to +connect_lobby", new object[0]);
			}
		}

		// Token: 0x0600262E RID: 9774 RVA: 0x00555AD8 File Offset: 0x00553CD8
		public override void LaunchLocalServer(Process process, ServerMode mode)
		{
			if (this._lobby.State != LobbyState.Inactive)
			{
				this._lobby.Leave();
			}
			this.LazyCreateWeGameMsgServer();
			ProcessStartInfo startInfo = process.StartInfo;
			startInfo.Arguments = startInfo.Arguments + " -wegame -localwegameid " + base.GetLocalPeer().id_;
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
			string str;
			rail_api.RailFactory().RailUtils().GetLaunchAppParameters(2, ref str);
			ProcessStartInfo startInfo5 = process.StartInfo;
			startInfo5.Arguments = startInfo5.Arguments + " " + str;
			WeGameHelper.WriteDebugString("LaunchLocalServer,cmd_line:" + process.StartInfo.Arguments, new object[0]);
			this.AsyncSetMyMetaData("status", Language.GetTextValue("Social.StatusInGame"));
			Netplay.OnDisconnect += this.OnDisconnect;
			process.Start();
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x00555C13 File Offset: 0x00553E13
		public override void Shutdown()
		{
			this.AsyncSetInviteCommandLine("");
			this.CleanMyMetaData();
			this.UnRegisterRailEvent();
			base.Shutdown();
		}

		// Token: 0x06002630 RID: 9776 RVA: 0x0052C8C3 File Offset: 0x0052AAC3
		public override ulong GetLobbyId()
		{
			return 0UL;
		}

		// Token: 0x06002631 RID: 9777 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public override bool StartListening(SocketConnectionAccepted callback)
		{
			return false;
		}

		// Token: 0x06002632 RID: 9778 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void StopListening()
		{
		}

		// Token: 0x06002633 RID: 9779 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void UpdateSessionMetaData()
		{
		}

		// Token: 0x06002634 RID: 9780 RVA: 0x00555C34 File Offset: 0x00553E34
		public override void Close(RemoteAddress address)
		{
			this.CleanMyMetaData();
			RailID remote_peer = base.RemoteAddressToRailId(address);
			this.Close(remote_peer);
		}

		// Token: 0x06002635 RID: 9781 RVA: 0x00555C56 File Offset: 0x00553E56
		public override bool CanInvite()
		{
			return (this._hasLocalHost || this._lobby.State == LobbyState.Active || Main.LobbyId != 0UL) && Main.netMode != 0;
		}

		// Token: 0x06002636 RID: 9782 RVA: 0x00555C7F File Offset: 0x00553E7F
		public override void OpenInviteInterface()
		{
			this._lobby.OpenInviteOverlay();
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x00555C8C File Offset: 0x00553E8C
		private void Close(RailID remote_peer)
		{
			if (!this._connectionStateMap.ContainsKey(remote_peer))
			{
				return;
			}
			WeGameHelper.WriteDebugString("CloseRemotePeer, remote:{0}", new object[]
			{
				remote_peer.id_
			});
			rail_api.RailFactory().RailNetworkHelper().CloseSession(base.GetLocalPeer(), remote_peer);
			this._connectionStateMap[remote_peer] = NetSocialModule.ConnectionState.Inactive;
			this._lobby.Leave();
			this._reader.ClearUser(remote_peer);
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Connect(RemoteAddress address)
		{
		}

		// Token: 0x06002639 RID: 9785 RVA: 0x00555D01 File Offset: 0x00553F01
		public override void CancelJoin()
		{
			if (this._lobby.State != LobbyState.Inactive)
			{
				this._lobby.Leave();
			}
		}

		// Token: 0x0600263A RID: 9786 RVA: 0x00555D1C File Offset: 0x00553F1C
		private void RegisterRailEvent()
		{
			foreach (RAILEventID raileventID in new RAILEventID[]
			{
				16001,
				16002,
				13503,
				13501,
				12003,
				12002,
				12010
			})
			{
				this._callbackHelper.RegisterCallback(raileventID, new RailEventCallBackHandler(this.OnRailEvent));
			}
		}

		// Token: 0x0600263B RID: 9787 RVA: 0x00555D92 File Offset: 0x00553F92
		private void UnRegisterRailEvent()
		{
			this._callbackHelper.UnregisterAllCallback();
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x00555DA0 File Offset: 0x00553FA0
		public void OnRailEvent(RAILEventID id, EventBase data)
		{
			WeGameHelper.WriteDebugString("OnRailEvent,id=" + id.ToString() + " ,result=" + data.result.ToString(), new object[0]);
			if (id <= 12010)
			{
				if (id == 12002)
				{
					this.OnRailSetMetaData((RailFriendsSetMetadataResult)data);
					return;
				}
				if (id == 12003)
				{
					this.OnGetFriendMetaData((RailFriendsGetMetadataResult)data);
					return;
				}
				if (id != 12010)
				{
					return;
				}
				this.OnFriendlistChange((RailFriendsListChanged)data);
				return;
			}
			else if (id <= 13503)
			{
				if (id == 13501)
				{
					this.OnRailGetUsersInfo((RailUsersInfoData)data);
					return;
				}
				if (id != 13503)
				{
					return;
				}
				this.OnRailRespondInvation((RailUsersRespondInvitation)data);
				return;
			}
			else
			{
				if (id == 16001)
				{
					this.OnRailCreateSessionRequest((CreateSessionRequest)data);
					return;
				}
				if (id != 16002)
				{
					return;
				}
				this.OnRailCreateSessionFailed((CreateSessionFailed)data);
				return;
			}
		}

		// Token: 0x0600263D RID: 9789 RVA: 0x00555E8C File Offset: 0x0055408C
		private string DumpMataDataString(List<RailKeyValueResult> list)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (RailKeyValueResult railKeyValueResult in list)
			{
				stringBuilder.Append("key: " + railKeyValueResult.key + " value: " + railKeyValueResult.value);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600263E RID: 9790 RVA: 0x00555F04 File Offset: 0x00554104
		private string GetValueByKey(string key, List<RailKeyValueResult> list)
		{
			string result = null;
			foreach (RailKeyValueResult railKeyValueResult in list)
			{
				if (railKeyValueResult.key == key)
				{
					result = railKeyValueResult.value;
					break;
				}
			}
			return result;
		}

		// Token: 0x0600263F RID: 9791 RVA: 0x00555F68 File Offset: 0x00554168
		private bool SendFriendListToLocalServer()
		{
			bool result = false;
			if (this._hasLocalHost)
			{
				List<RailFriendInfo> list = new List<RailFriendInfo>();
				if (this.GetRailFriendList(list))
				{
					WeGameFriendListInfo t = new WeGameFriendListInfo
					{
						_friendList = list
					};
					IPCMessage ipcmessage = new IPCMessage();
					ipcmessage.Build<WeGameFriendListInfo>(IPCMessageType.IPCMessageTypeNotifyFriendList, t);
					result = this._msgServer.SendMessage(ipcmessage);
					WeGameHelper.WriteDebugString("NotifyFriendListToServer: " + result.ToString(), new object[0]);
				}
			}
			return result;
		}

		// Token: 0x06002640 RID: 9792 RVA: 0x00555FD4 File Offset: 0x005541D4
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

		// Token: 0x06002641 RID: 9793 RVA: 0x00556000 File Offset: 0x00554200
		private void OnGetFriendMetaData(RailFriendsGetMetadataResult data)
		{
			if (data.result == null && data.friend_kvs.Count > 0)
			{
				WeGameHelper.WriteDebugString("OnGetFriendMetaData - " + this.DumpMataDataString(data.friend_kvs), new object[0]);
				string valueByKey = this.GetValueByKey(this._serverIDMedataKey, data.friend_kvs);
				if (valueByKey != null)
				{
					if (valueByKey.Length > 0)
					{
						RailID railID = new RailID();
						railID.id_ = ulong.Parse(valueByKey);
						if (railID.IsValid())
						{
							this.JoinServer(railID);
							return;
						}
						WeGameHelper.WriteDebugString("JoinServer failed, invalid server id", new object[0]);
						return;
					}
					else
					{
						WeGameHelper.WriteDebugString("can not find server id key", new object[0]);
					}
				}
			}
		}

		// Token: 0x06002642 RID: 9794 RVA: 0x005560AC File Offset: 0x005542AC
		private void JoinServer(RailID server_id)
		{
			WeGameHelper.WriteDebugString("JoinServer:{0}", new object[]
			{
				server_id.id_
			});
			this._connectionStateMap[server_id] = NetSocialModule.ConnectionState.Authenticating;
			int num = 3;
			byte[] array = new byte[num];
			array[0] = (byte)(num & 255);
			array[1] = (byte)(num >> 8 & 255);
			array[2] = 93;
			rail_api.RailFactory().RailNetworkHelper().SendReliableData(base.GetLocalPeer(), server_id, array, (uint)num);
		}

		// Token: 0x06002643 RID: 9795 RVA: 0x00556124 File Offset: 0x00554324
		private string GetFriendNickname(RailID rail_id)
		{
			if (this._player_info_list != null)
			{
				foreach (PlayerPersonalInfo playerPersonalInfo in this._player_info_list)
				{
					if (playerPersonalInfo.rail_id == rail_id)
					{
						return playerPersonalInfo.rail_name;
					}
				}
			}
			return "";
		}

		// Token: 0x06002644 RID: 9796 RVA: 0x00556198 File Offset: 0x00554398
		private void OnRailGetUsersInfo(RailUsersInfoData data)
		{
			this._player_info_list = data.user_info_list;
		}

		// Token: 0x06002645 RID: 9797 RVA: 0x005561A6 File Offset: 0x005543A6
		private void OnFriendlistChange(RailFriendsListChanged data)
		{
			if (this._hasLocalHost)
			{
				this.SendFriendListToLocalServer();
			}
		}

		// Token: 0x06002646 RID: 9798 RVA: 0x005561B8 File Offset: 0x005543B8
		private void AsyncGetFriendsInfo()
		{
			IRailFriends railFriends = rail_api.RailFactory().RailFriends();
			if (railFriends != null)
			{
				List<RailFriendInfo> list = new List<RailFriendInfo>();
				railFriends.GetFriendsList(list);
				List<RailID> list2 = new List<RailID>();
				foreach (RailFriendInfo railFriendInfo in list)
				{
					list2.Add(railFriendInfo.friend_rail_id);
				}
				railFriends.AsyncGetPersonalInfo(list2, "");
			}
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x0055623C File Offset: 0x0055443C
		private void AsyncSetPlayWith(RailID rail_id)
		{
			List<RailUserPlayedWith> list = new List<RailUserPlayedWith>();
			list.Add(new RailUserPlayedWith
			{
				rail_id = rail_id
			});
			IRailFriends railFriends = rail_api.RailFactory().RailFriends();
			if (railFriends != null)
			{
				railFriends.AsyncReportPlayedWithUserList(list, "");
			}
		}

		// Token: 0x06002648 RID: 9800 RVA: 0x0055627E File Offset: 0x0055447E
		private void OnRailSetMetaData(RailFriendsSetMetadataResult data)
		{
			WeGameHelper.WriteDebugString("OnRailSetMetaData - " + data.result.ToString(), new object[0]);
		}

		// Token: 0x06002649 RID: 9801 RVA: 0x005562A8 File Offset: 0x005544A8
		private void OnRailRespondInvation(RailUsersRespondInvitation data)
		{
			WeGameHelper.WriteDebugString(" request join game", new object[0]);
			if (this._lobby.State != LobbyState.Inactive)
			{
				this._lobby.Leave();
			}
			this._inviter_id = data.inviter_id;
			Main.OpenPlayerSelectFromNet(delegate
			{
				Main.menuMode = 882;
				Main.statusText = Language.GetTextValue("Social.JoiningFriend", this.GetFriendNickname(data.inviter_id));
				this.AsyncGetServerIDByOwener(data.inviter_id);
				WeGameHelper.WriteDebugString("inviter_id: " + data.inviter_id.id_, new object[0]);
			});
		}

		// Token: 0x0600264A RID: 9802 RVA: 0x00556314 File Offset: 0x00554514
		private void AsyncGetServerIDByOwener(RailID ownerID)
		{
			List<string> list = new List<string>();
			list.Add(this._serverIDMedataKey);
			IRailFriends railFriends = rail_api.RailFactory().RailFriends();
			if (railFriends != null)
			{
				railFriends.AsyncGetFriendMetadata(ownerID, list, "");
			}
		}

		// Token: 0x0600264B RID: 9803 RVA: 0x00556350 File Offset: 0x00554550
		private void OnRailCreateSessionRequest(CreateSessionRequest result)
		{
			WeGameHelper.WriteDebugString("OnRailCreateSessionRequest", new object[0]);
			if (this._connectionStateMap.ContainsKey(result.remote_peer) && this._connectionStateMap[result.remote_peer] != NetSocialModule.ConnectionState.Inactive)
			{
				WeGameHelper.WriteDebugString("AcceptSessionRequest, local{0}, remote:{1}", new object[]
				{
					result.local_peer.id_,
					result.remote_peer.id_
				});
				rail_api.RailFactory().RailNetworkHelper().AcceptSessionRequest(result.local_peer, result.remote_peer);
			}
		}

		// Token: 0x0600264C RID: 9804 RVA: 0x005563E8 File Offset: 0x005545E8
		private void OnRailCreateSessionFailed(CreateSessionFailed result)
		{
			WeGameHelper.WriteDebugString("OnRailCreateSessionFailed, CloseRemote: local:{0}, remote:{1}", new object[]
			{
				result.local_peer.id_,
				result.remote_peer.id_
			});
			this.Close(result.remote_peer);
		}

		// Token: 0x0600264D RID: 9805 RVA: 0x00556438 File Offset: 0x00554638
		private void CleanMyMetaData()
		{
			IRailFriends railFriends = rail_api.RailFactory().RailFriends();
			if (railFriends != null)
			{
				railFriends.AsyncClearAllMyMetadata("");
			}
		}

		// Token: 0x0600264E RID: 9806 RVA: 0x0055645F File Offset: 0x0055465F
		private void OnDisconnect()
		{
			this.CleanMyMetaData();
			this._hasLocalHost = false;
			Netplay.OnDisconnect -= this.OnDisconnect;
		}

		// Token: 0x04001F22 RID: 7970
		private RailCallBackHelper _callbackHelper = new RailCallBackHelper();

		// Token: 0x04001F23 RID: 7971
		private bool _hasLocalHost;

		// Token: 0x04001F24 RID: 7972
		private IPCServer server = new IPCServer();

		// Token: 0x04001F25 RID: 7973
		private readonly string _serverIDMedataKey = "terraria.serverid";

		// Token: 0x04001F26 RID: 7974
		private RailID _inviter_id = new RailID();

		// Token: 0x04001F27 RID: 7975
		private List<PlayerPersonalInfo> _player_info_list;

		// Token: 0x04001F28 RID: 7976
		private MessageDispatcherServer _msgServer;
	}
}
