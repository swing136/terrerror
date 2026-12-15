using System;
using System.Collections.Concurrent;
using System.IO;
using Steamworks;
using Terraria.Net;
using Terraria.Social.Base;
using Terraria.Testing;

namespace Terraria.Social.Steam
{
	// Token: 0x02000351 RID: 849
	public abstract class NetSocialModule : NetSocialModule
	{
		// Token: 0x060027C6 RID: 10182 RVA: 0x0055B36C File Offset: 0x0055956C
		protected NetSocialModule(int readChannel, int writeChannel)
		{
			this._reader = new SteamP2PReader(readChannel);
			this._writer = new SteamP2PWriter(writeChannel);
		}

		// Token: 0x060027C7 RID: 10183 RVA: 0x0055B3B8 File Offset: 0x005595B8
		public override void Initialize()
		{
			CoreSocialModule.OnTick += this._reader.ReadTick;
			CoreSocialModule.OnTick += this._writer.SendAll;
			this._lobbyChatMessage = Callback<LobbyChatMsg_t>.Create(new Callback<LobbyChatMsg_t>.DispatchDelegate(this.OnLobbyChatMessage));
		}

		// Token: 0x060027C8 RID: 10184 RVA: 0x0055B409 File Offset: 0x00559609
		public override void Shutdown()
		{
			this._lobby.Leave();
		}

		// Token: 0x060027C9 RID: 10185 RVA: 0x0055B418 File Offset: 0x00559618
		public override bool IsConnected(RemoteAddress address)
		{
			if (address == null)
			{
				return false;
			}
			CSteamID csteamID = this.RemoteAddressToSteamId(address);
			if (!this._connectionStateMap.ContainsKey(csteamID) || this._connectionStateMap[csteamID] != NetSocialModule.ConnectionState.Connected)
			{
				return false;
			}
			if (this.GetSessionState(csteamID).m_bConnectionActive != 1)
			{
				this.Close(address);
				return false;
			}
			return true;
		}

		// Token: 0x060027CA RID: 10186 RVA: 0x0055B46C File Offset: 0x0055966C
		protected virtual void OnLobbyChatMessage(LobbyChatMsg_t result)
		{
			if (result.m_ulSteamIDLobby != this._lobby.Id.m_SteamID)
			{
				return;
			}
			if (result.m_eChatEntryType != 1)
			{
				return;
			}
			if (result.m_ulSteamIDUser != this._lobby.Owner.m_SteamID)
			{
				return;
			}
			byte[] message = this._lobby.GetMessage((int)result.m_iChatID);
			if (message.Length == 0)
			{
				return;
			}
			using (MemoryStream memoryStream = new MemoryStream(message))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					byte b = binaryReader.ReadByte();
					if (b == 1)
					{
						while ((long)message.Length - memoryStream.Position >= 8L)
						{
							CSteamID csteamID;
							csteamID..ctor(binaryReader.ReadUInt64());
							if (csteamID != SteamUser.GetSteamID())
							{
								this._lobby.SetPlayedWith(csteamID);
							}
						}
					}
				}
			}
		}

		// Token: 0x060027CB RID: 10187 RVA: 0x0055B550 File Offset: 0x00559750
		protected P2PSessionState_t GetSessionState(CSteamID userId)
		{
			P2PSessionState_t result;
			SteamNetworking.GetP2PSessionState(userId, ref result);
			return result;
		}

		// Token: 0x060027CC RID: 10188 RVA: 0x0055B567 File Offset: 0x00559767
		protected CSteamID RemoteAddressToSteamId(RemoteAddress address)
		{
			Invariant.Assert(address.Type == AddressType.Steam, "Steam.NetSocialModule is unable to read address types other than Steam");
			return ((SteamAddress)address).SteamId;
		}

		// Token: 0x060027CD RID: 10189 RVA: 0x0055B588 File Offset: 0x00559788
		public override bool Send(RemoteAddress address, byte[] data, int length)
		{
			CSteamID user = this.RemoteAddressToSteamId(address);
			this._writer.QueueSend(user, data, length);
			return true;
		}

		// Token: 0x060027CE RID: 10190 RVA: 0x0055B5AC File Offset: 0x005597AC
		public override int Receive(RemoteAddress address, byte[] data, int offset, int length)
		{
			if (address == null)
			{
				return 0;
			}
			CSteamID user = this.RemoteAddressToSteamId(address);
			return this._reader.Receive(user, data, offset, length);
		}

		// Token: 0x060027CF RID: 10191 RVA: 0x0055B5D8 File Offset: 0x005597D8
		public override bool IsDataAvailable(RemoteAddress address)
		{
			CSteamID id = this.RemoteAddressToSteamId(address);
			return this._reader.IsDataAvailable(id);
		}

		// Token: 0x04001FD3 RID: 8147
		protected const int ServerReadChannel = 1;

		// Token: 0x04001FD4 RID: 8148
		protected const int ClientReadChannel = 2;

		// Token: 0x04001FD5 RID: 8149
		protected const int LobbyMessageJoin = 1;

		// Token: 0x04001FD6 RID: 8150
		protected const ushort GamePort = 27005;

		// Token: 0x04001FD7 RID: 8151
		protected const ushort SteamPort = 27006;

		// Token: 0x04001FD8 RID: 8152
		protected const ushort QueryPort = 27007;

		// Token: 0x04001FD9 RID: 8153
		protected static readonly byte[] _handshake = new byte[]
		{
			10,
			0,
			93,
			114,
			101,
			108,
			111,
			103,
			105,
			99
		};

		// Token: 0x04001FDA RID: 8154
		protected SteamP2PReader _reader;

		// Token: 0x04001FDB RID: 8155
		protected SteamP2PWriter _writer;

		// Token: 0x04001FDC RID: 8156
		protected Lobby _lobby = new Lobby();

		// Token: 0x04001FDD RID: 8157
		protected ConcurrentDictionary<CSteamID, NetSocialModule.ConnectionState> _connectionStateMap = new ConcurrentDictionary<CSteamID, NetSocialModule.ConnectionState>();

		// Token: 0x04001FDE RID: 8158
		protected object _steamLock = new object();

		// Token: 0x04001FDF RID: 8159
		private Callback<LobbyChatMsg_t> _lobbyChatMessage;

		// Token: 0x02000352 RID: 850
		public enum ConnectionState
		{
			// Token: 0x04001FE1 RID: 8161
			Inactive,
			// Token: 0x04001FE2 RID: 8162
			Authenticating,
			// Token: 0x04001FE3 RID: 8163
			Connected
		}

		// Token: 0x02000353 RID: 851
		// (Invoke) Token: 0x060027D2 RID: 10194
		protected delegate void AsyncHandshake(CSteamID client);
	}
}
