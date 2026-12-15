using System;

namespace Terraria.Net.Sockets
{
	// Token: 0x0200038F RID: 911
	public interface ISocket
	{
		// Token: 0x0600290D RID: 10509
		void Close();

		// Token: 0x0600290E RID: 10510
		bool IsConnected();

		// Token: 0x0600290F RID: 10511
		void Connect(RemoteAddress address);

		// Token: 0x06002910 RID: 10512
		void AsyncSend(byte[] data, int offset, int size, SocketSendCallback callback, object state = null);

		// Token: 0x06002911 RID: 10513
		void AsyncReceive(byte[] data, int offset, int size, SocketReceiveCallback callback, object state = null);

		// Token: 0x06002912 RID: 10514
		bool IsDataAvailable();

		// Token: 0x06002913 RID: 10515
		bool StartListening(SocketConnectionAccepted callback);

		// Token: 0x06002914 RID: 10516
		void StopListening();

		// Token: 0x06002915 RID: 10517
		RemoteAddress GetRemoteAddress();
	}
}
