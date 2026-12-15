using System;
using System.Collections.Generic;
using Steamworks;
using Terraria.IO;

namespace Terraria.Social.Steam
{
	// Token: 0x0200034B RID: 843
	public class Lobby
	{
		// Token: 0x06002788 RID: 10120 RVA: 0x0055A28C File Offset: 0x0055848C
		public Lobby()
		{
			this._lobbyEnter = CallResult<LobbyEnter_t>.Create(new CallResult<LobbyEnter_t>.APIDispatchDelegate(this.OnLobbyEntered));
			this._lobbyCreated = CallResult<LobbyCreated_t>.Create(new CallResult<LobbyCreated_t>.APIDispatchDelegate(this.OnLobbyCreated));
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x0055A30C File Offset: 0x0055850C
		public void Create(bool inviteOnly, CallResult<LobbyCreated_t>.APIDispatchDelegate callResult)
		{
			this.InviteOnly = inviteOnly;
			SteamAPICall_t steamAPICall_t = SteamMatchmaking.CreateLobby(inviteOnly ? 0 : 1, 256);
			this._lobbyCreatedExternalCallback = callResult;
			this._lobbyCreated.Set(steamAPICall_t, null);
			this.State = LobbyState.Creating;
		}

		// Token: 0x0600278A RID: 10122 RVA: 0x0055A34D File Offset: 0x0055854D
		public void OpenInviteOverlay()
		{
			if (this.State == LobbyState.Inactive)
			{
				SteamFriends.ActivateGameOverlayInviteDialog(new CSteamID(Main.LobbyId));
				return;
			}
			SteamFriends.ActivateGameOverlayInviteDialog(this.Id);
		}

		// Token: 0x0600278B RID: 10123 RVA: 0x0055A374 File Offset: 0x00558574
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

		// Token: 0x0600278C RID: 10124 RVA: 0x0055A3AC File Offset: 0x005585AC
		public byte[] GetMessage(int index)
		{
			CSteamID csteamID;
			EChatEntryType echatEntryType;
			int lobbyChatEntry = SteamMatchmaking.GetLobbyChatEntry(this.Id, index, ref csteamID, this._messageBuffer, this._messageBuffer.Length, ref echatEntryType);
			byte[] array = new byte[lobbyChatEntry];
			Array.Copy(this._messageBuffer, array, lobbyChatEntry);
			return array;
		}

		// Token: 0x0600278D RID: 10125 RVA: 0x0055A3ED File Offset: 0x005585ED
		public int GetUserCount()
		{
			return SteamMatchmaking.GetNumLobbyMembers(this.Id);
		}

		// Token: 0x0600278E RID: 10126 RVA: 0x0055A3FA File Offset: 0x005585FA
		public CSteamID GetUserByIndex(int index)
		{
			return SteamMatchmaking.GetLobbyMemberByIndex(this.Id, index);
		}

		// Token: 0x0600278F RID: 10127 RVA: 0x0055A408 File Offset: 0x00558608
		public bool SendMessage(byte[] data)
		{
			return this.SendMessage(data, data.Length);
		}

		// Token: 0x06002790 RID: 10128 RVA: 0x0055A414 File Offset: 0x00558614
		public bool SendMessage(byte[] data, int length)
		{
			return this.State == LobbyState.Active && SteamMatchmaking.SendLobbyChatMsg(this.Id, data, length);
		}

		// Token: 0x06002791 RID: 10129 RVA: 0x0055A42E File Offset: 0x0055862E
		public void Set(CSteamID lobbyId)
		{
			this.Id = lobbyId;
			this.State = LobbyState.Active;
			this.Owner = SteamMatchmaking.GetLobbyOwner(lobbyId);
		}

		// Token: 0x06002792 RID: 10130 RVA: 0x0055A44A File Offset: 0x0055864A
		public void SetPlayedWith(CSteamID userId)
		{
			if (this._usersSeen.Contains(userId))
			{
				return;
			}
			SteamFriends.SetPlayedWith(userId);
			this._usersSeen.Add(userId);
		}

		// Token: 0x06002793 RID: 10131 RVA: 0x0055A46E File Offset: 0x0055866E
		public void Leave()
		{
			if (this.State == LobbyState.Active)
			{
				SteamMatchmaking.LeaveLobby(this.Id);
			}
			this.State = LobbyState.Inactive;
			this._usersSeen.Clear();
		}

		// Token: 0x06002794 RID: 10132 RVA: 0x0055A498 File Offset: 0x00558698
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

		// Token: 0x06002795 RID: 10133 RVA: 0x0055A4F4 File Offset: 0x005586F4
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

		// Token: 0x06002796 RID: 10134 RVA: 0x0055A550 File Offset: 0x00558750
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

		// Token: 0x06002797 RID: 10135 RVA: 0x0055A598 File Offset: 0x00558798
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

		// Token: 0x04001FB6 RID: 8118
		private HashSet<CSteamID> _usersSeen = new HashSet<CSteamID>();

		// Token: 0x04001FB7 RID: 8119
		private byte[] _messageBuffer = new byte[1024];

		// Token: 0x04001FB8 RID: 8120
		public CSteamID Id = CSteamID.Nil;

		// Token: 0x04001FB9 RID: 8121
		public CSteamID Owner = CSteamID.Nil;

		// Token: 0x04001FBA RID: 8122
		public LobbyState State;

		// Token: 0x04001FBB RID: 8123
		private bool InviteOnly;

		// Token: 0x04001FBC RID: 8124
		private Dictionary<string, string> CachedWriteProperties = new Dictionary<string, string>();

		// Token: 0x04001FBD RID: 8125
		private CallResult<LobbyEnter_t> _lobbyEnter;

		// Token: 0x04001FBE RID: 8126
		private CallResult<LobbyEnter_t>.APIDispatchDelegate _lobbyEnterExternalCallback;

		// Token: 0x04001FBF RID: 8127
		private CallResult<LobbyCreated_t> _lobbyCreated;

		// Token: 0x04001FC0 RID: 8128
		private CallResult<LobbyCreated_t>.APIDispatchDelegate _lobbyCreatedExternalCallback;
	}
}
