using System;
using System.Collections.Concurrent;
using rail;
using Terraria.Net;
using Terraria.Social.Base;
using Terraria.Testing;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002C9 RID: 713
	public abstract class NetSocialModule : NetSocialModule
	{
		// Token: 0x060022C3 RID: 8899 RVA: 0x0052F8A9 File Offset: 0x0052DAA9
		protected NetSocialModule()
		{
			this._reader = new WeGameP2PReader();
			this._writer = new WeGameP2PWriter();
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x0052F8DD File Offset: 0x0052DADD
		public override void Initialize()
		{
			CoreSocialModule.OnTick += this._reader.ReadTick;
			CoreSocialModule.OnTick += this._writer.SendAll;
		}

		// Token: 0x060022C5 RID: 8901 RVA: 0x0052F90B File Offset: 0x0052DB0B
		public override void Shutdown()
		{
			this._lobby.Leave();
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x0052F918 File Offset: 0x0052DB18
		public override bool IsConnected(RemoteAddress address)
		{
			if (address == null)
			{
				return false;
			}
			RailID key = this.RemoteAddressToRailId(address);
			return this._connectionStateMap.ContainsKey(key) && this._connectionStateMap[key] == NetSocialModule.ConnectionState.Connected;
		}

		// Token: 0x060022C7 RID: 8903 RVA: 0x0052F952 File Offset: 0x0052DB52
		protected RailID GetLocalPeer()
		{
			return rail_api.RailFactory().RailPlayer().GetRailID();
		}

		// Token: 0x060022C8 RID: 8904 RVA: 0x0052F964 File Offset: 0x0052DB64
		protected bool GetSessionState(RailID userId, RailNetworkSessionState state)
		{
			IRailNetwork railNetwork = rail_api.RailFactory().RailNetworkHelper();
			if (railNetwork.GetSessionState(userId, state) != null)
			{
				WeGameHelper.WriteDebugString("GetSessionState Failed user:{0}", new object[]
				{
					userId.id_
				});
				return false;
			}
			return true;
		}

		// Token: 0x060022C9 RID: 8905 RVA: 0x0052F9A7 File Offset: 0x0052DBA7
		protected RailID RemoteAddressToRailId(RemoteAddress address)
		{
			Invariant.Assert(address.Type == AddressType.WeGame, "WeGame.NetSocialModule is unable to read address types other than Steam");
			return ((WeGameAddress)address).rail_id;
		}

		// Token: 0x060022CA RID: 8906 RVA: 0x0052F9C8 File Offset: 0x0052DBC8
		public override bool Send(RemoteAddress address, byte[] data, int length)
		{
			RailID user = this.RemoteAddressToRailId(address);
			this._writer.QueueSend(user, data, length);
			return true;
		}

		// Token: 0x060022CB RID: 8907 RVA: 0x0052F9EC File Offset: 0x0052DBEC
		public override int Receive(RemoteAddress address, byte[] data, int offset, int length)
		{
			if (address == null)
			{
				return 0;
			}
			RailID user = this.RemoteAddressToRailId(address);
			return this._reader.Receive(user, data, offset, length);
		}

		// Token: 0x060022CC RID: 8908 RVA: 0x0052FA18 File Offset: 0x0052DC18
		public override bool IsDataAvailable(RemoteAddress address)
		{
			RailID id = this.RemoteAddressToRailId(address);
			return this._reader.IsDataAvailable(id);
		}

		// Token: 0x04001CC5 RID: 7365
		protected const int LobbyMessageJoin = 1;

		// Token: 0x04001CC6 RID: 7366
		protected Lobby _lobby = new Lobby();

		// Token: 0x04001CC7 RID: 7367
		protected WeGameP2PReader _reader;

		// Token: 0x04001CC8 RID: 7368
		protected WeGameP2PWriter _writer;

		// Token: 0x04001CC9 RID: 7369
		protected ConcurrentDictionary<RailID, NetSocialModule.ConnectionState> _connectionStateMap = new ConcurrentDictionary<RailID, NetSocialModule.ConnectionState>();

		// Token: 0x04001CCA RID: 7370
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

		// Token: 0x020002CA RID: 714
		public enum ConnectionState
		{
			// Token: 0x04001CCC RID: 7372
			Inactive,
			// Token: 0x04001CCD RID: 7373
			Authenticating,
			// Token: 0x04001CCE RID: 7374
			Connected
		}
	}
}
