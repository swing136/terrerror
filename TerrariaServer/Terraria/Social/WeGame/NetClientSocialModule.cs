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
	// Token: 0x020002C4 RID: 708
	public class NetClientSocialModule : NetSocialModule
	{
		// Token: 0x0600226E RID: 8814 RVA: 0x0052DF88 File Offset: 0x0052C188
		private void OnIPCClientAccess()
		{
			WeGameHelper.WriteDebugString("IPC client access", new object[0]);
			this.SendFriendListToLocalServer();
		}

		// Token: 0x0600226F RID: 8815 RVA: 0x0052DFA4 File Offset: 0x0052C1A4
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

		// Token: 0x06002270 RID: 8816 RVA: 0x0052E024 File Offset: 0x0052C224
		private void OnWegameMessage(IPCMessage message)
		{
			if (message.GetCmd() == IPCMessageType.IPCMessageTypeReportServerID)
			{
				ReportServerID reportServerID;
				message.Parse<ReportServerID>(out reportServerID);
				this.OnReportServerID(reportServerID);
			}
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x0052E04A File Offset: 0x0052C24A
		private void OnReportServerID(ReportServerID reportServerID)
		{
			WeGameHelper.WriteDebugString("OnReportServerID - " + reportServerID._serverID, new object[0]);
			this.AsyncSetMyMetaData(this._serverIDMedataKey, reportServerID._serverID);
			this.AsyncSetInviteCommandLine(reportServerID._serverID);
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x0052E088 File Offset: 0x0052C288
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

		// Token: 0x06002273 RID: 8819 RVA: 0x0052E0F1 File Offset: 0x0052C2F1
		private void AsyncSetInviteCommandLine(string cmdline)
		{
			rail_api.RailFactory().RailFriends().AsyncSetInviteCommandLine(cmdline, "");
		}

		// Token: 0x06002274 RID: 8820 RVA: 0x0052E10C File Offset: 0x0052C30C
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

		// Token: 0x06002275 RID: 8821 RVA: 0x0052E150 File Offset: 0x0052C350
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

		// Token: 0x06002276 RID: 8822 RVA: 0x0052E220 File Offset: 0x0052C420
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

		// Token: 0x06002277 RID: 8823 RVA: 0x0052E290 File Offset: 0x0052C490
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

		// Token: 0x06002278 RID: 8824 RVA: 0x0052E350 File Offset: 0x0052C550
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

		// Token: 0x06002279 RID: 8825 RVA: 0x0052E3B0 File Offset: 0x0052C5B0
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

		// Token: 0x0600227A RID: 8826 RVA: 0x0052E414 File Offset: 0x0052C614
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

		// Token: 0x0600227B RID: 8827 RVA: 0x0052E54F File Offset: 0x0052C74F
		public override void Shutdown()
		{
			this.AsyncSetInviteCommandLine("");
			this.CleanMyMetaData();
			this.UnRegisterRailEvent();
			base.Shutdown();
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x004F91D3 File Offset: 0x004F73D3
		public override ulong GetLobbyId()
		{
			return 0UL;
		}

		// Token: 0x0600227D RID: 8829 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public override bool StartListening(SocketConnectionAccepted callback)
		{
			return false;
		}

		// Token: 0x0600227E RID: 8830 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void StopListening()
		{
		}

		// Token: 0x0600227F RID: 8831 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void UpdateSessionMetaData()
		{
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x0052E570 File Offset: 0x0052C770
		public override void Close(RemoteAddress address)
		{
			this.CleanMyMetaData();
			RailID remote_peer = base.RemoteAddressToRailId(address);
			this.Close(remote_peer);
		}

		// Token: 0x06002281 RID: 8833 RVA: 0x0052E592 File Offset: 0x0052C792
		public override bool CanInvite()
		{
			return (this._hasLocalHost || this._lobby.State == LobbyState.Active || Main.LobbyId != 0UL) && Main.netMode != 0;
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x0052E5BB File Offset: 0x0052C7BB
		public override void OpenInviteInterface()
		{
			this._lobby.OpenInviteOverlay();
		}

		// Token: 0x06002283 RID: 8835 RVA: 0x0052E5C8 File Offset: 0x0052C7C8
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

		// Token: 0x06002284 RID: 8836 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Connect(RemoteAddress address)
		{
		}

		// Token: 0x06002285 RID: 8837 RVA: 0x0052E63D File Offset: 0x0052C83D
		public override void CancelJoin()
		{
			if (this._lobby.State != LobbyState.Inactive)
			{
				this._lobby.Leave();
			}
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x0052E658 File Offset: 0x0052C858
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

		// Token: 0x06002287 RID: 8839 RVA: 0x0052E6CE File Offset: 0x0052C8CE
		private void UnRegisterRailEvent()
		{
			this._callbackHelper.UnregisterAllCallback();
		}

		// Token: 0x06002288 RID: 8840 RVA: 0x0052E6DC File Offset: 0x0052C8DC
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

		// Token: 0x06002289 RID: 8841 RVA: 0x0052E7C8 File Offset: 0x0052C9C8
		private string DumpMataDataString(List<RailKeyValueResult> list)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (RailKeyValueResult railKeyValueResult in list)
			{
				stringBuilder.Append("key: " + railKeyValueResult.key + " value: " + railKeyValueResult.value);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600228A RID: 8842 RVA: 0x0052E840 File Offset: 0x0052CA40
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

		// Token: 0x0600228B RID: 8843 RVA: 0x0052E8A4 File Offset: 0x0052CAA4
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

		// Token: 0x0600228C RID: 8844 RVA: 0x0052E910 File Offset: 0x0052CB10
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

		// Token: 0x0600228D RID: 8845 RVA: 0x0052E93C File Offset: 0x0052CB3C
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

		// Token: 0x0600228E RID: 8846 RVA: 0x0052E9E8 File Offset: 0x0052CBE8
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

		// Token: 0x0600228F RID: 8847 RVA: 0x0052EA60 File Offset: 0x0052CC60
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

		// Token: 0x06002290 RID: 8848 RVA: 0x0052EAD4 File Offset: 0x0052CCD4
		private void OnRailGetUsersInfo(RailUsersInfoData data)
		{
			this._player_info_list = data.user_info_list;
		}

		// Token: 0x06002291 RID: 8849 RVA: 0x0052EAE2 File Offset: 0x0052CCE2
		private void OnFriendlistChange(RailFriendsListChanged data)
		{
			if (this._hasLocalHost)
			{
				this.SendFriendListToLocalServer();
			}
		}

		// Token: 0x06002292 RID: 8850 RVA: 0x0052EAF4 File Offset: 0x0052CCF4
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

		// Token: 0x06002293 RID: 8851 RVA: 0x0052EB78 File Offset: 0x0052CD78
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

		// Token: 0x06002294 RID: 8852 RVA: 0x0052EBBA File Offset: 0x0052CDBA
		private void OnRailSetMetaData(RailFriendsSetMetadataResult data)
		{
			WeGameHelper.WriteDebugString("OnRailSetMetaData - " + data.result.ToString(), new object[0]);
		}

		// Token: 0x06002295 RID: 8853 RVA: 0x0052EBE4 File Offset: 0x0052CDE4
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

		// Token: 0x06002296 RID: 8854 RVA: 0x0052EC50 File Offset: 0x0052CE50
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

		// Token: 0x06002297 RID: 8855 RVA: 0x0052EC8C File Offset: 0x0052CE8C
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

		// Token: 0x06002298 RID: 8856 RVA: 0x0052ED24 File Offset: 0x0052CF24
		private void OnRailCreateSessionFailed(CreateSessionFailed result)
		{
			WeGameHelper.WriteDebugString("OnRailCreateSessionFailed, CloseRemote: local:{0}, remote:{1}", new object[]
			{
				result.local_peer.id_,
				result.remote_peer.id_
			});
			this.Close(result.remote_peer);
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x0052ED74 File Offset: 0x0052CF74
		private void CleanMyMetaData()
		{
			IRailFriends railFriends = rail_api.RailFactory().RailFriends();
			if (railFriends != null)
			{
				railFriends.AsyncClearAllMyMetadata("");
			}
		}

		// Token: 0x0600229A RID: 8858 RVA: 0x0052ED9B File Offset: 0x0052CF9B
		private void OnDisconnect()
		{
			this.CleanMyMetaData();
			this._hasLocalHost = false;
			Netplay.OnDisconnect -= this.OnDisconnect;
		}

		// Token: 0x04001CAF RID: 7343
		private RailCallBackHelper _callbackHelper = new RailCallBackHelper();

		// Token: 0x04001CB0 RID: 7344
		private bool _hasLocalHost;

		// Token: 0x04001CB1 RID: 7345
		private IPCServer server = new IPCServer();

		// Token: 0x04001CB2 RID: 7346
		private readonly string _serverIDMedataKey = "terraria.serverid";

		// Token: 0x04001CB3 RID: 7347
		private RailID _inviter_id = new RailID();

		// Token: 0x04001CB4 RID: 7348
		private List<PlayerPersonalInfo> _player_info_list;

		// Token: 0x04001CB5 RID: 7349
		private MessageDispatcherServer _msgServer;
	}
}
