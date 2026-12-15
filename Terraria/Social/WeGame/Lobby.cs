using System;
using rail;

namespace Terraria.Social.WeGame
{
	// Token: 0x02000316 RID: 790
	public class Lobby
	{
		// Token: 0x17000367 RID: 871
		// (get) Token: 0x0600260E RID: 9742 RVA: 0x0055546F File Offset: 0x0055366F
		// (set) Token: 0x0600260F RID: 9743 RVA: 0x00555481 File Offset: 0x00553681
		private IRailGameServer RailServerHelper
		{
			get
			{
				if (this._gameServerInitSuccess)
				{
					return this._gameServer;
				}
				return null;
			}
			set
			{
				this._gameServer = value;
			}
		}

		// Token: 0x06002611 RID: 9745 RVA: 0x0055549D File Offset: 0x0055369D
		private IRailGameServerHelper GetRailServerHelper()
		{
			return rail_api.RailFactory().RailGameServerHelper();
		}

		// Token: 0x06002612 RID: 9746 RVA: 0x005554A9 File Offset: 0x005536A9
		private void RegisterGameServerEvent()
		{
			if (this._callbackHelper != null)
			{
				this._callbackHelper.RegisterCallback(3002, new RailEventCallBackHandler(this.OnRailEvent));
			}
		}

		// Token: 0x06002613 RID: 9747 RVA: 0x005554D0 File Offset: 0x005536D0
		public void OnRailEvent(RAILEventID id, EventBase data)
		{
			WeGameHelper.WriteDebugString("OnRailEvent,id=" + id.ToString() + " ,result=" + data.result.ToString(), new object[0]);
			if (id == 3002)
			{
				this.OnGameServerCreated((CreateGameServerResult)data);
			}
		}

		// Token: 0x06002614 RID: 9748 RVA: 0x00555529 File Offset: 0x00553729
		private void OnGameServerCreated(CreateGameServerResult result)
		{
			if (result.result == null)
			{
				this._gameServerInitSuccess = true;
				this._lobbyCreatedExternalCallback(result.game_server_id);
				this._server_id = result.game_server_id;
			}
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x00555558 File Offset: 0x00553758
		public void Create(bool inviteOnly)
		{
			if (this.State == LobbyState.Inactive)
			{
				this.RegisterGameServerEvent();
			}
			IRailGameServer railServerHelper = rail_api.RailFactory().RailGameServerHelper().AsyncCreateGameServer(new CreateGameServerOptions
			{
				has_password = false,
				enable_team_voice = false
			}, "terraria", "terraria");
			this.RailServerHelper = railServerHelper;
			this.State = LobbyState.Creating;
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x005555B0 File Offset: 0x005537B0
		public void OpenInviteOverlay()
		{
			WeGameHelper.WriteDebugString("OpenInviteOverlay by wegame", new object[0]);
			rail_api.RailFactory().RailFloatingWindow().AsyncShowRailFloatingWindow(10, "");
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x005555D9 File Offset: 0x005537D9
		public void Join(RailID local_peer, RailID remote_peer)
		{
			if (this.State != LobbyState.Inactive)
			{
				WeGameHelper.WriteDebugString("Lobby connection attempted while already in a lobby. This should never happen?", new object[0]);
				return;
			}
			this.State = LobbyState.Connecting;
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public byte[] GetMessage(int index)
		{
			return null;
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public int GetUserCount()
		{
			return 0;
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public RailID GetUserByIndex(int index)
		{
			return null;
		}

		// Token: 0x0600261B RID: 9755 RVA: 0x005555FB File Offset: 0x005537FB
		public bool SendMessage(byte[] data)
		{
			return this.SendMessage(data, data.Length);
		}

		// Token: 0x0600261C RID: 9756 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public bool SendMessage(byte[] data, int length)
		{
			return false;
		}

		// Token: 0x0600261D RID: 9757 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void Set(RailID lobbyId)
		{
		}

		// Token: 0x0600261E RID: 9758 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void SetPlayedWith(RailID userId)
		{
		}

		// Token: 0x0600261F RID: 9759 RVA: 0x00555607 File Offset: 0x00553807
		public void Leave()
		{
			this.State = LobbyState.Inactive;
		}

		// Token: 0x06002620 RID: 9760 RVA: 0x00555610 File Offset: 0x00553810
		public IRailGameServer GetServer()
		{
			return this.RailServerHelper;
		}

		// Token: 0x04001F1C RID: 7964
		private RailCallBackHelper _callbackHelper = new RailCallBackHelper();

		// Token: 0x04001F1D RID: 7965
		public LobbyState State;

		// Token: 0x04001F1E RID: 7966
		private bool _gameServerInitSuccess;

		// Token: 0x04001F1F RID: 7967
		private IRailGameServer _gameServer;

		// Token: 0x04001F20 RID: 7968
		public Action<RailID> _lobbyCreatedExternalCallback;

		// Token: 0x04001F21 RID: 7969
		private RailID _server_id;
	}
}
