using System;
using rail;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002C3 RID: 707
	public class Lobby
	{
		// Token: 0x170002DF RID: 735
		// (get) Token: 0x0600225A RID: 8794 RVA: 0x0052DDAB File Offset: 0x0052BFAB
		// (set) Token: 0x0600225B RID: 8795 RVA: 0x0052DDBD File Offset: 0x0052BFBD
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

		// Token: 0x0600225D RID: 8797 RVA: 0x0052DDD9 File Offset: 0x0052BFD9
		private IRailGameServerHelper GetRailServerHelper()
		{
			return rail_api.RailFactory().RailGameServerHelper();
		}

		// Token: 0x0600225E RID: 8798 RVA: 0x0052DDE5 File Offset: 0x0052BFE5
		private void RegisterGameServerEvent()
		{
			if (this._callbackHelper != null)
			{
				this._callbackHelper.RegisterCallback(3002, new RailEventCallBackHandler(this.OnRailEvent));
			}
		}

		// Token: 0x0600225F RID: 8799 RVA: 0x0052DE0C File Offset: 0x0052C00C
		public void OnRailEvent(RAILEventID id, EventBase data)
		{
			WeGameHelper.WriteDebugString("OnRailEvent,id=" + id.ToString() + " ,result=" + data.result.ToString(), new object[0]);
			if (id == 3002)
			{
				this.OnGameServerCreated((CreateGameServerResult)data);
			}
		}

		// Token: 0x06002260 RID: 8800 RVA: 0x0052DE65 File Offset: 0x0052C065
		private void OnGameServerCreated(CreateGameServerResult result)
		{
			if (result.result == null)
			{
				this._gameServerInitSuccess = true;
				this._lobbyCreatedExternalCallback(result.game_server_id);
				this._server_id = result.game_server_id;
			}
		}

		// Token: 0x06002261 RID: 8801 RVA: 0x0052DE94 File Offset: 0x0052C094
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

		// Token: 0x06002262 RID: 8802 RVA: 0x0052DEEC File Offset: 0x0052C0EC
		public void OpenInviteOverlay()
		{
			WeGameHelper.WriteDebugString("OpenInviteOverlay by wegame", new object[0]);
			rail_api.RailFactory().RailFloatingWindow().AsyncShowRailFloatingWindow(10, "");
		}

		// Token: 0x06002263 RID: 8803 RVA: 0x0052DF15 File Offset: 0x0052C115
		public void Join(RailID local_peer, RailID remote_peer)
		{
			if (this.State != LobbyState.Inactive)
			{
				WeGameHelper.WriteDebugString("Lobby connection attempted while already in a lobby. This should never happen?", new object[0]);
				return;
			}
			this.State = LobbyState.Connecting;
		}

		// Token: 0x06002264 RID: 8804 RVA: 0x00323B1B File Offset: 0x00321D1B
		public byte[] GetMessage(int index)
		{
			return null;
		}

		// Token: 0x06002265 RID: 8805 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public int GetUserCount()
		{
			return 0;
		}

		// Token: 0x06002266 RID: 8806 RVA: 0x00323B1B File Offset: 0x00321D1B
		public RailID GetUserByIndex(int index)
		{
			return null;
		}

		// Token: 0x06002267 RID: 8807 RVA: 0x0052DF37 File Offset: 0x0052C137
		public bool SendMessage(byte[] data)
		{
			return this.SendMessage(data, data.Length);
		}

		// Token: 0x06002268 RID: 8808 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public bool SendMessage(byte[] data, int length)
		{
			return false;
		}

		// Token: 0x06002269 RID: 8809 RVA: 0x0001997E File Offset: 0x00017B7E
		public void Set(RailID lobbyId)
		{
		}

		// Token: 0x0600226A RID: 8810 RVA: 0x0001997E File Offset: 0x00017B7E
		public void SetPlayedWith(RailID userId)
		{
		}

		// Token: 0x0600226B RID: 8811 RVA: 0x0052DF43 File Offset: 0x0052C143
		public void Leave()
		{
			this.State = LobbyState.Inactive;
		}

		// Token: 0x0600226C RID: 8812 RVA: 0x0052DF4C File Offset: 0x0052C14C
		public IRailGameServer GetServer()
		{
			return this.RailServerHelper;
		}

		// Token: 0x04001CA9 RID: 7337
		private RailCallBackHelper _callbackHelper = new RailCallBackHelper();

		// Token: 0x04001CAA RID: 7338
		public LobbyState State;

		// Token: 0x04001CAB RID: 7339
		private bool _gameServerInitSuccess;

		// Token: 0x04001CAC RID: 7340
		private IRailGameServer _gameServer;

		// Token: 0x04001CAD RID: 7341
		public Action<RailID> _lobbyCreatedExternalCallback;

		// Token: 0x04001CAE RID: 7342
		private RailID _server_id;
	}
}
