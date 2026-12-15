using System;

namespace Terraria.Net.Sockets
{
	// Token: 0x0200036C RID: 876
	public interface ISocket
	{
		// Token: 0x06002702 RID: 9986
		void Close();

		// Token: 0x06002703 RID: 9987
		bool IsConnected();

		// Token: 0x06002704 RID: 9988
		void Connect(RemoteAddress address);

		// Token: 0x06002705 RID: 9989
		void AsyncSend(byte[] data, int offset, int size, SocketSendCallback callback, object state = null);

		// Token: 0x06002706 RID: 9990
		void AsyncReceive(byte[] data, int offset, int size, SocketReceiveCallback callback, object state = null);

		// Token: 0x06002707 RID: 9991
		bool IsDataAvailable();

		// Token: 0x06002708 RID: 9992
		bool StartListening(SocketConnectionAccepted callback);

		// Token: 0x06002709 RID: 9993
		void StopListening();

		// Token: 0x0600270A RID: 9994
		RemoteAddress GetRemoteAddress();
	}
}
