using System;
using System.Collections.Generic;
using Steamworks;
using Terraria.IO;

namespace Terraria.Social.Steam
{
	// Token: 0x020002F6 RID: 758
	public class Lobby
	{
		// Token: 0x060023C5 RID: 9157 RVA: 0x0053295C File Offset: 0x00530B5C
		public Lobby()
		{
			this._lobbyEnter = CallResult<LobbyEnter_t>.Create(new CallResult<LobbyEnter_t>.APIDispatchDelegate(this.OnLobbyEntered));
			this._lobbyCreated = CallResult<LobbyCreated_t>.Create(new CallResult<LobbyCreated_t>.APIDispatchDelegate(this.OnLobbyCreated));
		}

		// Token: 0x060023C6 RID: 9158 RVA: 0x005329DC File Offset: 0x00530BDC
		public void Create(bool inviteOnly, CallResult<LobbyCreated_t>.APIDispatchDelegate callResult)
		{
			this.InviteOnly = inviteOnly;
			SteamAPICall_t steamAPICall_t = SteamMatchmaking.CreateLobby(inviteOnly ? 0 : 1, 256);
			this._lobbyCreatedExternalCallback = callResult;
			this._lobbyCreated.Set(steamAPICall_t, null);
			this.State = LobbyState.Creating;
		}

		// Token: 0x060023C7 RID: 9159 RVA: 0x00532A1D File Offset: 0x00530C1D
		public void OpenInviteOverlay()
		{
			if (this.State == LobbyState.Inactive)
			{
				SteamFriends.ActivateGameOverlayInviteDialog(new CSteamID(Main.LobbyId));
				return;
			}
			SteamFriends.ActivateGameOverlayInviteDialog(this.Id);
		}

