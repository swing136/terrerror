using System;
using System.Threading;
using Terraria.Social;
using Terraria.Testing;

namespace Terraria.Net.Sockets
{
	// Token: 0x02000390 RID: 912
	public class SocialSocket : ISocket
	{
		// Token: 0x06002916 RID: 10518 RVA: 0x00003B7A File Offset: 0x00001D7A
		public SocialSocket()
		{
		}

		// Token: 0x06002917 RID: 10519 RVA: 0x0055E53F File Offset: 0x0055C73F
		public SocialSocket(RemoteAddress remoteAddress)
		{
			this._remoteAddress = remoteAddress;
		}

		// Token: 0x06002918 RID: 10520 RVA: 0x0055E54E File Offset: 0x0055C74E
		void ISocket.Close()
		{
			if (this._remoteAddress == null)
			{
				return;
			}
			SocialAPI.Network.Close(this._remoteAddress);
			this._remoteAddress = null;
		}

		// Token: 0x06002919 RID: 10521 RVA: 0x0055E570 File Offset: 0x0055C770
		bool ISocket.IsConnected()
		{
			return SocialAPI.Network.IsConnected(this._remoteAddress);
		}

		// Token: 0x0600291A RID: 10522 RVA: 0x0055E582 File Offset: 0x0055C782
		void ISocket.Connect(RemoteAddress address)
		{
			this._remoteAddress = address;
			SocialAPI.Network.Connect(address);
		}

		// Token: 0x0600291B RID: 10523 RVA: 0x0055E598 File Offset: 0x0055C798
		void ISocket.AsyncSend(byte[] data, int offset, int size, SocketSendCallback callback, object state)
		{
			Invariant.Assert(this._remoteAddress != null, "Send cannot be called on a null address");
			Invariant.Assert(offset == 0, "Non-Zero offsets are not yet supported for Social Network Sends");
			SocialAPI.Network.Send(this._remoteAddress, data, size);
			callback.BeginInvoke(state, null, null);
		}

		// Token: 0x0600291C RID: 10524 RVA: 0x0055E5E8 File Offset: 0x0055C7E8
		private void ReadCallback(byte[] data, int offset, int size, SocketReceiveCallback callback, object state)
		{
			int size2;
			while ((size2 = SocialAPI.Network.Receive(this._remoteAddress, data, offset, size)) == 0)
			{
				Thread.Sleep(1);
			}
			callback(state, size2);
		}

		// Token: 0x0600291D RID: 10525 RVA: 0x0055E61E File Offset: 0x0055C81E
		void ISocket.AsyncReceive(byte[] data, int offset, int size, SocketReceiveCallback callback, object state)
		{
			Invariant.Assert(this._remoteAddress != null, "Receive cannot be called on a null address");
			new SocialSocket.InternalReadCallback(this.ReadCallback).BeginInvoke(data, offset, size, callback, state, null, null);
		}

		// Token: 0x0600291E RID: 10526 RVA: 0x0055E64E File Offset: 0x0055C84E
		bool ISocket.IsDataAvailable()
		{
			return SocialAPI.Network.IsDataAvailable(this._remoteAddress);
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x0055E660 File Offset: 0x0055C860
		RemoteAddress ISocket.GetRemoteAddress()
		{
			return this._remoteAddress;
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x0055E668 File Offset: 0x0055C868
		bool ISocket.StartListening(SocketConnectionAccepted callback)
		{
			return SocialAPI.Network.StartListening(callback);
		}

		// Token: 0x06002921 RID: 10529 RVA: 0x0055E675 File Offset: 0x0055C875
		void ISocket.StopListening()
		{
			SocialAPI.Network.StopListening();
		}

		// Token: 0x04002089 RID: 8329
		private RemoteAddress _remoteAddress;

		// Token: 0x02000391 RID: 913
		// (Invoke) Token: 0x06002923 RID: 10531
		private delegate void InternalReadCallback(byte[] data, int offset, int size, SocketReceiveCallback callback, object state);
	}
}
