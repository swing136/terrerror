using System;
using System.Net;

namespace Open.Nat
{
	// Token: 0x02000030 RID: 48
	internal static class WellKnownConstants
	{
		// Token: 0x04000077 RID: 119
		public static IPAddress IPv4MulticastAddress = IPAddress.Parse("239.255.255.250");

		// Token: 0x04000078 RID: 120
		public static IPAddress IPv6LinkLocalMulticastAddress = IPAddress.Parse("FF02::C");

		// Token: 0x04000079 RID: 121
		public static IPAddress IPv6LinkSiteMulticastAddress = IPAddress.Parse("FF05::C");

		// Token: 0x0400007A RID: 122
		public static IPEndPoint NatPmpEndPoint = new IPEndPoint(IPAddress.Parse("192.168.0.1"), 5351);
	}
}
