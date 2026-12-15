using System;
using System.Collections.Generic;
using System.Net;

namespace Open.Nat
{
	// Token: 0x0200002E RID: 46
	internal interface IIPAddressesProvider
	{
		// Token: 0x060000F1 RID: 241
		IEnumerable<IPAddress> DnsAddresses();

		// Token: 0x060000F2 RID: 242
		IEnumerable<IPAddress> GatewayAddresses();

		// Token: 0x060000F3 RID: 243
		IEnumerable<IPAddress> UnicastAddresses();
	}
}
