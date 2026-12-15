using System;
using System.Threading;
using Terraria.Social;
using Terraria.Testing;

namespace Terraria.Net.Sockets
{
	// Token: 0x0200036D RID: 877
	public class SocialSocket : ISocket
	{
		// Token: 0x0600270B RID: 9995 RVA: 0x00003B7A File Offset: 0x00001D7A
		public SocialSocket()
		{
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x00541B55 File Offset: 0x0053FD55
		public SocialSocket(RemoteAddress remoteAddress)
		{
			this._remoteAddress = remoteAddress;
		}

		// Token: 0x0600270D RID: 9997 RVA: 0x00541B64 File Offset: 0x0053FD64
		void ISocket.Close()
		{
			if (this._remoteAddress == null)
			{
				return;
			}
			SocialAPI.Network.Close(this._remoteAddress);
			this._remoteAddress = null;
		}

		// Token: 0x0600270E RID: 9998 RVA: 0x00541B86 File Offset: 0x0053FD86
		bool ISocket.IsConnected()
		{
			return SocialAPI.Network.IsConnected(this._remoteAddress);
		}

		// Token: 0x0600270F RID: 9999 RVA: 0x00541B98 File Offset: 0x0053FD98
		void ISocket.Connect(RemoteAddress address)
		{
			this._remoteAddress = address;
			SocialAPI.Network.Connect(address);
		}

		// Token: 0x06002710 RID: 10000 RVA: 0x00541BAC File Offset: 0x0053FDAC
		void ISocket.AsyncSend(byte[] data, int offset, int size, SocketSendCallback callback, object state)
		{
			Invariant.Assert(this._remoteAddress != null, "Send cannot be called on a null address");
			Invariant.Assert(offset == 0, "Non-Zero offsets are not yet supported for Social Network Sends");
			SocialAPI.Network.Send(this._remoteAddress, data, size);
			callback.BeginInvoke(state, null, null);
		}

		// Token: 0x06002711 RID: 10001 RVA: 0x00541BFC File Offset: 0x0053FDFC
		private void ReadCallback(byte[] data, int offset, int size, SocketReceiveCallback callback, object state)
		{
			int size2;
			while ((size2 = SocialAPI.Network.Receive(this._remoteAddress, data, offset, size)) == 0)
			{
				Thread.Sleep(1);
			}
			callback(state, size2);
		}

		// Token: 0x06002712 RID: 10002 RVA: 0x00541C32 File Offset: 0x0053FE32
		void ISocket.AsyncReceive(byte[] data, int offset, int size, SocketReceiveCallback callback, object state)
		{
			Invariant.Assert(this._remoteAddress != null, "Receive cannot be called on a null address");
			new SocialSocket.InternalReadCallback(this.ReadCallback).BeginInvoke(data, offset, size, callback, state, null, null);
		}

		// Token: 0x06002713 RID: 10003 RVA: 0x00541C62 File Offset: 0x0053FE62
		bool ISocket.IsDataAvailable()
		{
			return SocialAPI.Network.IsDataAvailable(this._remoteAddress);
		}

		// Token: 0x06002714 RID: 10004 RVA: 0x00541C74 File Offset: 0x0053FE74
		RemoteAddress ISocket.GetRemoteAddress()
		{
			return this._remoteAddress;
		}

		// Token: 0x06002715 RID: 10005 RVA: 0x00541C7C File Offset: 0x0053FE7C
		bool ISocket.StartListening(SocketConnectionAccepted callback)
		{
			return SocialAPI.Network.StartListening(callback);
		}

		// Token: 0x06002716 RID: 10006 RVA: 0x00541C89 File Offset: 0x0053FE89
		void ISocket.StopListening()
		{
			SocialAPI.Network.StopListening();
		}

		// Token: 0x04001F1D RID: 7965
		private RemoteAddress _remoteAddress;

		// Token: 0x0200036E RID: 878
		// (Invoke) Token: 0x06002718 RID: 10008
		private delegate void InternalReadCallback(byte[] data, int offset, int size, SocketReceiveCallback callback, object state);
	}
}
