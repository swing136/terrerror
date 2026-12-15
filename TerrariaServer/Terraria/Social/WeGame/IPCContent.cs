using System;
using System.Threading;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002D0 RID: 720
	public class IPCContent
	{
		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060022E0 RID: 8928 RVA: 0x0052FC00 File Offset: 0x0052DE00
		// (set) Token: 0x060022E1 RID: 8929 RVA: 0x0052FC08 File Offset: 0x0052DE08
		public CancellationToken CancelToken { get; set; }

		// Token: 0x04001CD5 RID: 7381
		public byte[] data;
	}
}