		// Token: 0x060023C8 RID: 9160 RVA: 0x00532A44 File Offset: 0x00530C44
		public void Join(CSteamID lobbyId, CallResult<LobbyEnter_t>.APIDispatchDelegate callResult)
		{
			if (this.State != LobbyState.Inactive)
			{
				return;
			}
			this.State = LobbyState.Connecting;
			this._lobbyEnterExternalCallback = callResult;
			SteamAPICall_t steamAPICall_t = SteamMatchmaking.JoinLobby(lobbyId);
			this._lobbyEnter.Set(steamAPICall_t, null);
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x00532A7C File Offset: 0x00530C7C
		public byte[] GetMessage(int index)
		{
			CSteamID csteamID;
			EChatEntryType echatEntryType;
			int lobbyChatEntry = SteamMatchmaking.GetLobbyChatEntry(this.Id, index, ref csteamID, this._messageBuffer, this._messageBuffer.Length, ref echatEntryType);
			byte[] array = new byte[lobbyChatEntry];
			Array.Copy(this._messageBuffer, array, lobbyChatEntry);
			return array;
		}

		// Token: 0x060023CA RID: 9162 RVA: 0x00532ABD File Offset: 0x00530CBD
		public int GetUserCount()
		{
			return SteamMatchmaking.GetNumLobbyMembers(this.Id);
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x00532ACA File Offset: 0x00530CCA
		public CSteamID GetUserByIndex(int index)
		{
			return SteamMatchmaking.GetLobbyMemberByIndex(this.Id, index);
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x00532AD8 File Offset: 0x00530CD8
		public bool SendMessage(byte[] data)
		{
			return this.SendMessage(data, data.Length);
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x00532AE4 File Offset: 0x00530CE4
		public bool SendMessage(byte[] data, int length)
		{
			return this.State == LobbyState.Active && SteamMatchmaking.SendLobbyChatMsg(this.Id, data, length);
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x00532AFE File Offset: 0x00530CFE
		public void Set(CSteamID lobbyId)
		{
			this.Id = lobbyId;
			this.State = LobbyState.Active;
			this.Owner = SteamMatchmaking.GetLobbyOwner(lobbyId);
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x00532B1A File Offset: 0x00530D1A
		public void SetPlayedWith(CSteamID userId)
		{
			if (this._usersSeen.Contains(userId))
			{
				return;
			}
			SteamFriends.SetPlayedWith(userId);
			this._usersSeen.Add(userId);
		}

		// Token: 0x060023D0 RID: 9168 RVA: 0x00532B3E File Offset: 0x00530D3E
		public void Leave()
		{
			if (this.State == LobbyState.Active)
			{
				SteamMatchmaking.LeaveLobby(this.Id);
			}
			this.State = LobbyState.Inactive;
			this._usersSeen.Clear();
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x00532B68 File Offset: 0x00530D68
		private void OnLobbyEntered(LobbyEnter_t result, bool failure)
		{
			if (this.State != LobbyState.Connecting)
			{
				return;
			}
			if (failure)
			{
				this.State = LobbyState.Inactive;
			}
			else
			{
				this.State = LobbyState.Active;
			}
			this.Id = new CSteamID(result.m_ulSteamIDLobby);
			this.Owner = SteamMatchmaking.GetLobbyOwner(this.Id);
			this._lobbyEnterExternalCallback.Invoke(result, failure);
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x00532BC4 File Offset: 0x00530DC4
		private void OnLobbyCreated(LobbyCreated_t result, bool failure)
		{
			if (this.State != LobbyState.Creating)
			{
				return;
			}
			if (failure)
			{
				this.State = LobbyState.Inactive;
			}
			else
			{
				this.State = LobbyState.Active;
			}
			this.Id = new CSteamID(result.m_ulSteamIDLobby);
			this.Owner = SteamMatchmaking.GetLobbyOwner(this.Id);
			this._lobbyCreatedExternalCallback.Invoke(result, failure);
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x00532C20 File Offset: 0x00530E20
		private void SetLobbyDataCached(string key, string value)
		{
			string b;
			bool flag = !this.CachedWriteProperties.TryGetValue(key, out b);
			if (!flag)
			{
				flag = (value != b);
			}
			if (flag)
			{
				this.CachedWriteProperties[key] = value;
				SteamMatchmaking.SetLobbyData(this.Id, key, value);
			}
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x00532C68 File Offset: 0x00530E68
		public void WriteLobbyMetaData()
		{
			if (Main.netMode != 2 || this.State != LobbyState.Active)
			{
				return;
			}
			WorldFileData activeWorldFileData = Main.ActiveWorldFileData;
			int num = 0;
			for (int i = 0; i < 255; i++)
			{
				if (Main.player[i].active)
				{
					num++;
				}
			}
			this.SetLobbyDataCached("State", 2.ToString());
			this.SetLobbyDataCached("HostName", SteamFriends.GetFriendPersonaName(this.Owner));
			this.SetLobbyDataCached("WorldName", activeWorldFileData.GetWorldName(false));
			this.SetLobbyDataCached("WorldXSize", activeWorldFileData.WorldSizeX.ToString());
			this.SetLobbyDataCached("NumberOfPlayers", num.ToString());
			this.SetLobbyDataCached("MaxPlayers", 256.ToString());
			this.SetLobbyDataCached("GameMode", activeWorldFileData.GameMode.ToString());
			this.SetLobbyDataCached("Corruption", activeWorldFileData.HasCorruption.ToString());
			this.SetLobbyDataCached("HardMode", activeWorldFileData.IsHardMode.ToString());
			this.SetLobbyDataCached("InviteOnly", this.InviteOnly.ToString());
			this.SetLobbyDataCached("Crossplay", true.ToString());
			this.SetLobbyDataCached("ServerPort", Netplay.ListenPort.ToString());
			this.SetLobbyDataCached("Skyworld", activeWorldFileData.SkyblockWorld.ToString());
		}

		// Token: 0x04001D3D RID: 7485
		private HashSet<CSteamID> _usersSeen = new HashSet<CSteamID>();

		// Token: 0x04001D3E RID: 7486
		private byte[] _messageBuffer = new byte[1024];

		// Token: 0x04001D3F RID: 7487
		public CSteamID Id = CSteamID.Nil;

		// Token: 0x04001D40 RID: 7488
		public CSteamID Owner = CSteamID.Nil;

		// Token: 0x04001D41 RID: 7489
		public LobbyState State;

		// Token: 0x04001D42 RID: 7490
		private bool InviteOnly;

		// Token: 0x04001D43 RID: 7491
		private Dictionary<string, string> CachedWriteProperties = new Dictionary<string, string>();

		// Token: 0x04001D44 RID: 7492
		private CallResult<LobbyEnter_t> _lobbyEnter;

		// Token: 0x04001D45 RID: 7493
		private CallResult<LobbyEnter_t>.APIDispatchDelegate _lobbyEnterExternalCallback;

		// Token: 0x04001D46 RID: 7494
		private CallResult<LobbyCreated_t> _lobbyCreated;

		// Token: 0x04001D47 RID: 7495
		private CallResult<LobbyCreated_t>.APIDispatchDelegate _lobbyCreatedExternalCallback;
	}
}
