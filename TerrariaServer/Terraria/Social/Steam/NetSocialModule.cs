using System;
using System.Collections.Concurrent;
using System.IO;
using Steamworks;
using Terraria.Net;
using Terraria.Social.Base;
using Terraria.Testing;

namespace Terraria.Social.Steam
{
	// Token: 0x020002FC RID: 764
	public abstract class NetSocialModule : NetSocialModule
	{
		// Token: 0x06002403 RID: 9219 RVA: 0x00533A3C File Offset: 0x00531C3C
		protected NetSocialModule(int readChannel, int writeChannel)
		{
			this._reader = new SteamP2PReader(readChannel);
			this._writer = new SteamP2PWriter(writeChannel);
		}

		// Token: 0x06002404 RID: 9220 RVA: 0x00533A88 File Offset: 0x00531C88
		public override void Initialize()
		{
			CoreSocialModule.OnTick += this._reader.ReadTick;
			CoreSocialModule.OnTick += this._writer.SendAll;
			this._lobbyChatMessage = Callback<LobbyChatMsg_t>.Create(new Callback<LobbyChatMsg_t>.DispatchDelegate(this.OnLobbyChatMessage));
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x00533AD9 File Offset: 0x00531CD9
		public override void Shutdown()
		{
			this._lobby.Leave();
		}

		// Token: 0x06002406 RID: 9222 RVA: 0x00533AE8 File Offset: 0x00531CE8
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

		// Token: 0x06002407 RID: 9223 RVA: 0x00533B3C File Offset: 0x00531D3C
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

		// Token: 0x06002408 RID: 9224 RVA: 0x00533C20 File Offset: 0x00531E20
		protected P2PSessionState_t GetSessionState(CSteamID userId)
		{
			P2PSessionState_t result;
			SteamNetworking.GetP2PSessionState(userId, ref result);
			return result;
		}

		// Token: 0x06002409 RID: 9225 RVA: 0x00533C37 File Offset: 0x00531E37
		protected CSteamID RemoteAddressToSteamId(RemoteAddress address)
		{
			Invariant.Assert(address.Type == AddressType.Steam, "Steam.NetSocialModule is unable to read address types other than Steam");
			return ((SteamAddress)address).SteamId;
		}

		// Token: 0x0600240A RID: 9226 RVA: 0x00533C58 File Offset: 0x00531E58
		public override bool Send(RemoteAddress address, byte[] data, int length)
		{
			CSteamID user = this.RemoteAddressToSteamId(address);
			this._writer.QueueSend(user, data, length);
			return true;
		}

		// Token: 0x0600240B RID: 9227 RVA: 0x00533C7C File Offset: 0x00531E7C
		public override int Receive(RemoteAddress address, byte[] data, int offset, int length)
		{
			if (address == null)
			{
				return 0;
			}
			CSteamID user = this.RemoteAddressToSteamId(address);
			return this._reader.Receive(user, data, offset, length);
		}

		// Token: 0x0600240C RID: 9228 RVA: 0x00533CA8 File Offset: 0x00531EA8
		public override bool IsDataAvailable(RemoteAddress address)
		{
			CSteamID id = this.RemoteAddressToSteamId(address);
			return this._reader.IsDataAvailable(id);
		}

		// Token: 0x04001D5A RID: 7514
		protected const int ServerReadChannel = 1;

		// Token: 0x04001D5B RID: 7515
		protected const int ClientReadChannel = 2;

		// Token: 0x04001D5C RID: 7516
		protected const int LobbyMessageJoin = 1;

		// Token: 0x04001D5D RID: 7517
		protected const ushort GamePort = 27005;

		// Token: 0x04001D5E RID: 7518
		protected const ushort SteamPort = 27006;

		// Token: 0x04001D5F RID: 7519
		protected const ushort QueryPort = 27007;

		// Token: 0x04001D60 RID: 7520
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

		// Token: 0x04001D61 RID: 7521
		protected SteamP2PReader _reader;

		// Token: 0x04001D62 RID: 7522
		protected SteamP2PWriter _writer;

		// Token: 0x04001D63 RID: 7523
		protected Lobby _lobby = new Lobby();

		// Token: 0x04001D64 RID: 7524
		protected ConcurrentDictionary<CSteamID, NetSocialModule.ConnectionState> _connectionStateMap = new ConcurrentDictionary<CSteamID, NetSocialModule.ConnectionState>();

		// Token: 0x04001D65 RID: 7525
		protected object _steamLock = new object();

		// Token: 0x04001D66 RID: 7526
		private Callback<LobbyChatMsg_t> _lobbyChatMessage;

		// Token: 0x020002FD RID: 765
		public enum ConnectionState
		{
			// Token: 0x04001D68 RID: 7528
			Inactive,
			// Token: 0x04001D69 RID: 7529
			Authenticating,
			// Token: 0x04001D6A RID: 7530
			Connected
		}

		// Token: 0x020002FE RID: 766
		// (Invoke) Token: 0x0600240F RID: 9231
		protected delegate void AsyncHandshake(CSteamID client);
	}
}
