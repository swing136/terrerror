using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;

namespace Open.Nat
{
	// Token: 0x0200000A RID: 10
	internal interface ISearcher
	{
		// Token: 0x06000031 RID: 49
		void Search(CancellationToken cancellationToken);

		// Token: 0x06000032 RID: 50
		IEnumerable<NatDevice> Receive();

		// Token: 0x06000033 RID: 51
		NatDevice AnalyseReceivedResponse(IPAddress localAddress, byte[] response, IPEndPoint endpoint);
	}
}
