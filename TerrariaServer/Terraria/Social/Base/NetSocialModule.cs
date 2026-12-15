using System;
using System.Diagnostics;
using Terraria.Net;
using Terraria.Net.Sockets;

namespace Terraria.Social.Base
{
	// Token: 0x02000320 RID: 800
	public abstract class NetSocialModule : ISocialModule
	{
		// Token: 0x060024BA RID: 9402
		public abstract void Initialize();

		// Token: 0x060024BB RID: 9403
		public abstract void Shutdown();

		// Token: 0x060024BC RID: 9404
		public abstract void Close(RemoteAddress address);

		// Token: 0x060024BD RID: 9405
		public abstract bool IsConnected(RemoteAddress address);

		// Token: 0x060024BE RID: 9406
		public abstract void Connect(RemoteAddress address);

		// Token: 0x060024BF RID: 9407
		public abstract bool Send(RemoteAddress address, byte[] data, int length);

		// Token: 0x060024C0 RID: 9408
		public abstract int Receive(RemoteAddress address, byte[] data, int offset, int length);

		// Token: 0x060024C1 RID: 9409
		public abstract bool IsDataAvailable(RemoteAddress address);

		// Token: 0x060024C2 RID: 9410
		public abstract void UpdateSessionMetaData();

		// Token: 0x060024C3 RID: 9411
		public abstract void LaunchLocalServer(Process process, ServerMode mode);

		// Token: 0x060024C4 RID: 9412
		public abstract bool CanInvite();

		// Token: 0x060024C5 RID: 9413
		public abstract void OpenInviteInterface();

		// Token: 0x060024C6 RID: 9414
		public abstract void CancelJoin();

		// Token: 0x060024C7 RID: 9415
		public abstract bool StartListening(SocketConnectionAccepted callback);

		// Token: 0x060024C8 RID: 9416
		public abstract void StopListening();

		// Token: 0x060024C9 RID: 9417
		public abstract ulong GetLobbyId();
	}
}
