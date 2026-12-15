using System;
using System.Collections.Concurrent;
using rail;
using Terraria.Net;
using Terraria.Social.Base;
using Terraria.Testing;

namespace Terraria.Social.WeGame
{
	// Token: 0x0200031C RID: 796
	public abstract class NetSocialModule : NetSocialModule
	{
		// Token: 0x06002677 RID: 9847 RVA: 0x00556F6D File Offset: 0x0055516D
		protected NetSocialModule()
		{
			this._reader = new WeGameP2PReader();
			this._writer = new WeGameP2PWriter();
		}

		// Token: 0x06002678 RID: 9848 RVA: 0x00556FA1 File Offset: 0x005551A1
		public override void Initialize()
		{
			CoreSocialModule.OnTick += this._reader.ReadTick;
			CoreSocialModule.OnTick += this._writer.SendAll;
		}

		// Token: 0x06002679 RID: 9849 RVA: 0x00556FCF File Offset: 0x005551CF
		public override void Shutdown()
		{
			this._lobby.Leave();
		}

		// Token: 0x0600267A RID: 9850 RVA: 0x00556FDC File Offset: 0x005551DC
		public override bool IsConnected(RemoteAddress address)
		{
			if (address == null)
			{
				return false;
			}
			RailID key = this.RemoteAddressToRailId(address);
			return this._connectionStateMap.ContainsKey(key) && this._connectionStateMap[key] == NetSocialModule.ConnectionState.Connected;
		}

		// Token: 0x0600267B RID: 9851 RVA: 0x00557016 File Offset: 0x00555216
		protected RailID GetLocalPeer()
		{
			return rail_api.RailFactory().RailPlayer().GetRailID();
		}

		// Token: 0x0600267C RID: 9852 RVA: 0x00557028 File Offset: 0x00555228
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

		// Token: 0x0600267D RID: 9853 RVA: 0x0055706B File Offset: 0x0055526B
		protected RailID RemoteAddressToRailId(RemoteAddress address)
		{
			Invariant.Assert(address.Type == AddressType.WeGame, "WeGame.NetSocialModule is unable to read address types other than Steam");
			return ((WeGameAddress)address).rail_id;
		}

		// Token: 0x0600267E RID: 9854 RVA: 0x0055708C File Offset: 0x0055528C
		public override bool Send(RemoteAddress address, byte[] data, int length)
		{
			RailID user = this.RemoteAddressToRailId(address);
			this._writer.QueueSend(user, data, length);
			return true;
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x005570B0 File Offset: 0x005552B0
		public override int Receive(RemoteAddress address, byte[] data, int offset, int length)
		{
			if (address == null)
			{
				return 0;
			}
			RailID user = this.RemoteAddressToRailId(address);
			return this._reader.Receive(user, data, offset, length);
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x005570DC File Offset: 0x005552DC
		public override bool IsDataAvailable(RemoteAddress address)
		{
			RailID id = this.RemoteAddressToRailId(address);
			return this._reader.IsDataAvailable(id);
		}

		// Token: 0x04001F38 RID: 7992
		protected const int LobbyMessageJoin = 1;

		// Token: 0x04001F39 RID: 7993
		protected Lobby _lobby = new Lobby();

		// Token: 0x04001F3A RID: 7994
		protected WeGameP2PReader _reader;

		// Token: 0x04001F3B RID: 7995
		protected WeGameP2PWriter _writer;

		// Token: 0x04001F3C RID: 7996
		protected ConcurrentDictionary<RailID, NetSocialModule.ConnectionState> _connectionStateMap = new ConcurrentDictionary<RailID, NetSocialModule.ConnectionState>();

		// Token: 0x04001F3D RID: 7997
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

		// Token: 0x0200031D RID: 797
		public enum ConnectionState
		{
			// Token: 0x04001F3F RID: 7999
			Inactive,
			// Token: 0x04001F40 RID: 8000
			Authenticating,
			// Token: 0x04001F41 RID: 8001
			Connected
		}
	}
}
