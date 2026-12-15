using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace Open.Nat
{
	// Token: 0x0200002F RID: 47
	internal class IPAddressesProvider : IIPAddressesProvider
	{
		// Token: 0x060000F4 RID: 244 RVA: 0x00005833 File Offset: 0x00003A33
		public IEnumerable<IPAddress> UnicastAddresses()
		{
			return IPAddressesProvider.IPAddresses((IPInterfaceProperties p) => from x in p.UnicastAddresses
			select x.Address);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00005859 File Offset: 0x00003A59
		public IEnumerable<IPAddress> DnsAddresses()
		{
			return IPAddressesProvider.IPAddresses((IPInterfaceProperties p) => p.DnsAddresses);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000587F File Offset: 0x00003A7F
		public IEnumerable<IPAddress> GatewayAddresses()
		{
			return IPAddressesProvider.IPAddresses((IPInterfaceProperties p) => from x in p.GatewayAddresses
			select x.Address);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x000058A8 File Offset: 0x00003AA8
		private static IEnumerable<IPAddress> IPAddresses(Func<IPInterfaceProperties, IEnumerable<IPAddress>> ipExtractor)
		{
			return from networkInterface in NetworkInterface.GetAllNetworkInterfaces()
			where (networkInterface.OperationalStatus == OperationalStatus.Up || networkInterface.OperationalStatus == OperationalStatus.Unknown) && !networkInterface.Description.ToLower().Contains("virtual") && !networkInterface.Description.ToLower().Contains("pseudo")
			let properties = networkInterface.GetIPProperties()
			from address in ipExtractor(properties)
			where address.AddressFamily == AddressFamily.InterNetwork || address.AddressFamily == AddressFamily.InterNetworkV6
			select address;
		}
	}
}
