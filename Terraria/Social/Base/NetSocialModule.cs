using System;
using System.Diagnostics;
using Terraria.Net;
using Terraria.Net.Sockets;

namespace Terraria.Social.Base
{
	// Token: 0x02000372 RID: 882
	public abstract class NetSocialModule : ISocialModule
	{
		// Token: 0x06002864 RID: 10340
		public abstract void Initialize();

		// Token: 0x06002865 RID: 10341
		public abstract void Shutdown();

		// Token: 0x06002866 RID: 10342
		public abstract void Close(RemoteAddress address);

		// Token: 0x06002867 RID: 10343
		public abstract bool IsConnected(RemoteAddress address);

		// Token: 0x06002868 RID: 10344
		public abstract void Connect(RemoteAddress address);

		// Token: 0x06002869 RID: 10345
		public abstract bool Send(RemoteAddress address, byte[] data, int length);

		// Token: 0x0600286A RID: 10346
		public abstract int Receive(RemoteAddress address, byte[] data, int offset, int length);

		// Token: 0x0600286B RID: 10347
		public abstract bool IsDataAvailable(RemoteAddress address);

		// Token: 0x0600286C RID: 10348
		public abstract void UpdateSessionMetaData();

		// Token: 0x0600286D RID: 10349
		public abstract void LaunchLocalServer(Process process, ServerMode mode);

		// Token: 0x0600286E RID: 10350
		public abstract bool CanInvite();

		// Token: 0x0600286F RID: 10351
		public abstract void OpenInviteInterface();

		// Token: 0x06002870 RID: 10352
		public abstract void CancelJoin();

		// Token: 0x06002871 RID: 10353
		public abstract bool StartListening(SocketConnectionAccepted callback);

		// Token: 0x06002872 RID: 10354
		public abstract void StopListening();

		// Token: 0x06002873 RID: 10355
		public abstract ulong GetLobbyId();
	}
}
