using System;
using System.Threading;

namespace Terraria.Social.WeGame
{
	// Token: 0x02000323 RID: 803
	public class IPCContent
	{
		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06002694 RID: 9876 RVA: 0x005572C4 File Offset: 0x005554C4
		// (set) Token: 0x06002695 RID: 9877 RVA: 0x005572CC File Offset: 0x005554CC
		public CancellationToken CancelToken { get; set; }

		// Token: 0x04001F48 RID: 8008
		public byte[] data;
	}
}
